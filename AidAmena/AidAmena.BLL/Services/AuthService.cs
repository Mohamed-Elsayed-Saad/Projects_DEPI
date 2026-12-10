using System.Collections.Concurrent;
using System.Security.Cryptography;
using AidAmena.BLL.DTOs.Auth;
using AidAmena.BLL.Interfaces;
using AidAmena.DAL.Entities;

namespace AidAmena.BLL.Services
{
    // Temporary in-memory implementation for the prototype. Replace with repositories
    // when database migrations and persistence are added.
    public class AuthService : IAuthService
    {
        private static readonly ConcurrentDictionary<string, Account> Accounts = new(StringComparer.OrdinalIgnoreCase);

        public (bool Success, string? Message, AuthUserDto? User) Register(RegisterDto request)
        {
            if (request is null)
                return (false, "Registration data is required", null);

            var name = request.Name?.Trim() ?? string.Empty;
            var phone = request.Phone?.Trim() ?? string.Empty;
            var email = request.Email?.Trim() ?? string.Empty;
            var role = request.Role?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(name)) return (false, "Name is required", null);
            if (string.IsNullOrWhiteSpace(phone)) return (false, "Phone is required", null);
            if (!IsValidEmail(email)) return (false, "A valid email is required", null);
            if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
                return (false, "Password must be at least 8 characters", null);
            if (!role.Equals("Customer", StringComparison.OrdinalIgnoreCase) &&
                !role.Equals("Artisan", StringComparison.OrdinalIgnoreCase))
                return (false, "Role must be Customer or Artisan", null);

            if (role.Equals("Artisan", StringComparison.OrdinalIgnoreCase) &&
                (string.IsNullOrWhiteSpace(request.Profession) || string.IsNullOrWhiteSpace(request.NationalId)))
                return (false, "Profession and national ID are required for artisan accounts", null);

            var user = new User
            {
                Id = Guid.NewGuid().ToString(),
                Name = name,
                Phone = phone,
                Email = email,
                Role = role,
                Stauts = "PendingVerification",
                PasswordHash = HashPassword(request.Password)
            };

            var account = new Account(user, request.Area?.Trim(), request.Profession?.Trim(), request.NationalId?.Trim(), request.NationalIdExpiry?.Trim(), request.ExperienceYears, request.Bio?.Trim(), IsVerified: false);
            if (!Accounts.TryAdd(email, account))
                return (false, "An account with this email already exists", null);

            return (true, null, ToDto(user));
        }

        public (bool Success, string? Message, AuthUserDto? User) Login(LoginDto request)
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Identifier) || string.IsNullOrEmpty(request.Password))
                return (false, "Email/phone and password are required", null);

            var identifier = request.Identifier.Trim();

            // Prototype administrator account until persistent authentication is added.
            if (identifier.Equals("admin", StringComparison.OrdinalIgnoreCase) && request.Password == "admin123")
            {
                return (true, null, new AuthUserDto
                {
                    Id = "admin",
                    Name = "Admin",
                    Email = "admin@aidamena.local",
                    Phone = string.Empty,
                    Role = "Admin"
                });
            }

            var account = Accounts.Values.FirstOrDefault(a =>
                a.User.Email.Equals(identifier, StringComparison.OrdinalIgnoreCase) ||
                a.User.Phone.Equals(identifier, StringComparison.OrdinalIgnoreCase));

            if (account is null || !VerifyPassword(request.Password, account.User.PasswordHash))
                return (false, "Invalid email/phone or password", null);

            if (!account.User.Role.Equals(request.Role?.Trim(), StringComparison.OrdinalIgnoreCase))
                return (false, "This account does not belong to the selected role", null);

            if (!account.IsVerified)
                return (false, "Verify your account before signing in", null);

            return (true, null, ToDto(account.User));
        }

        public (bool Success, string? Message, AuthUserDto? User) ConfirmRegistration(string email, string code)
        {
            if (!string.Equals(code, "123456", StringComparison.Ordinal))
                return (false, "The verification code is incorrect", null);

            var key = email?.Trim() ?? string.Empty;
            if (!Accounts.TryGetValue(key, out var account))
                return (false, "The pending account could not be found", null);

            var verifiedAccount = account with { IsVerified = true };
            verifiedAccount.User.Stauts = "Active";
            Accounts[key] = verifiedAccount;
            return (true, null, ToDto(verifiedAccount.User));
        }

        private static AuthUserDto ToDto(User user) => new()
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Phone = user.Phone,
            Role = user.Role
        };

        private static bool IsValidEmail(string email) =>
            !string.IsNullOrWhiteSpace(email) &&
            System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$");

        private static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
            return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
        }

        private static bool VerifyPassword(string password, string storedValue)
        {
            var parts = storedValue.Split(':', 2);
            if (parts.Length != 2) return false;
            try
            {
                byte[] salt = Convert.FromBase64String(parts[0]);
                byte[] expected = Convert.FromBase64String(parts[1]);
                byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, expected.Length);
                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private sealed record Account(User User, string? Area, string? Profession, string? NationalId, string? NationalIdExpiry, int? ExperienceYears, string? Bio, bool IsVerified);
    }
}
