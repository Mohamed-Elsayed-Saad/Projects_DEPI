namespace AidAmena.PL.Models.ViewModels.Auth;

public sealed class AuthVerifyViewModel
{
    public string Email { get; init; } = string.Empty;
    public string Role { get; init; } = "Customer";
    public string RedirectUrl { get; init; } = "/Auth/CustomerLogin";
    public string VerifyUrl { get; init; } = string.Empty;
    public string ResendUrl { get; init; } = string.Empty;
    public string Flow { get; init; } = string.Empty;
}
