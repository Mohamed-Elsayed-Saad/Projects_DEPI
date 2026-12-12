using AidAmena.BLL.DTOs.Auth;

namespace AidAmena.BLL.Interfaces
{
    public interface IAuthService
    {
        (bool Success, string? Message, AuthUserDto? User) Register(RegisterDto request);
        (bool Success, string? Message, AuthUserDto? User) Login(LoginDto request);
        (bool Success, string? Message, string? Code) CreateRegistrationOtp(string email);
        (bool Success, string? Message, AuthUserDto? User) ConfirmRegistration(string email, string code);
        (bool Success, string? Message, AuthUserDto? User) LoginWithExternalProvider(string email, string name, string role);
    }
}
