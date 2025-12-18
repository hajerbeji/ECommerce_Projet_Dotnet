using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceProject.Models
{
    [Table("Utilisateur")]
    public class Utilisateur
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdUtilisateur { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        [StringLength(100, ErrorMessage = "Le nom ne doit pas dépasser 100 caractères")]
        public string NomUtilisateur { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est requis")]
        [StringLength(100, ErrorMessage = "Le prénom ne doit pas dépasser 100 caractères")]
        public string PrenomUtilisateur { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est requis")]
        [StringLength(200)]
        [EmailAddress(ErrorMessage = "Email invalide")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est requis")]
        [StringLength(255)]
        [MinLength(6, ErrorMessage = "Au minimum 6 caractères")]
        public string MotDePasse { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Telephone { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateInscription { get; set; } = DateTime.Now;

        [Column(TypeName = "datetime")]
        public DateTime? DateCreationAdmin { get; set; }

        [StringLength(50)]
        public string? TypeUtilisateur { get; set; } = "Client";

        [DefaultValue(true)]
        public bool Actif { get; set; } = true;

        // Relations (Foreign Keys)
        [InverseProperty("Utilisateur")]
        public ICollection<Panier> Paniers { get; set; } = new List<Panier>();

        [InverseProperty("Utilisateur")]
        public ICollection<Commande> Commandes { get; set; } = new List<Commande>();
    }
}
