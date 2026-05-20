using AppLivraison.Models;

namespace AppLivraison.ViewModels
{
    public class AdminDashboardViewModel
    {
        // Stats globales
        public int TotalLivreurs { get; set; }
        public int LivreursActifs { get; set; }
        public int LivreursDisponibles { get; set; }
        public int LivreursNonVerifies { get; set; }
        public int TotalUtilisateurs { get; set; }
        public int TotalLivraisons { get; set; }
        public int LivraisonsEnCours { get; set; }
        public int LivraisonsLivrees { get; set; }
        public int LivraisonsAnnulees { get; set; }

        // ⭐ Données graphiques — 7 derniers jours
        public List<string> LabelsJours { get; set; } = new(); // ["Lun","Mar",...]
        public List<int> LivraisonsParJour { get; set; } = new(); // nb livraisons/jour
        public List<int> InscriptionsParJour { get; set; } = new(); // nb nouveaux comptes/jour

        // ⭐ Répartition statuts livraisons (pour doughnut)
        public int LivraisonsEnAttente { get; set; }
        public int LivraisonsAcceptees { get; set; }

        // ⭐ Répartition types de livraison
        public Dictionary<string, int> LivraisonsParType { get; set; } = new();

        // ⭐ Top livreurs (par nombre de livraisons)
        public List<TopLivreurViewModel> TopLivreurs { get; set; } = new();

        // Listes complètes
        public List<AdminLivreurViewModel> Livreurs { get; set; } = new();
        public List<AdminUtilisateurViewModel> Utilisateurs { get; set; } = new();
        public List<AdminLivraisonViewModel> Livraisons { get; set; } = new();
    }

    public class TopLivreurViewModel
    {
        public string NomComplet { get; set; } = string.Empty;
        public int NombreLivraisons { get; set; }
        public double NoteMoyenne { get; set; }
    }

    public class AdminLivreurViewModel
    {
        public int Id { get; set; }
        public string NomComplet { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string Ville { get; set; } = string.Empty;
        public string TypeVehicule { get; set; } = string.Empty;
        public StatutLivreur Statut { get; set; }
        public double NoteMoyenne { get; set; }
        public int NombreLivraisons { get; set; }
        public bool EstVerifie { get; set; }
        public bool EstActif { get; set; }
        public DateTime DateInscription { get; set; }
    }

    public class AdminUtilisateurViewModel
    {
        public int Id { get; set; }
        public string NomComplet { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string Ville { get; set; } = string.Empty;
        public int NombreLivraisons { get; set; }
        public bool EstActif { get; set; }
        public DateTime DateInscription { get; set; }
    }

    public class AdminLivraisonViewModel
    {
        public int Id { get; set; }
        public string AdresseDepart { get; set; } = string.Empty;
        public string AdresseArrivee { get; set; } = string.Empty;
        public string NomClient { get; set; } = string.Empty;
        public string? NomLivreur { get; set; }
        public StatutLivraison Statut { get; set; }
        public TypeLivraison Type { get; set; }
        public ModePaiement ModePaiement { get; set; }
        public decimal? Prix { get; set; }
        public DateTime DateDemande { get; set; }
    }
}