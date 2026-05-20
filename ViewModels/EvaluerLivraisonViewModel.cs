using System.ComponentModel.DataAnnotations;

namespace AppLivraison.ViewModels
{
    public class EvaluerLivraisonViewModel
    {
        [Required]
        public int LivraisonId { get; set; }

        [Required]
        public int LivreurId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "La note doit être entre 1 et 5")]
        [Display(Name = "Note (1 à 5)")]
        public int Note { get; set; }

        [StringLength(500)]
        [Display(Name = "Commentaire (optionnel)")]
        public string? Commentaire { get; set; }
    }
}