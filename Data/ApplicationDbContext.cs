using AppLivraison.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AppLivraison.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // ── Tables ────────────────────────────────────────
        public DbSet<Utilisateur>   Utilisateurs   { get; set; }
        public DbSet<Livreur>       Livreurs        { get; set; }
        public DbSet<Livraison>     Livraisons      { get; set; }
        public DbSet<Disponibilite> Disponibilites  { get; set; }
        public DbSet<Evaluation>    Evaluations     { get; set; }
        public DbSet<Admin>         Admins          { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Utilisateur ───────────────────────────────
            modelBuilder.Entity<Utilisateur>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Ville).HasDefaultValue("Nouakchott");
            });

            // ── Livreur ───────────────────────────────────
            modelBuilder.Entity<Livreur>(entity =>
            {
                entity.HasIndex(l => l.Email).IsUnique();
                entity.Property(l => l.Statut)
                      .HasConversion<string>(); // stocke l'enum en texte lisible
                entity.Property(l => l.TarifBase)
                      .HasColumnType("decimal(10,2)");
                entity.Property(l => l.NoteMoyenne)
                      .HasColumnType("decimal(3,2)");
            });

            // ── Livraison ─────────────────────────────────
            modelBuilder.Entity<Livraison>(entity =>
            {
                // Un utilisateur peut avoir plusieurs livraisons
                entity.HasOne(l => l.Utilisateur)
                      .WithMany(u => u.Livraisons)
                      .HasForeignKey(l => l.UtilisateurId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Un livreur peut avoir plusieurs livraisons
                entity.HasOne(l => l.Livreur)
                      .WithMany(lv => lv.Livraisons)
                      .HasForeignKey(l => l.LivreurId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.Property(l => l.Statut)
                      .HasConversion<string>();
                entity.Property(l => l.Type)
                      .HasConversion<string>();
                entity.Property(l => l.ModePaiement)
                      .HasConversion<string>();
                entity.Property(l => l.Prix)
                      .HasColumnType("decimal(10,2)");
            });

            // ── Disponibilite ─────────────────────────────
            modelBuilder.Entity<Disponibilite>(entity =>
            {
                entity.HasOne(d => d.Livreur)
                      .WithMany(l => l.Disponibilites)
                      .HasForeignKey(d => d.LivreurId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── Evaluation ────────────────────────────────
            modelBuilder.Entity<Evaluation>(entity =>
            {
                // Une seule évaluation par livraison
                entity.HasIndex(e => e.LivraisonId).IsUnique();

                entity.HasOne(e => e.Livraison)
                      .WithOne(l => l.Evaluation)
                      .HasForeignKey<Evaluation>(e => e.LivraisonId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Livreur)
                      .WithMany(l => l.Evaluations)
                      .HasForeignKey(e => e.LivreurId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Utilisateur)
                      .WithMany()
                      .HasForeignKey(e => e.UtilisateurId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Admin ─────────────────────────────────────
          /*  modelBuilder.Entity<Admin>(entity =>
            {
                entity.HasIndex(a => a.Email).IsUnique();

                // Seed : compte admin par défaut
                entity.HasData(new Admin
                {
                    Id = 1,
                    Nom = "Admin",
                    Email = "admin@livraison-mr.com",
                    // ⚠️ Changer ce mot de passe après le premier lancement !
                    MotDePasse = BCrypt.Net.BCrypt.HashPassword("Admin@1234"),
                    DateCreation = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                });
            });*/
        }
    }
}
