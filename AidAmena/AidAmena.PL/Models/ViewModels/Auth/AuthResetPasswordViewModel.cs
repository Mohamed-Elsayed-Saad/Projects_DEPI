using System.ComponentModel.DataAnnotations;

namespace AidAmena.PL.Models.ViewModels.Auth;

public sealed class AuthResetPasswordViewModel
{
    [Required, MinLength(8)]
    public string NewPassword { get; set; } = string.Empty;

    [Required, Compare(nameof(NewPassword))]
    public string ConfirmPassword { get; set; } = string.Empty;
}
