using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GestionProjets.Models.Enums;

namespace GestionProjets.Models
{
    [Table("Taches")]
    public class Tache
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est obligatoire")]
        [StringLength(200, ErrorMessage = "Le titre ne peut pas dépasser 200 caractères")]
        public string Titre { get; set; } = string.Empty;

        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Le projet est obligatoire")]
        [Display(Name = "Projet")]
        public int ProjetId { get; set; }

        [Display(Name = "Assigné à")]
        public int? MembreId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date d'échéance")]
        public DateTime? DateEcheance { get; set; }

        [Required]
        [Display(Name = "Priorité")]
        public Priorite Priorite { get; set; } = Priorite.Moyenne;

        [Required]
        public StatutTache Statut { get; set; } = StatutTache.AFaire;

        [Display(Name = "Est terminée")]
        public bool EstTerminee { get; set; } = false;

        [Display(Name = "Date de création")]
        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Relations
        [ForeignKey("ProjetId")]
        public Projet? Projet { get; set; }

        [ForeignKey("MembreId")]
        public MembreEquipe? Membre { get; set; }

        // Propriété calculée
        public bool EstEnRetard => DateEcheance.HasValue 
            && DateEcheance.Value < DateTime.Now 
            && !EstTerminee;
    }
}