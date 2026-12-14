using System.ComponentModel.DataAnnotations;

namespace AidAmena.PL.Models.ViewModels.Auth
{
    public class AuthRegisterViewModel
    {
        [Required(ErrorMessage = "Full name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile number is required")]
        public string Phone { get; set; } = string.Empty;

        public string Area { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Select a village")]
        public int VillageId { get; set; }

        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
        public string Password { get; set; } = string.Empty;

        public string? ConfirmPassword { get; set; }
        public string? Profession { get; set; }
        [Range(typeof(decimal), "1", "100000", ErrorMessage = "Enter a base price between EGP 1 and EGP 100,000")]
        public decimal? BasePrice { get; set; }
        public string? NationalId { get; set; }
        public string? NationalIdExpiry { get; set; }
        public string? ExperienceRange { get; set; }
        public string? Bio { get; set; }
        public IFormFile? NationalIdFront { get; set; }
        public IFormFile? NationalIdBack { get; set; }
        public IFormFile? CriminalRecord { get; set; }
        public IFormFile? TradeLicense { get; set; }
        public bool TermsAccepted { get; set; }
    }
}
