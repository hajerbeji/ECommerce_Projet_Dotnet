using System.ComponentModel.DataAnnotations;

namespace ECommerceProject.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "L'email est requis")]
        [EmailAddress]
        [StringLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est requis")]
        public string MotDePasse { get; set; } = string.Empty;

        public bool Souvenir { get; set; } = false;
    }
}
