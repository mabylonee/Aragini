using System.ComponentModel.DataAnnotations;

namespace AppLivraison.Models
{
    public enum StatutLivraison
    {
        EnAttente,
        Acceptee,
        EnCours,
        Livree,
        Annulee
    }

    public enum TypeLivraison
    {
        Nourriture,
        Documents,
        Courses,
        Medicaments,
        Autre
    }

    public enum ModePaiement
    {
        Cash,
        MobileMoney
    }

    public class Livraison
    {
        public int Id { get; set; }

        // Clés étrangères
        [Required]
        public int UtilisateurId { get; set; }
        public Utilisateur? Utilisateur { get; set; }

        public int? LivreurId { get; set; }
        public Livreur? Livreur { get; set; }

        // Adresses
        [Required(ErrorMessage = "L'adresse de départ est obligatoire")]
        public string AdresseDepart { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse d'arrivée est obligatoire")]
        public string AdresseArrivee { get; set; } = string.Empty;

        // Description de ce qui est livré
        [StringLength(500)]
        public string? Description { get; set; }

        public TypeLivraison Type { get; set; } = TypeLivraison.Autre;

        public StatutLivraison Statut { get; set; } = StatutLivraison.EnAttente;

        public ModePaiement ModePaiement { get; set; } = ModePaiement.Cash;

        // Prix en MRU
        [Range(0, 100000)]
        public decimal? Prix { get; set; }

        public DateTime DateDemande { get; set; } = DateTime.UtcNow;

        public DateTime? DateAcceptation { get; set; }

        public DateTime? DateLivraison { get; set; }

        // Notes supplémentaires
        [StringLength(300)]
        public string? Notes { get; set; }

        // Navigation
        public Evaluation? Evaluation { get; set; }
    }
}
