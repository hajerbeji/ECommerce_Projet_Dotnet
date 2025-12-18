using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceProject.Models
{
    [Table("LigneCommande")]
    public class LigneCommande
    {
        [Key]
        public int IdLigneCommande { get; set; }

        // Foreign Keys
        [ForeignKey("Commande")]
        public int IdCommande { get; set; }

        [ForeignKey("Produit")]
        public int IdProduit { get; set; }

        [StringLength(100)]
        public string? FormatDetails { get; set; } // Snapshot: "PDF" or "Physique"

        [Required]
        public int Quantite { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrixUnitaire { get; set; } // Snapshot of price at purchase time

        // Navigation properties
        public virtual Commande Commande { get; set; } = null!;
        public virtual Produit Produit { get; set; } = null!;
    }
}
