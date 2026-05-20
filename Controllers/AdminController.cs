using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AppLivraison.Data;
using AppLivraison.Models;
using AppLivraison.ViewModels;

namespace AppLivraison.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var livreurs = await _db.Livreurs.Include(l => l.Livraisons).ToListAsync();
            var utilisateurs = await _db.Utilisateurs.Include(u => u.Livraisons).ToListAsync();
            var livraisons = await _db.Livraisons
                .Include(l => l.Utilisateur)
                .Include(l => l.Livreur)
                .OrderByDescending(l => l.DateDemande)
                .ToListAsync();

            // ── Données 7 derniers jours ──────────────────────────────────────
            var jours = new List<string>();
            var livParJ = new List<int>();
            var insParJ = new List<int>();

            var joursNoms = new[] { "Dim", "Lun", "Mar", "Mer", "Jeu", "Ven", "Sam" };

            for (int i = 6; i >= 0; i--)
            {
                var date = DateTime.UtcNow.Date.AddDays(-i);
                jours.Add(joursNoms[(int)date.DayOfWeek]);
                livParJ.Add(livraisons.Count(l => l.DateDemande.Date == date));

                var nbInscrits = utilisateurs.Count(u => u.DateInscription.Date == date)
                               + livreurs.Count(l => l.DateInscription.Date == date);
                insParJ.Add(nbInscrits);
            }

            // ── Types de livraison ────────────────────────────────────────────
            var parType = livraisons
                .GroupBy(l => l.Type.ToString())
                .ToDictionary(g => g.Key, g => g.Count());

            // ── Top 5 livreurs ────────────────────────────────────────────────
            var topLivreurs = livreurs
                .OrderByDescending(l => l.Livraisons.Count)
                .Take(5)
                .Select(l => new TopLivreurViewModel
                {
                    NomComplet = $"{l.Nom} {l.Prenom}",
                    NombreLivraisons = l.Livraisons.Count,
                    NoteMoyenne = l.NoteMoyenne
                })
                .ToList();

            var vm = new AdminDashboardViewModel
            {
                TotalLivreurs = livreurs.Count,
                LivreursActifs = livreurs.Count(l => l.EstActif),
                LivreursDisponibles = livreurs.Count(l => l.Statut == StatutLivreur.EnLigne),
                LivreursNonVerifies = livreurs.Count(l => !l.EstVerifie),
                TotalUtilisateurs = utilisateurs.Count,
                TotalLivraisons = livraisons.Count,
                LivraisonsEnCours = livraisons.Count(l => l.Statut == StatutLivraison.EnCours),
                LivraisonsLivrees = livraisons.Count(l => l.Statut == StatutLivraison.Livree),
                LivraisonsAnnulees = livraisons.Count(l => l.Statut == StatutLivraison.Annulee),
                LivraisonsEnAttente = livraisons.Count(l => l.Statut == StatutLivraison.EnAttente),
                LivraisonsAcceptees = livraisons.Count(l => l.Statut == StatutLivraison.Acceptee),
                LabelsJours = jours,
                LivraisonsParJour = livParJ,
                InscriptionsParJour = insParJ,
                LivraisonsParType = parType,
              //  TopLivreurs = topLivreurs,

                Livreurs = livreurs.Select(l => new AdminLivreurViewModel
                {
                    Id = l.Id,
                    NomComplet = $"{l.Nom} {l.Prenom}",
                    Email = l.Email,
                    Telephone = l.Telephone,
                    Ville = l.Ville,
                    TypeVehicule = l.TypeVehicule,
                    Statut = l.Statut,
                    NoteMoyenne = l.NoteMoyenne,
                    NombreLivraisons = l.Livraisons.Count,
                    EstVerifie = l.EstVerifie,
                    EstActif = l.EstActif,
                    DateInscription = l.DateInscription
                }).ToList(),

                Utilisateurs = utilisateurs.Select(u => new AdminUtilisateurViewModel
                {
                    Id = u.Id,
                    NomComplet = $"{u.Nom} {u.Prenom}",
                    Email = u.Email,
                    Telephone = u.Telephone,
                    Ville = u.Ville,
                    NombreLivraisons = u.Livraisons.Count,
                    EstActif = u.EstActif,
                    DateInscription = u.DateInscription
                }).ToList(),

                Livraisons = livraisons.Select(l => new AdminLivraisonViewModel
                {
                    Id = l.Id,
                    AdresseDepart = l.AdresseDepart,
                    AdresseArrivee = l.AdresseArrivee,
                    NomClient = l.Utilisateur != null ? $"{l.Utilisateur.Nom} {l.Utilisateur.Prenom}" : "—",
                    NomLivreur = l.Livreur != null ? $"{l.Livreur.Nom} {l.Livreur.Prenom}" : null,
                    Statut = l.Statut,
                    Type = l.Type,
                    ModePaiement = l.ModePaiement,
                    Prix = l.Prix,
                    DateDemande = l.DateDemande
                }).ToList()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifierLivreur(int id)
        {
            var l = await _db.Livreurs.FindAsync(id);
            if (l == null) return NotFound();
            l.EstVerifie = true;
            await _db.SaveChangesAsync();
            TempData["Succes"] = $"{l.Nom} {l.Prenom} vérifié !";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DesactiverLivreur(int id)
        {
            var l = await _db.Livreurs.FindAsync(id);
            if (l == null) return NotFound();
            l.EstActif = !l.EstActif;
            l.Statut = StatutLivreur.HorsLigne;
            await _db.SaveChangesAsync();
            TempData["Succes"] = l.EstActif ? $"{l.Nom} réactivé." : $"{l.Nom} désactivé.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DesactiverUtilisateur(int id)
        {
            var u = await _db.Utilisateurs.FindAsync(id);
            if (u == null) return NotFound();
            u.EstActif = !u.EstActif;
            await _db.SaveChangesAsync();
            TempData["Succes"] = u.EstActif ? $"{u.Nom} réactivé." : $"{u.Nom} désactivé.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AnnulerLivraison(int id)
        {
            var l = await _db.Livraisons.FindAsync(id);
            if (l == null) return NotFound();
            l.Statut = StatutLivraison.Annulee;
            await _db.SaveChangesAsync();
            TempData["Succes"] = "Livraison annulée.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SupprimerLivreur(int id)
        {
            var l = await _db.Livreurs.FindAsync(id);
            if (l == null) return NotFound();
            if (!string.IsNullOrEmpty(l.IdentityUserId))
            {
                var iu = await _userManager.FindByIdAsync(l.IdentityUserId);
                if (iu != null) await _userManager.DeleteAsync(iu);
            }
            _db.Livreurs.Remove(l);
            await _db.SaveChangesAsync();
            TempData["Succes"] = "Livreur supprimé.";
            return RedirectToAction("Index");
        }
    }
}
