using Microsoft.EntityFrameworkCore;
using AppLivraison.Data;
using AppLivraison.Models;

namespace AppLivraison.Services
{
    public class StatutLivreurService : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<StatutLivreurService> _logger;

        public StatutLivreurService(IServiceProvider services, ILogger<StatutLivreurService> logger)
        {
            _services = services;
            _logger   = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("StatutLivreurService démarré.");

            while (!stoppingToken.IsCancellationRequested)
            {
                // Vérifie toutes les minutes
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

                try
                {
                    using var scope = _services.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                    // Livreurs sans heartbeat depuis plus de 2 minutes → HorsLigne
                    var limite = DateTime.UtcNow.AddMinutes(-2);

                    var livreurs = await db.Livreurs
                        .Where(l => l.Statut == StatutLivreur.EnLigne
                                 && (l.DerniereActivite == null
                                 ||  l.DerniereActivite < limite))
                        .ToListAsync(stoppingToken);

                    if (livreurs.Any())
                    {
                        foreach (var l in livreurs)
                        {
                            l.Statut           = StatutLivreur.HorsLigne;
                            l.DerniereActivite = null;
                        }

                        await db.SaveChangesAsync(stoppingToken);
                        _logger.LogInformation($"{livreurs.Count} livreur(s) mis hors ligne.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erreur dans StatutLivreurService.");
                }
            }
        }
    }
}
