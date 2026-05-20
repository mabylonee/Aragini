using AppLivraison.Models;
using AppLivraison.ViewModels;

namespace AppLivraison.ViewModels
{
    public class FiltreLivreurViewModel
    {
        public string? Ville { get; set; }
        public string? TypeVehicule { get; set; }
        public StatutLivreur? Statut { get; set; }
        public List<ListeLivreurViewModel> Livreurs { get; set; } = new();
    }
}