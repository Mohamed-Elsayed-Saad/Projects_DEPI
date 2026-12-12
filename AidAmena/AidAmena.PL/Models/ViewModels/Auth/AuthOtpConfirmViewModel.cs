using System.ComponentModel.DataAnnotations;

namespace AidAmena.PL.Models.ViewModels.Auth;

public sealed class AuthOtpConfirmViewModel
{
    [Required]
    public string Code { get; set; } = string.Empty;
}
