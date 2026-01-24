using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionProjets.Models
{
    [Table("MembreEquipes")]
    public class MembreEquipe
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(50, ErrorMessage = "Le nom ne peut pas dépasser 50 caractères")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [StringLength(50, ErrorMessage = "Le prénom ne peut pas dépasser 50 caractères")]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Poste { get; set; }

        [StringLength(200)]
        [Url(ErrorMessage = "URL invalide")]
        public string? PhotoUrl { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date d'embauche")]
        public DateTime? DateEmbauche { get; set; }

        [Display(Name = "Est actif")]
        public bool EstActif { get; set; } = true;

        // Propriété calculée pour le nom complet
        public string NomComplet => $"{Prenom} {Nom}";

        // Relations
        public ICollection<Projet> ProjetsGeres { get; set; } = new List<Projet>();
        public ICollection<Tache> TachesAssignees { get; set; } = new List<Tache>();
    }
}