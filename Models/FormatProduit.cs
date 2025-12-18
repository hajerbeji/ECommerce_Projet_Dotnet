using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceProject.Models
{
    [Table("FormatProduit")]
    public class FormatProduit
    {
        [Key]
        public int IdFormat { get; set; }

        [Required]
        [StringLength(50)]
        public string TypeFormat { get; set; } = "Physique"; // "Physique" ou "PDF"

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrixSupplementaire { get; set; } = 0; // Prix à ajouter au base (peut être 0)

        public int Stock { get; set; } // Stock specifique à ce format

        [StringLength(300)]
        public string? PdfPath { get; set; } // Chemin si PDF

        // Foreign Key
        [ForeignKey("Produit")]
        public int IdProduit { get; set; }
        public virtual Produit Produit { get; set; } = null!;
    }
}
