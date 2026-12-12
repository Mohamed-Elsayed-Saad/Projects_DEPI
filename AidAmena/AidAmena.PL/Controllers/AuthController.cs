using AidAmena.BLL.DTOs.Auth;
using AidAmena.BLL.Interfaces;
using AidAmena.PL.Models.ViewModels.Auth;
using AidAmena.PL.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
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
        private readonly IEmailSender _emailSender;
        private readonly IAuthenticationSchemeProvider _schemeProvider;

        public AuthController(IAuthService authService, IEmailSender emailSender, IAuthenticationSchemeProvider schemeProvider)
        {
            _authService = authService;
            _emailSender = emailSender;
            _schemeProvider = schemeProvider;
        }

        [HttpGet]
        public async Task<IActionResult> ExternalLogin(string provider, string role = "Customer", string? returnUrl = null)
        {
            role = NormalizeRole(role);
            if (provider is not ("Google" or "Facebook") || await _schemeProvider.GetSchemeAsync(provider) is null)
            {
                TempData["AuthMessage"] = $"{provider} sign-in is not configured yet.";
                return RedirectToAction(role + "Login");
            }

            var properties = new AuthenticationProperties
            {
                RedirectUri = Url.Action(nameof(ExternalLoginCallback), "Auth")!
            };
            properties.Items["role"] = role;
            properties.Items["returnUrl"] = Url.IsLocalUrl(returnUrl) ? returnUrl : string.Empty;
            return Challenge(properties, provider);
        }

        [HttpGet]
        public async Task<IActionResult> ExternalLoginCallback()
        {
            var result = await HttpContext.AuthenticateAsync("ExternalCookie");
            var authItems = result.Properties?.Items;
            var role = NormalizeRole(authItems is not null && authItems.TryGetValue("role", out var savedRole) ? savedRole : "Customer");
            var returnUrl = authItems is not null && authItems.TryGetValue("returnUrl", out var savedReturnUrl) ? savedReturnUrl : null;
            if (!result.Succeeded || result.Principal is null)
            {
                await HttpContext.SignOutAsync("ExternalCookie");
                TempData["AuthMessage"] = "External sign-in could not be completed.";
                return RedirectToAction(role + "Login");
            }

            var email = result.Principal.FindFirstValue(ClaimTypes.Email) ?? result.Principal.FindFirstValue("email");
            var name = result.Principal.FindFirstValue(ClaimTypes.Name) ?? result.Principal.Identity?.Name ?? email ?? string.Empty;
            await HttpContext.SignOutAsync("ExternalCookie");
            if (string.IsNullOrWhiteSpace(email))
            {
                TempData["AuthMessage"] = "The provider did not share an email address. Use email and password or allow email access.";
                return RedirectToAction(role + "Login");
            }

            var account = _authService.LoginWithExternalProvider(email, name, role);
            if (!account.Success || account.User is null)
            {
                TempData["AuthMessage"] = account.Message ?? "Unable to sign in with this provider.";
                return RedirectToAction(role + "Login");
            }

            SaveSession(account.User);
            return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl)
                : RedirectAfterLogin(account.User);
        }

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
                VerifyUrl = Url.Action(nameof(ConfirmRegistrationOtp), "Auth") ?? "/Auth/ConfirmRegistrationOtp",
                ResendUrl = Url.Action(nameof(ResendRegistrationOtp), "Auth") ?? "/Auth/ResendRegistrationOtp"
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ResendRegistrationOtp()
        {
            var email = HttpContext.Session.GetString(PendingUserEmail);
            var name = HttpContext.Session.GetString(PendingUserName) ?? "there";
            if (string.IsNullOrWhiteSpace(email)) return Unauthorized(new { success = false, message = "Registration session expired." });
            var otp = _authService.CreateRegistrationOtp(email);
            if (!otp.Success || otp.Code is null) return BadRequest(new { success = false, message = otp.Message });
            try
            {
                await _emailSender.SendVerificationCodeAsync(email, name, otp.Code, HttpContext.RequestAborted);
                return Json(new { success = true });
            }
            catch (Exception)
            {
                return StatusCode(503, new { success = false, message = "Email delivery is not configured or is temporarily unavailable." });
            }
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
        public async Task<IActionResult> CustomerRegister(AuthRegisterViewModel model)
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
            await SendInitialOtp(result.User);
            return RedirectToAction(nameof(Verify), new { role = "Customer", email = result.User.Email, flow = "registration" });
        }

        [HttpGet]
        public IActionResult ArtisanRegister() => View(new AuthRegisterViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ArtisanRegister(AuthRegisterViewModel model)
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
            await SendInitialOtp(result.User);
            return RedirectToAction(nameof(Verify), new { role = "Artisan", email = result.User.Email, flow = "registration" });
        }

        private async Task SendInitialOtp(AuthUserDto user)
        {
            var otp = _authService.CreateRegistrationOtp(user.Email);
            if (!otp.Success || otp.Code is null)
            {
                TempData["AuthMessage"] = otp.Message ?? "Unable to create a verification code.";
                return;
            }
            try
            {
                await _emailSender.SendVerificationCodeAsync(user.Email, user.Name, otp.Code, HttpContext.RequestAborted);
            }
            catch (Exception)
            {
                TempData["AuthMessage"] = "Your account is pending. Email delivery is not configured yet; set up SMTP and request the code again.";
            }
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
