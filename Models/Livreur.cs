using System.ComponentModel.DataAnnotations;

namespace AppLivraison.Models
{
    public enum StatutLivreur
    {
        EnLigne,
        HorsLigne
    }

    public class Livreur
    {
        public int Id { get; set; }

        public string? IdentityUserId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Prenom { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string MotDePasse { get; set; } = string.Empty;

        [Phone]
        [Required]
        public string Telephone { get; set; } = string.Empty;

        public string? WhatsApp { get; set; }

        [Required]
        public string Ville { get; set; } = "Nouakchott";

        public string? Zone { get; set; }

        [Required]
        public string TypeVehicule { get; set; } = "Moto";

        // ⭐ Statut automatique
        public StatutLivreur Statut { get; set; } = StatutLivreur.HorsLigne;

        // ⭐ Dernière activité (heartbeat)
        public DateTime? DerniereActivite { get; set; }

        [Range(0, 10000)]
        public decimal TarifBase { get; set; } = 0;

        public string? PhotoUrl { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public double NoteMoyenne { get; set; } = 0;
        public int NombreEvaluations { get; set; } = 0;

        public DateTime DateInscription { get; set; } = DateTime.UtcNow;

        public bool EstVerifie { get; set; } = false;
        public bool EstActif { get; set; } = true;

        public ICollection<Livraison> Livraisons { get; set; } = new List<Livraison>();
        public ICollection<Disponibilite> Disponibilites { get; set; } = new List<Disponibilite>();
        public ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();
    }
}