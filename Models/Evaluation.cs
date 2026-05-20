using AppLivraison.Models;
using System.ComponentModel.DataAnnotations;

public class Evaluation
{
    public int Id { get; set; }

    [Required]
    public int LivraisonId { get; set; }
    public Livraison? Livraison { get; set; }

    [Required]
    public int LivreurId { get; set; }
    public Livreur? Livreur { get; set; }

    [Required]
    public int UtilisateurId { get; set; }
    public Utilisateur? Utilisateur { get; set; }

    // Note de 1 à 5
    [Required]
    [Range(1, 5, ErrorMessage = "La note doit être entre 1 et 5")]
    public int Note { get; set; }

    [StringLength(500)]
    public string? Commentaire { get; set; }

    public DateTime DateEvaluation { get; set; } = DateTime.UtcNow;
}