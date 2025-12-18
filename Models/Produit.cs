using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceProject.Models
{
    [Table("Produit")]
    public class Produit
    {
        [Key]
        public int IdProduit { get; set; }

        [Required(ErrorMessage = "Le nom du produit est obligatoire")]
        [StringLength(100)]
        public string NomProduit { get; set; } = string.Empty;

        [StringLength(300)]
        public string? DescriptionProduit { get; set; }

        [Required(ErrorMessage = "Le prix est obligatoire")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrixProduit { get; set; }

        [StringLength(300)]
        public string? ImageURL { get; set; }

        // REMOVED: StockProduit, Type, PdfPath (Moved to FormatProduit)

        // Foreign Key
        [ForeignKey("Categorie")]
        public int IdCategorie { get; set; }

        // Navigation properties
        public virtual Categorie Categorie { get; set; } = null!;
        public virtual ICollection<FormatProduit> Formats { get; set; } = new List<FormatProduit>();
        public virtual ICollection<LignePanier> LignesPaniers { get; set; } = new List<LignePanier>();
        public virtual ICollection<LigneCommande> LignesCommandes { get; set; } = new List<LigneCommande>();
    }
}
