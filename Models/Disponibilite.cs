using AppLivraison.Models;
using System.ComponentModel.DataAnnotations;

public class Disponibilite
{
    public int Id { get; set; }

    [Required]
    public int LivreurId { get; set; }
    public Livreur? Livreur { get; set; }

    // Jour de la semaine (0=Dimanche, 1=Lundi, ... 6=Samedi)
    [Range(0, 6)]
    public int JourSemaine { get; set; }

    public TimeSpan HeureDebut { get; set; }

    public TimeSpan HeureFin { get; set; }

    public bool EstActif { get; set; } = true;
}