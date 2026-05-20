using AppLivraison.Models;
using System.ComponentModel.DataAnnotations;

namespace AppLivraison.ViewModels
{
    // ── Demande de Livraison ──────────────────────────────────────────────────
    public class DemanderLivraisonViewModel
    {
        [Required(ErrorMessage = "L'adresse de départ est obligatoire")]
        [Display(Name = "Adresse de départ")]
        public string AdresseDepart { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse d'arrivée est obligatoire")]
        [Display(Name = "Adresse d'arrivée")]
        public string AdresseArrivee { get; set; } = string.Empty;

        [Display(Name = "Description (contenu du colis)")]
        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Type de livraison")]
        public TypeLivraison Type { get; set; } = TypeLivraison.Autre;

        [Required]
        [Display(Name = "Mode de paiement")]
        public ModePaiement ModePaiement { get; set; } = ModePaiement.Cash;

        [Display(Name = "Notes supplémentaires")]
        public string? Notes { get; set; }

        // Livreur sélectionné (optionnel, peut être assigné automatiquement)
        public int? LivreurId { get; set; }
    }
}