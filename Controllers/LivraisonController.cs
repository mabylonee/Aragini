using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using AppLivraison.Data;
using AppLivraison.Models;
using AppLivraison.ViewModels;
using AppLivraison.Hubs;
using System.Security.Claims;

namespace AppLivraison.Controllers
{
    [Authorize]
    public class LivraisonController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IHubContext<LivreurHub> _hub;

        public LivraisonController(
            ApplicationDbContext db,
            UserManager<IdentityUser> userManager,
            IHubContext<LivreurHub> hub)
        {
            _db = db;
            _userManager = userManager;
            _hub = hub;
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // ── GET /Livraison/Demander ───────────────────────────────────────────
        public async Task<IActionResult> Demander(int? livreurId)
        {
            var vm = new DemanderLivraisonViewModel { LivreurId = livreurId };
            return View(vm);
        }

        // ── POST /Livraison/Demander ──────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Demander(DemanderLivraisonViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            string userId = GetUserId();

            var utilisateur = await _db.Utilisateurs
                .FirstOrDefaultAsync(u => u.IdentityUserId == userId);

            if (utilisateur == null)
            {
                var identityUser = await _userManager.GetUserAsync(User);
                utilisateur = new Utilisateur
                {
                    IdentityUserId = userId,
                    Nom = identityUser?.UserName ?? "Utilisateur",
                    Prenom = "",
                    Email = identityUser?.Email ?? "",
                    Telephone = "",
                    Ville = "Nouakchott"
                };
                _db.Utilisateurs.Add(utilisateur);
                await _db.SaveChangesAsync();
            }

            var livraison = new Livraison
            {
                UtilisateurId = utilisateur.Id,
                LivreurId = vm.LivreurId,
                AdresseDepart = vm.AdresseDepart,
                AdresseArrivee = vm.AdresseArrivee,
                Description = vm.Description,
                Type = vm.Type,
                ModePaiement = vm.ModePaiement,
                Notes = vm.Notes,
                Statut = StatutLivraison.EnAttente,
                DateDemande = DateTime.UtcNow
            };

            _db.Livraisons.Add(livraison);
            await _db.SaveChangesAsync();

            // ⭐ Envoyer une notification au livreur via SignalR
            if (vm.LivreurId.HasValue)
            {
                var livreur = await _db.Livreurs
                    .FirstOrDefaultAsync(l => l.Id == vm.LivreurId.Value);

                if (livreur != null && !string.IsNullOrEmpty(livreur.IdentityUserId))
                {
                    var connectionId = LivreurHub.GetConnectionId(livreur.IdentityUserId);

                    if (connectionId != null)
                    {
                        // Envoie la notification uniquement au livreur concerné
                        await _hub.Clients.Client(connectionId).SendAsync(
                            "NouvelleCommande",
                            new
                            {
                                livraisonId = livraison.Id,
                                adresseDepart = livraison.AdresseDepart,
                                adresseArrivee = livraison.AdresseArrivee,
                                type = livraison.Type.ToString(),
                                modePaiement = livraison.ModePaiement.ToString(),
                                client = $"{utilisateur.Nom} {utilisateur.Prenom}",
                                telephone = utilisateur.Telephone
                            }
                        );
                    }
                }
            }

            TempData["Succes"] = "Demande envoyée avec succès !";
            return RedirectToAction("MesLivraisons");
        }

        // ── GET /Livraison/MesLivraisons ──────────────────────────────────────
        public async Task<IActionResult> MesLivraisons()
        {
            string userId = GetUserId();

            var utilisateur = await _db.Utilisateurs
                .FirstOrDefaultAsync(u => u.IdentityUserId == userId);

            if (utilisateur == null) return View(new List<DetailLivraisonViewModel>());

            var livraisons = await _db.Livraisons
                .Include(l => l.Livreur)
                .Include(l => l.Evaluation)
                .Where(l => l.UtilisateurId == utilisateur.Id)
                .OrderByDescending(l => l.DateDemande)
                .Select(l => new DetailLivraisonViewModel
                {
                    Id = l.Id,
                    AdresseDepart = l.AdresseDepart,
                    AdresseArrivee = l.AdresseArrivee,
                    Description = l.Description,
                    Type = l.Type,
                    Statut = l.Statut,
                    ModePaiement = l.ModePaiement,
                    Prix = l.Prix,
                    DateDemande = l.DateDemande,
                    DateLivraison = l.DateLivraison,
                    LivreurId = l.LivreurId,
                    NomLivreur = l.Livreur != null ? l.Livreur.Nom + " " + l.Livreur.Prenom : null,
                    TelephoneLivreur = l.Livreur != null ? l.Livreur.Telephone : null,
                    WhatsAppLivreur = l.Livreur != null ? l.Livreur.WhatsApp : null,
                    DejaEvalue = l.Evaluation != null
                })
                .ToListAsync();

            return View(livraisons);
        }

        // ── GET /Livraison/MesCommandes ───────────────────────────────────────
        public async Task<IActionResult> MesCommandes()
        {
            string userId = GetUserId();

            var livreur = await _db.Livreurs
                .FirstOrDefaultAsync(l => l.IdentityUserId == userId);

            if (livreur == null)
            {
                TempData["Erreur"] = "Profil livreur introuvable.";
                return RedirectToAction("Index", "Home");
            }

            var livraisons = await _db.Livraisons
                .Include(l => l.Utilisateur)
                .Where(l => l.LivreurId == livreur.Id || l.Statut == StatutLivraison.EnAttente)
                .OrderByDescending(l => l.DateDemande)
                .Select(l => new DetailLivraisonViewModel
                {
                    Id = l.Id,
                    AdresseDepart = l.AdresseDepart,
                    AdresseArrivee = l.AdresseArrivee,
                    Description = l.Description,
                    Type = l.Type,
                    Statut = l.Statut,
                    ModePaiement = l.ModePaiement,
                    Prix = l.Prix,
                    DateDemande = l.DateDemande,
                    DateLivraison = l.DateLivraison,
                    NomUtilisateur = l.Utilisateur != null
                        ? l.Utilisateur.Nom + " " + l.Utilisateur.Prenom : ""
                })
                .ToListAsync();

            return View(livraisons);
        }

        // ── GET /Livraison/Detail/5 ───────────────────────────────────────────
        [AllowAnonymous]
        public async Task<IActionResult> Detail(int id)
        {
            var livraison = await _db.Livraisons
                .Include(l => l.Utilisateur)
                .Include(l => l.Livreur)
                .Include(l => l.Evaluation)
                    .ThenInclude(e => e!.Utilisateur)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (livraison == null) return NotFound();

            var vm = new DetailLivraisonViewModel
            {
                Id = livraison.Id,
                AdresseDepart = livraison.AdresseDepart,
                AdresseArrivee = livraison.AdresseArrivee,
                Description = livraison.Description,
                Type = livraison.Type,
                Statut = livraison.Statut,
                ModePaiement = livraison.ModePaiement,
                Prix = livraison.Prix,
                DateDemande = livraison.DateDemande,
                DateLivraison = livraison.DateLivraison,
                Notes = livraison.Notes,
                LivreurId = livraison.LivreurId,
                NomLivreur = livraison.Livreur != null
                    ? $"{livraison.Livreur.Nom} {livraison.Livreur.Prenom}" : null,
                TelephoneLivreur = livraison.Livreur?.Telephone,
                WhatsAppLivreur = livraison.Livreur?.WhatsApp,
                NomUtilisateur = livraison.Utilisateur != null
                    ? $"{livraison.Utilisateur.Nom} {livraison.Utilisateur.Prenom}" : "",
                DejaEvalue = livraison.Evaluation != null,
                Evaluation = livraison.Evaluation != null ? new EvaluationViewModel
                {
                    Note = livraison.Evaluation.Note,
                    Commentaire = livraison.Evaluation.Commentaire,
                    DateEvaluation = livraison.Evaluation.DateEvaluation,
                    NomUtilisateur = livraison.Evaluation.Utilisateur != null
                        ? $"{livraison.Evaluation.Utilisateur.Nom} {livraison.Evaluation.Utilisateur.Prenom}"
                        : "Anonyme"
                } : null
            };

            return View(vm);
        }

        // ── POST /Livraison/ChangerStatut ─────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangerStatut(int id, StatutLivraison statut)
        {
            string userId = GetUserId();

            var livreur = await _db.Livreurs
                .FirstOrDefaultAsync(l => l.IdentityUserId == userId);

            if (livreur == null) return Unauthorized();

            var livraison = await _db.Livraisons.FindAsync(id);
            if (livraison == null) return NotFound();

            livraison.Statut = statut;
            livraison.LivreurId = livreur.Id;

            if (statut == StatutLivraison.Acceptee)
                livraison.DateAcceptation = DateTime.UtcNow;

            if (statut == StatutLivraison.Livree)
                livraison.DateLivraison = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            TempData["Succes"] = "Statut mis à jour !";
            return RedirectToAction("MesCommandes");
        }

        // ── GET /Livraison/Evaluer/5 ──────────────────────────────────────────
        public async Task<IActionResult> Evaluer(int id)
        {
            string userId = GetUserId();

            var utilisateur = await _db.Utilisateurs
                .FirstOrDefaultAsync(u => u.IdentityUserId == userId);

            if (utilisateur == null) return RedirectToAction("MesLivraisons");

            var livraison = await _db.Livraisons
                .Include(l => l.Evaluation)
                .FirstOrDefaultAsync(l => l.Id == id && l.UtilisateurId == utilisateur.Id);

            if (livraison == null) return NotFound();

            if (livraison.Statut != StatutLivraison.Livree)
            {
                TempData["Erreur"] = "Vous ne pouvez évaluer qu'une livraison terminée.";
                return RedirectToAction("MesLivraisons");
            }

            if (livraison.Evaluation != null)
            {
                TempData["Erreur"] = "Vous avez déjà évalué cette livraison.";
                return RedirectToAction("MesLivraisons");
            }

            return View(new EvaluerLivraisonViewModel
            {
                LivraisonId = livraison.Id,
                LivreurId = livraison.LivreurId ?? 0
            });
        }

        // ── POST /Livraison/Evaluer ───────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Evaluer(EvaluerLivraisonViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            string userId = GetUserId();

            var utilisateur = await _db.Utilisateurs
                .FirstOrDefaultAsync(u => u.IdentityUserId == userId);

            if (utilisateur == null) return RedirectToAction("MesLivraisons");

            _db.Evaluations.Add(new Evaluation
            {
                LivraisonId = vm.LivraisonId,
                LivreurId = vm.LivreurId,
                UtilisateurId = utilisateur.Id,
                Note = vm.Note,
                Commentaire = vm.Commentaire,
                DateEvaluation = DateTime.UtcNow
            });

            var livreur = await _db.Livreurs
                .Include(l => l.Evaluations)
                .FirstOrDefaultAsync(l => l.Id == vm.LivreurId);

            if (livreur != null)
            {
                var notes = livreur.Evaluations.Select(e => e.Note).ToList();
                notes.Add(vm.Note);
                livreur.NoteMoyenne = notes.Average();
                livreur.NombreEvaluations = notes.Count;
            }

            await _db.SaveChangesAsync();
            TempData["Succes"] = "Merci pour votre évaluation !";
            return RedirectToAction("MesLivraisons");
        }
    }
}