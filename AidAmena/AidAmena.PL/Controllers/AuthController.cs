using AidAmena.BLL.DTOs.Auth;
using AidAmena.BLL.Interfaces;
using AidAmena.PL.Models.ViewModels.Auth;
using Microsoft.AspNetCore.Mvc;

namespace AidAmena.PL.Controllers
{
    public class AuthController : Controller
    {
        private const string SessionUserId = "Auth.UserId";
        private const string SessionUserName = "Auth.UserName";
        private const string SessionUserRole = "Auth.Role";
        private const string SessionUserEmail = "Auth.Email";
        private const string SessionUserPhone = "Auth.Phone";
        private const string PendingUserId = "Auth.Pending.UserId";
        private const string PendingUserName = "Auth.Pending.UserName";
        private const string PendingUserRole = "Auth.Pending.Role";
        private const string PendingUserEmail = "Auth.Pending.Email";
        private const string PendingUserPhone = "Auth.Pending.Phone";
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService) => _authService = authService;

        [HttpGet]
        public IActionResult ForgotPassword(string role = "Customer", string? email = null) =>
            View(new AuthForgotPasswordViewModel { Role = NormalizeRole(role), Email = email ?? string.Empty });

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult ForgotPassword(AuthForgotPasswordViewModel model)
        {
            model.Role = NormalizeRole(model.Role);
            if (!ModelState.IsValid) return View(model);
            return RedirectToAction(nameof(Verify), new { role = model.Role, email = model.Email });
        }

        [HttpGet]
        public IActionResult Verify(string role = "Customer", string? email = null, string? flow = null)
        {
            var registrationFlow = string.Equals(flow, "registration", StringComparison.OrdinalIgnoreCase) &&
                                  !string.IsNullOrWhiteSpace(HttpContext.Session.GetString(PendingUserId));
            role = registrationFlow
                ? NormalizeRole(HttpContext.Session.GetString(PendingUserRole))
                : NormalizeRole(role);
            email = registrationFlow ? HttpContext.Session.GetString(PendingUserEmail) : email;

            return View(new AuthVerifyViewModel
            {
                Role = role,
                Email = email ?? string.Empty,
                Flow = registrationFlow ? "registration" : string.Empty,
                RedirectUrl = registrationFlow
                    ? (Url.Action("Index", role) ?? (role == "Artisan" ? "/Artisan" : "/Customer"))
                    : (Url.Action(role + "Login", "Auth") ?? "/Auth/CustomerLogin"),
                VerifyUrl = Url.Action(nameof(ConfirmRegistrationOtp), "Auth") ?? "/Auth/ConfirmRegistrationOtp"
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult ConfirmRegistrationOtp(AuthOtpConfirmViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false });

            var email = HttpContext.Session.GetString(PendingUserEmail);
            if (string.IsNullOrWhiteSpace(email))
                return Unauthorized(new { success = false });

            var result = _authService.ConfirmRegistration(email, model.Code);
            if (!result.Success || result.User is null)
                return BadRequest(new { success = false, message = result.Message });

            SaveSession(result.User);
            HttpContext.Session.Remove(PendingUserId);
            HttpContext.Session.Remove(PendingUserName);
            HttpContext.Session.Remove(PendingUserRole);
            HttpContext.Session.Remove(PendingUserEmail);
            HttpContext.Session.Remove(PendingUserPhone);
            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult CustomerLogin() => View(new AuthLoginViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult CustomerLogin(AuthLoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var result = _authService.Login(new LoginDto
            {
                Identifier = model.Identifier,
                Password = model.Password,
                Role = "Customer"
            });
            if (!result.Success || result.User is null)
            {
                ModelState.AddModelError(string.Empty, result.Message ?? "Unable to sign in");
                return View(model);
            }
            SaveSession(result.User);
            return RedirectAfterLogin(result.User);
        }

        [HttpGet]
        public IActionResult ArtisanLogin() => View(new AuthLoginViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult ArtisanLogin(AuthLoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var result = _authService.Login(new LoginDto
            {
                Identifier = model.Identifier,
                Password = model.Password,
                Role = "Artisan"
            });
            if (!result.Success || result.User is null)
            {
                ModelState.AddModelError(string.Empty, result.Message ?? "Unable to sign in");
                return View(model);
            }
            SaveSession(result.User);
            return RedirectAfterLogin(result.User);
        }

        [HttpGet]
        public IActionResult CustomerRegister() => View(new AuthRegisterViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult CustomerRegister(AuthRegisterViewModel model)
        {
            if (!model.TermsAccepted)
                ModelState.AddModelError(string.Empty, "Accept the terms to create an account");
            if (!ModelState.IsValid) return View(model);
            var result = _authService.Register(ToRegisterDto(model, "Customer"));
            if (!result.Success || result.User is null)
            {
                ModelState.AddModelError(string.Empty, result.Message ?? "Unable to create account");
                return View(model);
            }
            StorePendingUser(result.User);
            return RedirectToAction(nameof(Verify), new { role = "Customer", email = result.User.Email, flow = "registration" });
        }

        [HttpGet]
        public IActionResult ArtisanRegister() => View(new AuthRegisterViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult ArtisanRegister(AuthRegisterViewModel model)
        {
            if (!string.Equals(model.Password, model.ConfirmPassword, StringComparison.Ordinal))
                ModelState.AddModelError(nameof(model.ConfirmPassword), "Passwords do not match");
            if (string.IsNullOrWhiteSpace(model.Profession))
                ModelState.AddModelError(nameof(model.Profession), "Select your trade");
            if (string.IsNullOrWhiteSpace(model.NationalId))
                ModelState.AddModelError(nameof(model.NationalId), "National ID is required");
            if (string.IsNullOrWhiteSpace(model.NationalIdExpiry))
                ModelState.AddModelError(nameof(model.NationalIdExpiry), "ID expiry is required");
            if (!model.TermsAccepted)
                ModelState.AddModelError(string.Empty, "Accept the terms to submit your application");
            if (!ModelState.IsValid) return View(model);

            var result = _authService.Register(ToRegisterDto(model, "Artisan"));
            if (!result.Success || result.User is null)
            {
                ModelState.AddModelError(string.Empty, result.Message ?? "Unable to create account");
                return View(model);
            }
            StorePendingUser(result.User);
            return RedirectToAction(nameof(Verify), new { role = "Artisan", email = result.User.Email, flow = "registration" });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            var role = NormalizeRole(HttpContext.Session.GetString(SessionUserRole));
            HttpContext.Session.Clear();
            return RedirectToAction(role + "Login", "Auth");
        }

        private RegisterDto ToRegisterDto(AuthRegisterViewModel model, string role) => new()
        {
            Name = model.Name,
            Phone = model.Phone,
            Area = model.Area,
            Email = model.Email,
            Password = model.Password,
            Role = role,
            Profession = model.Profession,
            NationalId = model.NationalId,
            NationalIdExpiry = model.NationalIdExpiry,
            ExperienceYears = ParseExperience(model.ExperienceRange),
            Bio = model.Bio
        };

        private static int? ParseExperience(string? range)
        {
            if (string.IsNullOrWhiteSpace(range)) return null;
            var lastPart = range.Split(new[] { '–', '—', '-' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).LastOrDefault();
            if (lastPart is null) return null;
            lastPart = lastPart.TrimEnd('+');
            return int.TryParse(lastPart, out var years) ? years : null;
        }

        private static string NormalizeRole(string? role) =>
            string.Equals(role, "Artisan", StringComparison.OrdinalIgnoreCase) ? "Artisan" : "Customer";

        private void SaveSession(AuthUserDto user)
        {
            HttpContext.Session.Remove(PendingUserId);
            HttpContext.Session.Remove(PendingUserName);
            HttpContext.Session.Remove(PendingUserRole);
            HttpContext.Session.Remove(PendingUserEmail);
            HttpContext.Session.Remove(PendingUserPhone);
            HttpContext.Session.SetString(SessionUserId, user.Id);
            HttpContext.Session.SetString(SessionUserName, user.Name);
            HttpContext.Session.SetString(SessionUserRole, user.Role);
            HttpContext.Session.SetString(SessionUserEmail, user.Email);
            HttpContext.Session.SetString(SessionUserPhone, user.Phone);
        }

        private void StorePendingUser(AuthUserDto user)
        {
            HttpContext.Session.Remove(SessionUserId);
            HttpContext.Session.Remove(SessionUserName);
            HttpContext.Session.Remove(SessionUserRole);
            HttpContext.Session.Remove(SessionUserEmail);
            HttpContext.Session.Remove(SessionUserPhone);
            HttpContext.Session.SetString(PendingUserId, user.Id);
            HttpContext.Session.SetString(PendingUserName, user.Name);
            HttpContext.Session.SetString(PendingUserRole, user.Role);
            HttpContext.Session.SetString(PendingUserEmail, user.Email);
            HttpContext.Session.SetString(PendingUserPhone, user.Phone);
        }

        private IActionResult RedirectAfterLogin(AuthUserDto user) =>
            user.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                ? RedirectToAction("Index", "Admin")
                : RedirectToAction("Index", user.Role.Equals("Artisan", StringComparison.OrdinalIgnoreCase) ? "Artisan" : "Customer");
    }
}
