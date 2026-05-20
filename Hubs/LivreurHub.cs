using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using AppLivraison.Data;
using AppLivraison.Models;
using System.Security.Claims;

namespace AppLivraison.Hubs
{
    [Authorize]
    public class LivreurHub : Hub
    {
        private readonly ApplicationDbContext _db;

        // ⭐ Mémorise quel utilisateur = quelle connexion SignalR
        private static readonly Dictionary<string, string> _connexions = new();

        public LivreurHub(ApplicationDbContext db)
        {
            _db = db;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!string.IsNullOrEmpty(userId))
            {
                _connexions[userId] = Context.ConnectionId;

                var livreur = await _db.Livreurs
                    .FirstOrDefaultAsync(l => l.IdentityUserId == userId);

                if (livreur != null)
                {
                    livreur.Statut = StatutLivreur.EnLigne;
                    livreur.DerniereActivite = DateTime.UtcNow;
                    await _db.SaveChangesAsync();

                    await Clients.All.SendAsync("LivreurStatutChange", livreur.Id, "EnLigne");
                }
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!string.IsNullOrEmpty(userId))
            {
                _connexions.Remove(userId);

                var livreur = await _db.Livreurs
                    .FirstOrDefaultAsync(l => l.IdentityUserId == userId);

                if (livreur != null)
                {
                    livreur.Statut = StatutLivreur.HorsLigne;
                    livreur.DerniereActivite = null;
                    await _db.SaveChangesAsync();

                    await Clients.All.SendAsync("LivreurStatutChange", livreur.Id, "HorsLigne");
                }
            }

            await base.OnDisconnectedAsync(exception);
        }

        // ── Récupère le ConnectionId d'un livreur pour lui envoyer une notif ──
        public static string? GetConnectionId(string identityUserId)
        {
            _connexions.TryGetValue(identityUserId, out var connectionId);
            return connectionId;
        }
    }
}