using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AppLivraison.Data;
using AppLivraison.Models;
using AppLivraison.ViewModels;
using System.Security.Claims;

namespace AppLivraison.Controllers
{
    public class LivreurController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public LivreurController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // ── GET /Livreur/Liste — affiche seulement les livreurs En ligne ───────
        public async Task<IActionResult> Liste(string? ville, string? typeVehicule)
        {
            var query = _db.Livreurs
                .Where(l => l.EstActif && l.Statut == StatutLivreur.EnLigne)
                .AsQueryable();

            if (!string.IsNullOrEmpty(ville)) query = query.Where(l => l.Ville == ville);
            if (!string.IsNullOrEmpty(typeVehicule)) query = query.Where(l => l.TypeVehicule == typeVehicule);

            var livreurs = await query
                .OrderByDescending(l => l.NoteMoyenne)
                .Select(l => new ListeLivreurViewModel
                {
                    Id = l.Id,
                    NomComplet = l.Nom + " " + l.Prenom,
                    Telephone = l.Telephone,
                    WhatsApp = l.WhatsApp,
                    Ville = l.Ville,
                    Zone = l.Zone,
                    TypeVehicule = l.TypeVehicule,
                    Statut = l.Statut,
                    TarifBase = l.TarifBase,
                    NoteMoyenne = l.NoteMoyenne,
                    NombreEvaluations = l.NombreEvaluations,
                    PhotoUrl = l.PhotoUrl,
                    EstVerifie = l.EstVerifie
                })
                .ToListAsync();

            return View(new FiltreLivreurViewModel
            {
                Ville = ville,
                TypeVehicule = typeVehicule,
                Livreurs = livreurs
            });
        }

        // ── GET /Livreur/Profil/5 ──────────────────────────────────────────────
        public async Task<IActionResult> Profil(int id)
        {
            var livreur = await _db.Livreurs
                .Include(l => l.Disponibilites)
                .Include(l => l.Evaluations).ThenInclude(e => e.Utilisateur)
                .FirstOrDefaultAsync(l => l.Id == id && l.EstActif);

            if (livreur == null) return NotFound();

            return View(new ProfilLivreurViewModel
            {
                Id = livreur.Id,
                NomComplet = $"{livreur.Nom} {livreur.Prenom}",
                Telephone = livreur.Telephone,
                WhatsApp = livreur.WhatsApp,
                Ville = livreur.Ville,
                Zone = livreur.Zone,
                TypeVehicule = livreur.TypeVehicule,
                Statut = livreur.Statut,
                TarifBase = livreur.TarifBase,
                NoteMoyenne = livreur.NoteMoyenne,
                NombreEvaluations = livreur.NombreEvaluations,
                PhotoUrl = livreur.PhotoUrl,
                EstVerifie = livreur.EstVerifie,
                Disponibilites = livreur.Disponibilites.Where(d => d.EstActif)
                    .Select(d => new DisponibiliteViewModel
                    {
                        Id = d.Id,
                        JourSemaine = d.JourSemaine,
                        HeureDebut = d.HeureDebut,
                        HeureFin = d.HeureFin
                    }).ToList(),
                DernieresEvaluations = livreur.Evaluations
                    .OrderByDescending(e => e.DateEvaluation).Take(5)
                    .Select(e => new EvaluationViewModel
                    {
                        Note = e.Note,
                        Commentaire = e.Commentaire,
                        DateEvaluation = e.DateEvaluation,
                        NomUtilisateur = e.Utilisateur != null
                            ? $"{e.Utilisateur.Nom} {e.Utilisateur.Prenom}" : "Anonyme"
                    }).ToList()
            });
        }

        // ── GET /Livreur/Inscription ───────────────────────────────────────────
        public IActionResult Inscription() => View(new InscriptionLivreurViewModel());

        // ── POST /Livreur/Inscription ──────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Inscription(InscriptionLivreurViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            if (await _db.Livreurs.AnyAsync(l => l.Email == vm.Email))
            {
                ModelState.AddModelError("Email", "Cet email est déjà utilisé.");
                return View(vm);
            }

            var identityUser = new IdentityUser { UserName = vm.Email, Email = vm.Email };
            var result = await _userManager.CreateAsync(identityUser, vm.MotDePasse);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(vm);
            }

            await _userManager.AddToRoleAsync(identityUser, "Livreur");

            _db.Livreurs.Add(new Livreur
            {
                IdentityUserId = identityUser.Id,
                Nom = vm.Nom,
                Prenom = vm.Prenom,
                Email = vm.Email,
                MotDePasse = string.Empty,
                Telephone = vm.Telephone,
                WhatsApp = vm.WhatsApp,
                Ville = vm.Ville,
                Zone = vm.Zone,
                TypeVehicule = vm.TypeVehicule,
                TarifBase = vm.TarifBase,
                Statut = StatutLivreur.HorsLigne // hors ligne par défaut
            });

            await _db.SaveChangesAsync();

            TempData["Succes"] = "Compte créé ! Connectez-vous pour accéder à votre espace.";
            return RedirectToAction("Login", "Account", new { area = "Identity" });
        }

        // ── GET /Livreur/MonProfil ─────────────────────────────────────────────
        [Authorize(Roles = "Livreur")]
        public async Task<IActionResult> MonProfil()
        {
            var livreur = await _db.Livreurs
                .FirstOrDefaultAsync(l => l.IdentityUserId == GetUserId());

            if (livreur == null) return NotFound();

            return View(new ModifierProfilLivreurViewModel
            {
                Id = livreur.Id,
                Nom = livreur.Nom,
                Prenom = livreur.Prenom,
                Telephone = livreur.Telephone,
                WhatsApp = livreur.WhatsApp,
                Ville = livreur.Ville,
                Zone = livreur.Zone,
                TypeVehicule = livreur.TypeVehicule,
                TarifBase = livreur.TarifBase
            });
        }

        // ── POST /Livreur/MonProfil ────────────────────────────────────────────
        [Authorize(Roles = "Livreur")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MonProfil(ModifierProfilLivreurViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var livreur = await _db.Livreurs
                .FirstOrDefaultAsync(l => l.IdentityUserId == GetUserId());

            if (livreur == null) return NotFound();

            livreur.Nom = vm.Nom;
            livreur.Prenom = vm.Prenom;
            livreur.Telephone = vm.Telephone;
            livreur.WhatsApp = vm.WhatsApp;
            livreur.Ville = vm.Ville;
            livreur.Zone = vm.Zone;
            livreur.TypeVehicule = vm.TypeVehicule;
            livreur.TarifBase = vm.TarifBase;

            await _db.SaveChangesAsync();
            TempData["Succes"] = "Profil mis à jour !";
            return RedirectToAction("MonProfil");
        }

        // ── GET /Livreur/MesDisponibilites ─────────────────────────────────────
        [Authorize(Roles = "Livreur")]
        public async Task<IActionResult> MesDisponibilites()
        {
            var livreur = await _db.Livreurs
                .FirstOrDefaultAsync(l => l.IdentityUserId == GetUserId());

            if (livreur == null) return NotFound();

            var dispos = await _db.Disponibilites
                .Where(d => d.LivreurId == livreur.Id)
                .OrderBy(d => d.JourSemaine)
                .Select(d => new DisponibiliteViewModel
                {
                    Id = d.Id,
                    JourSemaine = d.JourSemaine,
                    HeureDebut = d.HeureDebut,
                    HeureFin = d.HeureFin,
                    EstActif = d.EstActif
                })
                .ToListAsync();

            return View(dispos);
        }

        // ── POST /Livreur/AjouterDisponibilite ────────────────────────────────
        [Authorize(Roles = "Livreur")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AjouterDisponibilite(DisponibiliteViewModel vm)
        {
            var livreur = await _db.Livreurs
                .FirstOrDefaultAsync(l => l.IdentityUserId == GetUserId());

            if (livreur == null) return NotFound();

            _db.Disponibilites.Add(new Disponibilite
            {
                LivreurId = livreur.Id,
                JourSemaine = vm.JourSemaine,
                HeureDebut = vm.HeureDebut,
                HeureFin = vm.HeureFin,
                EstActif = true
            });

            await _db.SaveChangesAsync();
            TempData["Succes"] = "Disponibilité ajoutée !";
            return RedirectToAction("MesDisponibilites");
        }

        // ── POST /Livreur/SupprimerDisponibilite ──────────────────────────────
        [Authorize(Roles = "Livreur")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SupprimerDisponibilite(int id)
        {
            var livreur = await _db.Livreurs
                .FirstOrDefaultAsync(l => l.IdentityUserId == GetUserId());

            if (livreur == null) return Unauthorized();

            var dispo = await _db.Disponibilites
                .FirstOrDefaultAsync(d => d.Id == id && d.LivreurId == livreur.Id);

            if (dispo != null)
            {
                _db.Disponibilites.Remove(dispo);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction("MesDisponibilites");
        }

        // ── POST /Livreur/UploadPhoto ──────────────────────────────────────────
        [Authorize(Roles = "Livreur")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadPhoto(IFormFile photo)
        {
            var livreur = await _db.Livreurs
                .FirstOrDefaultAsync(l => l.IdentityUserId == GetUserId());

            if (livreur == null) return NotFound();

            if (photo != null && photo.Length > 0)
            {
                var ext = Path.GetExtension(photo.FileName).ToLower();
                if (!new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(ext))
                {
                    TempData["Erreur"] = "Format non supporté. Utilisez JPG, PNG ou WEBP.";
                    return RedirectToAction("MonProfil");
                }
                if (photo.Length > 2 * 1024 * 1024)
                {
                    TempData["Erreur"] = "Image trop lourde. Maximum 2 MB.";
                    return RedirectToAction("MonProfil");
                }

                var dossier = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "livreurs");
                Directory.CreateDirectory(dossier);

                if (!string.IsNullOrEmpty(livreur.PhotoUrl))
                {
                    var ancien = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", livreur.PhotoUrl.TrimStart('/'));
                    if (System.IO.File.Exists(ancien)) System.IO.File.Delete(ancien);
                }

                var nomFichier = $"livreur_{livreur.Id}_{Guid.NewGuid():N}{ext}";
                using var stream = new FileStream(Path.Combine(dossier, nomFichier), FileMode.Create);
                await photo.CopyToAsync(stream);

                livreur.PhotoUrl = $"/uploads/livreurs/{nomFichier}";
                await _db.SaveChangesAsync();
                TempData["Succes"] = "Photo mise à jour !";
            }

            return RedirectToAction("MonProfil");
        }
    }
}