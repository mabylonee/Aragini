using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AppLivraison.Data;
using AppLivraison.Models;
using System.Security.Claims;

namespace AppLivraison.Controllers
{
    public class CompteController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly SignInManager<IdentityUser> _signInManager;

        public CompteController(
            ApplicationDbContext db,
            SignInManager<IdentityUser> signInManager)
        {
            _db = db;
            _signInManager = signInManager;
        }

        // ── POST /Compte/Logout ───────────────────────────────────────────────
        // SignalR va détecter la déconnexion automatiquement via OnDisconnectedAsync
        // donc on n'a plus besoin de mettre manuellement HorsLigne ici
        // mais on le fait quand même pour être sûr
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var livreur = await _db.Livreurs
                .FirstOrDefaultAsync(l => l.IdentityUserId == userId);

            if (livreur != null)
            {
                livreur.Statut = StatutLivreur.HorsLigne;
                livreur.DerniereActivite = null;
                await _db.SaveChangesAsync();
            }

            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}