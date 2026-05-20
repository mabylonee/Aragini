using AppLivraison.Models;
namespace AppLivraison.ViewModels
{
    public class DetailLivraisonViewModel
    {
        public int Id { get; set; }
        public string AdresseDepart { get; set; } = string.Empty;
        public string AdresseArrivee { get; set; } = string.Empty;
        public string? Description { get; set; }
        public TypeLivraison Type { get; set; }
        public StatutLivraison Statut { get; set; }
        public ModePaiement ModePaiement { get; set; }
        public decimal? Prix { get; set; }
        public DateTime DateDemande { get; set; }
        public DateTime? DateLivraison { get; set; }
        public string? Notes { get; set; }

        // Infos livreur
        public int? LivreurId { get; set; }
        public string? NomLivreur { get; set; }
        public string? TelephoneLivreur { get; set; }
        public string? WhatsAppLivreur { get; set; }

        // Infos utilisateur
        public string NomUtilisateur { get; set; } = string.Empty;

        // Évaluation déjà faite ?
        public bool DejaEvalue { get; set; }
        public EvaluationViewModel? Evaluation { get; set; }
    }
}
