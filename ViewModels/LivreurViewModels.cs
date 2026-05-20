using System.ComponentModel.DataAnnotations;
using AppLivraison.Models;

namespace AppLivraison.ViewModels
{
    // ── Inscription Livreur ───────────────────────────────────────────────────
    public class InscriptionLivreurViewModel
    {
        [Required(ErrorMessage = "Le nom est obligatoire")]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress(ErrorMessage = "Email invalide")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [MinLength(6, ErrorMessage = "Minimum 6 caractères")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string MotDePasse { get; set; } = string.Empty;

        [Required(ErrorMessage = "Veuillez confirmer le mot de passe")]
        [Compare("MotDePasse", ErrorMessage = "Les mots de passe ne correspondent pas")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmer le mot de passe")]
        public string ConfirmerMotDePasse { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le téléphone est obligatoire")]
        [Phone]
        [Display(Name = "Téléphone")]
        public string Telephone { get; set; } = string.Empty;

        [Display(Name = "WhatsApp")]
        public string? WhatsApp { get; set; }

        [Required]
        [Display(Name = "Ville")]
        public string Ville { get; set; } = "Nouakchott";

        [Display(Name = "Zone / Quartier")]
        public string? Zone { get; set; }

        [Required]
        [Display(Name = "Type de véhicule")]
        public string TypeVehicule { get; set; } = "Moto";

        [Range(0, 10000)]
        [Display(Name = "Tarif de base (MRU)")]
        public decimal TarifBase { get; set; } = 0;
    }

    // ── Profil Livreur (affichage) ────────────────────────────────────────────
    public class ProfilLivreurViewModel
    {
        public int Id { get; set; }
        public string NomComplet { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string? WhatsApp { get; set; }
        public string Ville { get; set; } = string.Empty;
        public string? Zone { get; set; }
        public string TypeVehicule { get; set; } = string.Empty;
        public StatutLivreur Statut { get; set; }
        public decimal TarifBase { get; set; }
        public double NoteMoyenne { get; set; }
        public int NombreEvaluations { get; set; }
        public string? PhotoUrl { get; set; }
        public bool EstVerifie { get; set; }
        public List<DisponibiliteViewModel> Disponibilites { get; set; } = new();
        public List<EvaluationViewModel> DernieresEvaluations { get; set; } = new();
    }

    // ── Liste des livreurs ────────────────────────────────────────────────────
    public class ListeLivreurViewModel
    {
        public int Id { get; set; }
        public string NomComplet { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string? WhatsApp { get; set; }
        public string Ville { get; set; } = string.Empty;
        public string? Zone { get; set; }
        public string TypeVehicule { get; set; } = string.Empty;
        public StatutLivreur Statut { get; set; }
        public decimal TarifBase { get; set; }
        public double NoteMoyenne { get; set; }
        public int NombreEvaluations { get; set; }
        public string? PhotoUrl { get; set; }
        public bool EstVerifie { get; set; }
    }

    // ── Mettre à jour le statut ───────────────────────────────────────────────
    public class StatutLivreurViewModel
    {
        public int LivreurId { get; set; }
        public StatutLivreur Statut { get; set; }
    }

    // ── Modifier le profil ────────────────────────────────────────────────────
    public class ModifierProfilLivreurViewModel
    {
        public int Id { get; set; }

        [Required] public string Nom { get; set; } = string.Empty;
        [Required] public string Prenom { get; set; } = string.Empty;
        [Required][Phone] public string Telephone { get; set; } = string.Empty;
        public string? WhatsApp { get; set; }
        [Required] public string Ville { get; set; } = "Nouakchott";
        public string? Zone { get; set; }
        [Required] public string TypeVehicule { get; set; } = "Moto";
        [Range(0, 10000)] public decimal TarifBase { get; set; }
    }
}
