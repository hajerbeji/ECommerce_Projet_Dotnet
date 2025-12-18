using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceProject.Models
{
    [Table("Adresse")]
    public class Adresse
    {
        [Key]
        public int IdAdresse { get; set; }

        [Required]
        [StringLength(100)]
        public string Rue { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Ville { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string CodePostal { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Pays { get; set; } = string.Empty;

        // Navigation properties
        public virtual ICollection<Commande> Commandes { get; set; } = new List<Commande>();
    }
}
