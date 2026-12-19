using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using AidAmena.BLL.DTOs.Auth;
using AidAmena.BLL.Interfaces;
using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Enum;
using Microsoft.EntityFrameworkCore;

namespace AidAmena.BLL.Services
{
    public class AuthService : IAuthService
    {
        private static readonly ConcurrentDictionary<string, Account> Accounts = new(StringComparer.OrdinalIgnoreCase);
        private static readonly ConcurrentDictionary<string, PasswordResetOtp> PasswordResetOtps = new(StringComparer.OrdinalIgnoreCase);
        private readonly AidAmenaDbContext _context;

        public AuthService(AidAmenaDbContext context) => _context = context;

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

            if (request.VillageId <= 0)
                return (false, "Select a governorate, city, and village", null);
            var homeVillage = _context.Villages.Include(village => village.City)
                .FirstOrDefault(village => village.Id == request.VillageId);
            if (homeVillage?.City is null)
                return (false, "The selected village is not valid", null);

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

            if (_context.Users.Any(existing => existing.Email == email))
                return (false, "An account with this email already exists", null);

            var account = new Account(user, request.Area?.Trim(), request.Profession?.Trim(), request.NationalId?.Trim(), request.NationalIdExpiry?.Trim(), request.ExperienceYears, request.Bio?.Trim(), IsVerified: false);
            if (!Accounts.TryAdd(email, account))
                return (false, "An account with this email already exists", null);

            try
            {
                _context.Users.Add(user);
                if (role.Equals("Customer", StringComparison.OrdinalIgnoreCase))
                {
                    var customer = new Customer { Id = user.Id, User = user, HomeVillageId = homeVillage.Id, HomeVillage = homeVillage };
                    user.Customer = customer;
                    _context.Addresses.Add(new Address
                    {
                        Label = "Home", Street = "Home address", VillageId = homeVillage.Id,
                        UserId = user.Id, User = user
                    });
                }
                else
                {
                    var artisan = new Artisan
                    {
                        Id = Guid.NewGuid().ToString(),
                        UserId = user.Id,
                        HomeVillageId = homeVillage.Id,
                        HomeVillage = homeVillage,
                        ServedCities = new List<City> { homeVillage.City },
                        NationalId = request.NationalId!.Trim(),
                        Profession = request.Profession!.Trim(),
                        BasePrice = request.BasePrice,
                        Bio = request.Bio?.Trim(),
                        NationalIdExpiry = DateTime.TryParse(request.NationalIdExpiry, out var expiry) ? expiry : null,
                        ExperienceYears = request.ExperienceYears ?? 0,
                        VerificationStatus = VerificationStatus.UnderReview,
                        AvailabilityStatus = AvailabilityStatus.Offline,
                        Balance = 0,
                        AvgRating = 0,
                        CompletedJobs = 0,
                        SubCategories = _context.SubCategories.Include(service => service.Category).AsEnumerable()
                            .Where(service => TradeServiceMatcher.Matches(request.Profession, service.Name, service.Category?.Name)).ToList()
                    };
                    _context.Artisans.Add(artisan);
                }

                _context.SaveChanges();
            }
            catch (DbUpdateException)
            {
                Accounts.TryRemove(email, out _);
                return (false, "Could not save the account. Check that the email and profile details are unique and valid.", null);
            }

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

            var user = _context.Users.AsNoTracking().FirstOrDefault(a =>
                a.Email == identifier || a.Phone == identifier);

            if (user is null || !VerifyPassword(request.Password, user.PasswordHash))
                return (false, "Invalid email/phone or password", null);

            if (!user.Role.Equals(request.Role?.Trim(), StringComparison.OrdinalIgnoreCase))
                return (false, "This account does not belong to the selected role", null);

            if (!string.Equals(user.Stauts, "Active", StringComparison.OrdinalIgnoreCase))
                return (false, "Verify your account before signing in", null);

            return (true, null, ToDto(user));
        }

        public (bool Success, string? Message, string? Code) CreateRegistrationOtp(string email)
        {
            var key = email?.Trim() ?? string.Empty;
            if (!Accounts.TryGetValue(key, out var account))
                return (false, "The pending account could not be found", null);

            if (account.OtpSentAt is not null && DateTimeOffset.UtcNow - account.OtpSentAt < TimeSpan.FromSeconds(30))
                return (false, "Please wait before requesting another code", null);

            var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            Accounts[key] = account with
            {
                OtpHash = HashOtp(key, code),
                OtpExpiresAt = DateTimeOffset.UtcNow.AddMinutes(10),
                OtpAttempts = 0,
                OtpSentAt = DateTimeOffset.UtcNow
            };
            return (true, null, code);
        }

        public (bool Success, string? Message, AuthUserDto? User) ConfirmRegistration(string email, string code)
        {
            var key = email?.Trim() ?? string.Empty;
            if (!Accounts.TryGetValue(key, out var account))
                return (false, "The pending account could not be found", null);
            if (account.IsVerified)
                return (false, "This account is already verified", null);
            if (account.OtpExpiresAt is null || account.OtpExpiresAt < DateTimeOffset.UtcNow || account.OtpHash is null || account.OtpHash.Length == 0)
                return (false, "The verification code expired. Request a new one.", null);
            if (account.OtpAttempts >= 5)
                return (false, "Too many incorrect attempts. Request a new code.", null);
            if (!CryptographicOperations.FixedTimeEquals(HashOtp(key, code), account.OtpHash))
            {
                Accounts[key] = account with { OtpAttempts = account.OtpAttempts + 1 };
                return (false, "The verification code is incorrect", null);
            }

            var verifiedAccount = account with { IsVerified = true };
            verifiedAccount.User.Stauts = "Active";
            var persistedUser = _context.Users.FirstOrDefault(user => user.Id == verifiedAccount.User.Id);
            if (persistedUser is null)
                return (false, "The pending account could not be found", null);
            persistedUser.Stauts = "Active";
            _context.SaveChanges();
            Accounts[key] = verifiedAccount;
            return (true, null, ToDto(persistedUser));
        }

        public (bool Success, string? Message, string? Code, string? Name) CreatePasswordResetOtp(string email)
        {
            var key = email?.Trim() ?? string.Empty;
            var user = _context.Users.AsNoTracking().FirstOrDefault(candidate =>
                candidate.Email == key && candidate.Stauts == "Active");
            if (user is null)
                return (false, "If an active account uses this email, a verification code will be sent.", null, null);

            if (PasswordResetOtps.TryGetValue(key, out var current) && DateTimeOffset.UtcNow - current.SentAt < TimeSpan.FromSeconds(30))
                return (false, "Please wait before requesting another code", null, user.Name);

            var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            PasswordResetOtps[key] = new PasswordResetOtp(
                HashOtp(key, code), DateTimeOffset.UtcNow.AddMinutes(10), DateTimeOffset.UtcNow);
            return (true, null, code, user.Name);
        }

        public (bool Success, string? Message) ConfirmPasswordResetOtp(string email, string code)
        {
            var key = email?.Trim() ?? string.Empty;
            if (!PasswordResetOtps.TryGetValue(key, out var reset))
                return (false, "The verification code is invalid or expired. Request a new code.");
            if (reset.ExpiresAt < DateTimeOffset.UtcNow)
                return (false, "The verification code expired. Request a new one.");
            if (reset.Attempts >= 5)
                return (false, "Too many incorrect attempts. Request a new code.");
            if (!CryptographicOperations.FixedTimeEquals(HashOtp(key, code), reset.OtpHash))
            {
                PasswordResetOtps[key] = reset with { Attempts = reset.Attempts + 1 };
                return (false, "The verification code is incorrect.");
            }

            PasswordResetOtps[key] = reset with { IsVerified = true };
            return (true, null);
        }

        public (bool Success, string? Message) ResetPassword(string email, string newPassword)
        {
            var key = email?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 8)
                return (false, "Password must be at least 8 characters.");
            if (!PasswordResetOtps.TryGetValue(key, out var reset) || !reset.IsVerified || reset.ExpiresAt < DateTimeOffset.UtcNow)
                return (false, "Verify the email code before changing the password.");

            var user = _context.Users.FirstOrDefault(candidate => candidate.Email == key && candidate.Stauts == "Active");
            if (user is null)
                return (false, "The account could not be found.");

            user.PasswordHash = HashPassword(newPassword);
            _context.SaveChanges();
            PasswordResetOtps.TryRemove(key, out _);
            return (true, null);
        }

        public (bool Success, string? Message, AuthUserDto? User) LoginWithExternalProvider(string email, string name, string role)
        {
            email = email?.Trim() ?? string.Empty;
            role = role?.Trim() ?? string.Empty;
            if (!IsValidEmail(email)) return (false, "The provider did not return a verified email address", null);
            if (!role.Equals("Customer", StringComparison.OrdinalIgnoreCase) && !role.Equals("Artisan", StringComparison.OrdinalIgnoreCase))
                return (false, "Invalid account role", null);

            var existingUser = _context.Users.AsNoTracking().FirstOrDefault(user => user.Email == email);
            if (existingUser is not null)
            {
                if (!existingUser.Role.Equals(role, StringComparison.OrdinalIgnoreCase))
                    return (false, "This email is registered under a different account type", null);
                if (!string.Equals(existingUser.Stauts, "Active", StringComparison.OrdinalIgnoreCase))
                    return (false, "Verify your account before signing in", null);
                return (true, null, ToDto(existingUser));
            }

            if (!role.Equals("Customer", StringComparison.OrdinalIgnoreCase))
                return (false, "Create your artisan profile first, then use Google or Facebook to sign in", null);

            var user = new User
            {
                Id = Guid.NewGuid().ToString(), Name = string.IsNullOrWhiteSpace(name) ? email : name.Trim(),
                Phone = string.Empty, Email = email, Role = "Customer", Stauts = "Active", PasswordHash = string.Empty
            };
            user.Customer = new Customer { Id = user.Id, User = user };
            _context.Users.Add(user);
            try
            {
                _context.SaveChanges();
            }
            catch (DbUpdateException)
            {
                var racedUser = _context.Users.AsNoTracking().FirstOrDefault(candidate => candidate.Email == email);
                if (racedUser is not null && racedUser.Role.Equals(role, StringComparison.OrdinalIgnoreCase))
                    return (true, null, ToDto(racedUser));
                return (false, "Could not save this account. The email may already be in use.", null);
            }
            return (true, null, ToDto(user));
        }

        private static byte[] HashOtp(string email, string code) =>
            SHA256.HashData(Encoding.UTF8.GetBytes(email.ToUpperInvariant() + ":" + code));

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

        private sealed record Account(User User, string? Area, string? Profession, string? NationalId, string? NationalIdExpiry, int? ExperienceYears, string? Bio, bool IsVerified,
            byte[]? OtpHash = null, DateTimeOffset? OtpExpiresAt = null, int OtpAttempts = 0, DateTimeOffset? OtpSentAt = null);
        private sealed record PasswordResetOtp(byte[] OtpHash, DateTimeOffset ExpiresAt, DateTimeOffset SentAt, int Attempts = 0, bool IsVerified = false);
    }
}
