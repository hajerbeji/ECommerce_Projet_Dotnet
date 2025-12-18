using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceProject.Models
{
    [Table("Commande")]
    public class Commande
    {
        [Key]
        public int IdCommande { get; set; }

        [StringLength(50)]
        public string? NumeroCommande { get; set; }

        // Foreign Keys
        [ForeignKey("Utilisateur")]
        public int IdUtilisateur { get; set; }

        [ForeignKey("Adresse")]
        public int? IdAdresse { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrixTotal { get; set; }

        [Required]
        public DateTime DateCommande { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string? StatutCommande { get; set; } = "En préparation"; // "En préparation", "Livrée", "Annulée"

        // Navigation properties
        public virtual Utilisateur Utilisateur { get; set; } = null!;
        public virtual Adresse? Adresse { get; set; }
        public virtual ICollection<LigneCommande> LignesCommandes { get; set; } = new List<LigneCommande>();
    }
}
