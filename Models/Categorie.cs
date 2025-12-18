using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceProject.Models
{
    [Table("Categorie")]
    public class Categorie
    {
        [Key]
        public int IdCategorie { get; set; }

        [Required(ErrorMessage = "Le nom de catégorie est obligatoire")]
        [StringLength(100)]
        public string NomCategorie { get; set; } = string.Empty;

        [StringLength(300)]
        public string? DescriptionCategorie { get; set; }

        // Navigation property
        public virtual ICollection<Produit> Produits { get; set; } = new List<Produit>();
    }
}
