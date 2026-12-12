using System.ComponentModel.DataAnnotations;

namespace AidAmena.PL.Models.ViewModels.Auth;

public sealed class AuthForgotPasswordViewModel
{
    [Required(ErrorMessage = "Email address is required")]
    [EmailAddress(ErrorMessage = "Enter a valid email address")]
    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = "Customer";
}
