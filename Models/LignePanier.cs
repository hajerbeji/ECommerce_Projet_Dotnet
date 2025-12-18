using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceProject.Models
{
    [Table("LignePanier")]
    public class LignePanier
    {
        [Key]
        public int IdLignePanier { get; set; }

        // Foreign Keys
        [ForeignKey("Panier")]
        public int IdPanier { get; set; }

        [ForeignKey("Produit")]
        public int IdProduit { get; set; }

        [ForeignKey("FormatProduit")]
        public int? IdFormatProduit { get; set; } // Nullable if migration, but should be required logic-wise

        public int Quantite { get; set; } = 1;

        // Navigation properties
        public virtual Panier Panier { get; set; } = null!;
        public virtual Produit Produit { get; set; } = null!;
        public virtual FormatProduit? FormatProduit { get; set; }
    }
}
