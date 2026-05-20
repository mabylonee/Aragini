using System.ComponentModel.DataAnnotations;

namespace AppLivraison.Models
{
    public class Utilisateur
    {
        public int Id { get; set; }

        // ⭐ Lien avec ASP.NET Identity
        public string? IdentityUserId { get; set; }

        [Required] [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required] [StringLength(100)]
        public string Prenom { get; set; } = string.Empty;

        [Required] [EmailAddress]
        public string Email { get; set; } = string.Empty;

        // Le mot de passe est géré par Identity — on garde ce champ vide
        public string MotDePasse { get; set; } = string.Empty;

        [Phone] [Required]
        public string Telephone { get; set; } = string.Empty;

        [Required]
        public string Ville { get; set; } = "Nouakchott";

        public DateTime DateInscription { get; set; } = DateTime.UtcNow;

        public bool EstActif { get; set; } = true;

        // Navigation
        public ICollection<Livraison> Livraisons { get; set; } = new List<Livraison>();
    }
}
