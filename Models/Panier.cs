using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceProject.Models
{
    [Table("Panier")]
    public class Panier
    {
        [Key]
        public int IdPanier { get; set; }

        [Required]
        public DateTime DateCreation { get; set; }

        [Required]
        public decimal PrixTotal { get; set; }

        // Clé étrangère → Utilisateur (pas IdClient, mais IdUtilisateur!)
        [ForeignKey("Utilisateur")]
        public int IdUtilisateur { get; set; }

        // Navigation
        public virtual Utilisateur Utilisateur { get; set; } = null!;
        public virtual ICollection<LignePanier> LignesPaniers { get; set; } = new List<LignePanier>();
    }
}
