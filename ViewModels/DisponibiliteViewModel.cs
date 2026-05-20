using System.ComponentModel.DataAnnotations;
namespace AppLivraison.ViewModels
{
    public class DisponibiliteViewModel
    {
        public int Id { get; set; }

        [Required]
        [Range(0, 6)]
        [Display(Name = "Jour")]
        public int JourSemaine { get; set; }

        [Required]
        [Display(Name = "Heure de début")]
        public TimeSpan HeureDebut { get; set; }

        [Required]
        [Display(Name = "Heure de fin")]
        public TimeSpan HeureFin { get; set; }

        public bool EstActif { get; set; } = true;

        public string NomJour => JourSemaine switch
        {
            0 => "Dimanche",
            1 => "Lundi",
            2 => "Mardi",
            3 => "Mercredi",
            4 => "Jeudi",
            5 => "Vendredi",
            6 => "Samedi",
            _ => "Inconnu"
        };
    }
}