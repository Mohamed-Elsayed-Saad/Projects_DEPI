using System.ComponentModel.DataAnnotations;

namespace AidAmena.PL.Models.ViewModels.Auth
{
    public class AuthLoginViewModel
    {
        [Required(ErrorMessage = "Enter your email or mobile number")]
        public string Identifier { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter your password")]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}
