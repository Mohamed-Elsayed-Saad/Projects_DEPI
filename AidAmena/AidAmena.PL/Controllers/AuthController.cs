using AidAmena.BLL.DTOs.Auth;
using AidAmena.BLL.Interfaces;
using AidAmena.PL.Models.ViewModels.Auth;
using AidAmena.PL.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using AidAmena.DAL.Database;
using Microsoft.EntityFrameworkCore;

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
        private const string PasswordResetEmail = "Auth.Reset.Email";
        private const string PasswordResetRole = "Auth.Reset.Role";
        private const string PasswordResetVerified = "Auth.Reset.Verified";
        private readonly IAuthService _authService;
        private readonly IEmailSender _emailSender;
        private readonly IAuthenticationSchemeProvider _schemeProvider;
        private readonly AidAmenaDbContext _db;
        private readonly ILogger<AuthController> _logger;
        private readonly IWebHostEnvironment _environment;

        public AuthController(IAuthService authService, IEmailSender emailSender, IAuthenticationSchemeProvider schemeProvider, AidAmenaDbContext db, ILogger<AuthController> logger, IWebHostEnvironment environment)
        {
            _authService = authService;
            _emailSender = emailSender;
            _schemeProvider = schemeProvider;
            _db = db;
            _logger = logger;
            _environment = environment;
        }

        [HttpGet("/Auth/Data/governorates")]
        public async Task<IActionResult> RegistrationGovernorates() => Json(await _db.Governorates.AsNoTracking()
            .OrderBy(item => item.Name).Select(item => new { id = item.Id, name = item.Name, nameAr = item.NameAr }).ToListAsync());

        [HttpGet("/Auth/Data/cities")]
        public async Task<IActionResult> RegistrationCities(int governorateId) => Json(await _db.Cities.AsNoTracking()
            .Where(item => item.GovernorateId == governorateId).OrderBy(item => item.Name)
            .Select(item => new { id = item.Id, name = item.Name, nameAr = item.NameAr }).ToListAsync());

        [HttpGet("/Auth/Data/villages")]
        public async Task<IActionResult> RegistrationVillages(int cityId) => Json(await _db.Villages.AsNoTracking()
            .Where(item => item.CityId == cityId).OrderBy(item => item.Name)
            .Select(item => new { id = item.Id, name = item.Name, nameAr = item.NameAr }).ToListAsync());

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
            await SignInApplicationCookieAsync(account.User, rememberMe: false);
            return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl)
                : RedirectAfterLogin(account.User);
        }

        [HttpGet]
        public IActionResult ExternalLoginCancelled(string role = "Customer")
        {
            role = NormalizeRole(role);
            TempData["AuthMessage"] = "Facebook sign-in did not finish. You can try again or sign in with your email and password.";
            TempData["AuthMessageAr"] = "لم يكتمل تسجيل الدخول بفيسبوك. يمكنك المحاولة مجددًا أو تسجيل الدخول بالبريد الإلكتروني وكلمة المرور.";
            return RedirectToAction(role + "Login");
        }

        [HttpGet]
        public IActionResult ForgotPassword(string role = "Customer", string? email = null) =>
            View(new AuthForgotPasswordViewModel { Role = NormalizeRole(role), Email = email ?? string.Empty });

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(AuthForgotPasswordViewModel model)
        {
            model.Role = NormalizeRole(model.Role);
            if (!ModelState.IsValid) return View(model);

            var email = model.Email.Trim();
            HttpContext.Session.SetString(PasswordResetEmail, email);
            HttpContext.Session.SetString(PasswordResetRole, model.Role);
            HttpContext.Session.Remove(PasswordResetVerified);

            var otp = _authService.CreatePasswordResetOtp(email);
            if (otp.Success && otp.Code is not null)
            {
                try
                {
                    await _emailSender.SendVerificationCodeAsync(email, otp.Name ?? string.Empty, otp.Code,
                        "إعادة تعيين كلمة المرور", HttpContext.RequestAborted);
                }
                catch (Exception exception)
                {
                    _logger.LogError(exception, "Failed to send password reset OTP to {Email}", email);
                    TempData["AuthMessage"] = EmailSendFailureMessage(exception);
                }
            }
            else
            {
                TempData["AuthMessage"] = "If an active account uses this email, a verification code will be sent.";
            }

            return RedirectToAction(nameof(Verify), new { role = model.Role, flow = "password-reset" });
        }

        [HttpGet]
        public IActionResult Verify(string role = "Customer", string? email = null, string? flow = null)
        {
            var isRegistrationRequest = string.Equals(flow, "registration", StringComparison.OrdinalIgnoreCase);
            var hasPendingUser = !string.IsNullOrWhiteSpace(HttpContext.Session.GetString(PendingUserId));
            if (isRegistrationRequest && !hasPendingUser)
            {
                role = NormalizeRole(role);
                TempData["AuthMessage"] = "Your registration session expired. Please submit the registration form again.";
                TempData["AuthMessageAr"] = "انتهت جلسة التسجيل. من فضلك أرسل نموذج التسجيل مرة أخرى.";
                return RedirectToAction(role + "Login");
            }
            var registrationFlow = isRegistrationRequest && hasPendingUser;
            var passwordResetFlow = string.Equals(flow, "password-reset", StringComparison.OrdinalIgnoreCase) &&
                                    !string.IsNullOrWhiteSpace(HttpContext.Session.GetString(PasswordResetEmail));
            role = registrationFlow ? NormalizeRole(HttpContext.Session.GetString(PendingUserRole))
                : passwordResetFlow ? NormalizeRole(HttpContext.Session.GetString(PasswordResetRole))
                : NormalizeRole(role);
            email = registrationFlow ? HttpContext.Session.GetString(PendingUserEmail)
                : passwordResetFlow ? HttpContext.Session.GetString(PasswordResetEmail) : email;

            return View(new AuthVerifyViewModel
            {
                Role = role,
                Email = email ?? string.Empty,
                Flow = registrationFlow ? "registration" : passwordResetFlow ? "password-reset" : string.Empty,
                RedirectUrl = passwordResetFlow ? (Url.Action(nameof(ResetPassword), "Auth") ?? "/Auth/ResetPassword")
                    : registrationFlow ? (role == "Artisan"
                        ? (Url.Action("Dashboard", "Artisan") ?? "/Artisan/Dashboard")
                        : (Url.Action("Index", "Customer") ?? "/Customer"))
                    : (Url.Action(role + "Login", "Auth") ?? "/Auth/CustomerLogin"),
                VerifyUrl = passwordResetFlow
                    ? (Url.Action(nameof(ConfirmPasswordResetOtp), "Auth") ?? "/Auth/ConfirmPasswordResetOtp")
                    : (Url.Action(nameof(ConfirmRegistrationOtp), "Auth") ?? "/Auth/ConfirmRegistrationOtp"),
                ResendUrl = passwordResetFlow
                    ? (Url.Action(nameof(ResendPasswordResetOtp), "Auth") ?? "/Auth/ResendPasswordResetOtp")
                    : (Url.Action(nameof(ResendRegistrationOtp), "Auth") ?? "/Auth/ResendRegistrationOtp")
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ResendPasswordResetOtp()
        {
            var email = HttpContext.Session.GetString(PasswordResetEmail);
            if (string.IsNullOrWhiteSpace(email))
                return Unauthorized(new { success = false, message = "Password reset session expired." });

            var otp = _authService.CreatePasswordResetOtp(email);
            if (!otp.Success || otp.Code is null)
                return BadRequest(new { success = false, message = otp.Message });

            try
            {
                await _emailSender.SendVerificationCodeAsync(email, otp.Name ?? string.Empty, otp.Code,
                    "إعادة تعيين كلمة المرور", HttpContext.RequestAborted);
                return Json(new { success = true });
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to resend password reset OTP to {Email}", email);
                return StatusCode(503, new { success = false, message = EmailSendFailureMessage(exception) });
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult ConfirmPasswordResetOtp(AuthOtpConfirmViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false });
            var email = HttpContext.Session.GetString(PasswordResetEmail);
            if (string.IsNullOrWhiteSpace(email))
                return Unauthorized(new { success = false });

            var result = _authService.ConfirmPasswordResetOtp(email, model.Code);
            if (!result.Success)
                return BadRequest(new { success = false, message = result.Message });

            HttpContext.Session.SetString(PasswordResetVerified, "true");
            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult ResetPassword()
        {
            if (HttpContext.Session.GetString(PasswordResetVerified) != "true" ||
                string.IsNullOrWhiteSpace(HttpContext.Session.GetString(PasswordResetEmail)))
                return RedirectToAction(nameof(ForgotPassword));
            return View(new AuthResetPasswordViewModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult ResetPassword(AuthResetPasswordViewModel model)
        {
            if (HttpContext.Session.GetString(PasswordResetVerified) != "true" ||
                string.IsNullOrWhiteSpace(HttpContext.Session.GetString(PasswordResetEmail)))
                return RedirectToAction(nameof(ForgotPassword));
            if (!ModelState.IsValid)
                return View(model);

            var email = HttpContext.Session.GetString(PasswordResetEmail)!;
            var result = _authService.ResetPassword(email, model.NewPassword);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message ?? "Unable to reset password.");
                return View(model);
            }

            var role = NormalizeRole(HttpContext.Session.GetString(PasswordResetRole));
            HttpContext.Session.Remove(PasswordResetEmail);
            HttpContext.Session.Remove(PasswordResetRole);
            HttpContext.Session.Remove(PasswordResetVerified);
            TempData["AuthMessage"] = "Your password has been reset. Sign in with the new password.";
            return RedirectToAction(role + "Login");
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
                await _emailSender.SendVerificationCodeAsync(email, name, otp.Code, "تأكيد حسابك في إيد أمينة", HttpContext.RequestAborted);
                return Json(new { success = true });
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to resend registration OTP to {Email}", email);
                return StatusCode(503, new { success = false, message = EmailSendFailureMessage(exception) });
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmRegistrationOtp(AuthOtpConfirmViewModel model)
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
            await SignInApplicationCookieAsync(result.User, rememberMe: false);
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
        public async Task<IActionResult> CustomerLogin(AuthLoginViewModel model)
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
            await SignInApplicationCookieAsync(result.User, model.RememberMe && result.User.Role != "Admin");
            return RedirectAfterLogin(result.User);
        }

        [HttpGet]
        public IActionResult ArtisanLogin() => View(new AuthLoginViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ArtisanLogin(AuthLoginViewModel model)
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
            await SignInApplicationCookieAsync(result.User, model.RememberMe);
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
            return RedirectToAction(nameof(Verify), new { role = "Customer", flow = "registration" });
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
            if (model.BasePrice is null or < 1 or > 100000)
                ModelState.AddModelError(nameof(model.BasePrice), "Enter a base price between EGP 1 and EGP 100,000");
            if (string.IsNullOrWhiteSpace(model.NationalId))
                ModelState.AddModelError(nameof(model.NationalId), "National ID is required");
            if (string.IsNullOrWhiteSpace(model.NationalIdExpiry))
                ModelState.AddModelError(nameof(model.NationalIdExpiry), "ID expiry is required");
            if (model.NationalIdFront is null || model.NationalIdFront.Length == 0)
                ModelState.AddModelError(nameof(model.NationalIdFront), "Upload the front of your national ID");
            if (model.NationalIdBack is null || model.NationalIdBack.Length == 0)
                ModelState.AddModelError(nameof(model.NationalIdBack), "Upload the back of your national ID");
            foreach (var (field, file) in new[] { (nameof(model.NationalIdFront), model.NationalIdFront), (nameof(model.NationalIdBack), model.NationalIdBack), (nameof(model.CriminalRecord), model.CriminalRecord), (nameof(model.TradeLicense), model.TradeLicense) })
            {
                if (file is null || file.Length == 0) continue;
                if (file.Length > 8 * 1024 * 1024 || file.ContentType.ToLowerInvariant() is not ("image/jpeg" or "image/png" or "image/webp"))
                    ModelState.AddModelError(field, "Documents must be JPEG, PNG, or WebP images up to 8 MB each");
            }
            if (!model.TermsAccepted)
                ModelState.AddModelError(string.Empty, "Accept the terms to submit your application");
            if (!ModelState.IsValid)
            {
                var invalidFields = ModelState.Where(entry => entry.Value?.Errors.Count > 0)
                    .Select(entry => entry.Key).ToArray();
                _logger.LogWarning("Artisan registration validation failed for fields: {Fields}", string.Join(", ", invalidFields));
                ViewBag.WizardStep = ArtisanRegistrationStep(invalidFields);
                return View(model);
            }

            var result = _authService.Register(ToRegisterDto(model, "Artisan"));
            if (!result.Success || result.User is null)
            {
                ModelState.AddModelError(string.Empty, result.Message ?? "Unable to create account");
                ViewBag.WizardStep = 1;
                return View(model);
            }
            await SaveArtisanDocuments(result.User.Id, model);
            StorePendingUser(result.User);
            await SendInitialOtp(result.User);
            return RedirectToAction(nameof(Verify), new { role = "Artisan", flow = "registration" });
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
                await _emailSender.SendVerificationCodeAsync(user.Email, user.Name, otp.Code, "تأكيد حسابك في إيد أمينة", HttpContext.RequestAborted);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to send initial registration OTP to {Email}", user.Email);
                TempData["AuthMessage"] = EmailSendFailureMessage(exception);
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            var currentRole = HttpContext.Session.GetString(SessionUserRole);
            var role = string.Equals(currentRole, "Artisan", StringComparison.OrdinalIgnoreCase) ? "Artisan" : "Customer";
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync("ApplicationCookie");
            return RedirectToAction(role + "Login", "Auth");
        }

        private Task SignInApplicationCookieAsync(AuthUserDto user, bool rememberMe)
        {
            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.Name ?? string.Empty),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(ClaimTypes.MobilePhone, user.Phone ?? string.Empty),
                new Claim(ClaimTypes.Role, user.Role)
            }, "ApplicationCookie");

            var properties = new AuthenticationProperties
            {
                IsPersistent = rememberMe,
                AllowRefresh = true
            };
            if (rememberMe)
                properties.ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30);

            return HttpContext.SignInAsync("ApplicationCookie", new ClaimsPrincipal(identity), properties);
        }

        private RegisterDto ToRegisterDto(AuthRegisterViewModel model, string role) => new()
        {
            Name = model.Name,
            Phone = model.Phone,
            Area = model.Area,
            VillageId = model.VillageId,
            Email = model.Email,
            Password = model.Password,
            Role = role,
            Profession = model.Profession,
            BasePrice = model.BasePrice ?? 0,
            NationalId = model.NationalId,
            NationalIdExpiry = model.NationalIdExpiry,
            ExperienceYears = ParseExperience(model.ExperienceRange),
            Bio = model.Bio
        };

        private async Task SaveArtisanDocuments(string userId, AuthRegisterViewModel model)
        {
            var artisan = await _db.Artisans.FirstOrDefaultAsync(item => item.UserId == userId);
            if (artisan is null) return;

            var uploadsRoot = Path.Combine(_environment.ContentRootPath, ".app-data", "verification-documents", artisan.Id);
            Directory.CreateDirectory(uploadsRoot);
            var files = new (string Name, IFormFile? File)[]
            {
                ("National ID front", model.NationalIdFront),
                ("National ID back", model.NationalIdBack),
                ("Criminal record", model.CriminalRecord),
                ("Trade licence", model.TradeLicense)
            };

            foreach (var (name, file) in files)
            {
                if (file is null || file.Length == 0) continue;
                if (file.Length > 8 * 1024 * 1024)
                    continue;
                var extension = file.ContentType.ToLowerInvariant() switch
                {
                    "image/jpeg" => ".jpg",
                    "image/png" => ".png",
                    "image/webp" => ".webp",
                    _ => string.Empty
                };
                if (string.IsNullOrEmpty(extension)) continue;
                var storedName = $"{Guid.NewGuid():N}{extension}";
                await using (var stream = System.IO.File.Create(Path.Combine(uploadsRoot, storedName)))
                    await file.CopyToAsync(stream, HttpContext.RequestAborted);
                _db.Certificates.Add(new AidAmena.DAL.Entities.Certificate
                {
                    CertificateName = name,
                    FileUrl = storedName,
                    ArtisanId = artisan.Id
                });
            }
            await _db.SaveChangesAsync(HttpContext.RequestAborted);
        }

        private static int? ParseExperience(string? range)
        {
            if (string.IsNullOrWhiteSpace(range)) return null;
            var lastPart = range.Split(new[] { '–', '—', '-' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).LastOrDefault();
            if (lastPart is null) return null;
            lastPart = lastPart.TrimEnd('+');
            return int.TryParse(lastPart, out var years) ? years : null;
        }

        private static int ArtisanRegistrationStep(IEnumerable<string> invalidFields)
        {
            var fields = new HashSet<string>(invalidFields, StringComparer.OrdinalIgnoreCase);
            if (fields.Overlaps(new[] { "Name", "Phone", "Area", "VillageId", "Email", "Password", "ConfirmPassword" })) return 1;
            if (fields.Overlaps(new[] { "Profession", "ExperienceRange", "Bio" })) return 2;
            if (fields.Overlaps(new[] { "NationalId", "NationalIdExpiry", "NationalIdFront", "NationalIdBack", "CriminalRecord", "TradeLicense" })) return 3;
            return 4;
        }

        private string EmailSendFailureMessage(Exception exception) => _environment.IsDevelopment()
            ? $"EmailJS send failed: {exception.Message}"
            : "We could not send the email right now. Please try again later.";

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
                : user.Role.Equals("Artisan", StringComparison.OrdinalIgnoreCase)
                    ? RedirectToAction("Dashboard", "Artisan")
                    : RedirectToAction("Index", "Customer");
    }
}
