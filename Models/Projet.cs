using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GestionProjets.Models.Enums;

namespace GestionProjets.Models
{
    [Table("Projets")]
    public class Projet
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du projet est obligatoire")]
        [StringLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères")]
        public string Nom { get; set; } = string.Empty;

        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "La date de début est obligatoire")]
        [DataType(DataType.Date)]
        [Display(Name = "Date de début")]
        public DateTime DateDebut { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date de fin prévue")]
        public DateTime? DateFinPrevue { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Le budget doit être positif")]
        public decimal? Budget { get; set; }

        [Display(Name = "Chef de projet")]
        public int? ChefProjetId { get; set; }

        [Required]
        public StatutProjet Statut { get; set; } = StatutProjet.EnCours;

        [Display(Name = "Date de création")]
        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Relations
        [ForeignKey("ChefProjetId")]
        public MembreEquipe? ChefProjet { get; set; }
        
        public ICollection<Tache> Taches { get; set; } = new List<Tache>();

        // Propriétés calculées
        public int NombreTaches => Taches?.Count ?? 0;
        public int NombreTachesTerminees => Taches?.Count(t => t.EstTerminee) ?? 0;
        public double PourcentageAvancement => NombreTaches > 0 
            ? (double)NombreTachesTerminees / NombreTaches * 100 
            : 0;
        public bool EstEnRetard => DateFinPrevue.HasValue 
            && DateFinPrevue.Value < DateTime.Now 
            && Statut != StatutProjet.Termine;
    }
}