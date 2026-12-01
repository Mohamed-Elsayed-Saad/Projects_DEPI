using System.Security.Claims;
using AidAmena.PL.Models;
using AidAmena.PL.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AidAmena.PL.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminDashboardService _adminService;

        public AdminController(IAdminDashboardService adminService)
        {
            _adminService = adminService;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Admin"))
                return RedirectToAction(nameof(Index));

            return View(new AdminLoginViewModel { ReturnUrl = returnUrl });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(AdminLoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (!_adminService.ValidateAdminCredentials(model.Email, model.Password, out var adminName))
            {
                ModelState.AddModelError(string.Empty, "Invalid admin email or password.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, adminName),
                new(ClaimTypes.Email, model.Email),
                new(ClaimTypes.Role, "Admin")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties { IsPersistent = model.RememberMe });

            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult Index() => View(_adminService.GetOverview());

        [HttpGet]
        public IActionResult Users() => View(_adminService.GetUsers());

        [HttpGet]
        public IActionResult Artisans() => View(_adminService.GetArtisans());

        [HttpGet]
        public IActionResult Services() => View(_adminService.GetServices());

        [HttpGet]
        public IActionResult Orders() => View(_adminService.GetOrders());

        [HttpGet]
        public IActionResult Payments() => View(_adminService.GetPayments());

        [HttpGet]
        public IActionResult Reviews() => View(_adminService.GetReviews());

        [HttpGet]
        public IActionResult Complaints() => View(_adminService.GetComplaints());

        [HttpGet]
        public IActionResult Settings() => View(_adminService.GetSettings());

        // ---------------- Actions ----------------

        [HttpPost]
        public IActionResult AddUser([FromBody] AddUserInput input)
        {
            if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Phone))
                return BadRequest(new { ok = false, message = "Name and phone are required." });

            var created = _adminService.AddUser(input);
            return Json(new { ok = true, user = created });
        }

        [HttpGet]
        public IActionResult UserDetails(string id)
        {
            var user = _adminService.GetUserById(id);
            if (user == null) return NotFound(new { ok = false });
            return Json(new { ok = true, user });
        }

        [HttpPost]
        public IActionResult SuspendUser(string id)
        {
            if (!_adminService.SetUserStatus(id, "Suspended"))
                return NotFound(new { ok = false });
            return Json(new { ok = true, status = "Suspended" });
        }

        [HttpPost]
        public IActionResult ReactivateUser(string id)
        {
            if (!_adminService.SetUserStatus(id, "Active"))
                return NotFound(new { ok = false });
            return Json(new { ok = true, status = "Active" });
        }

        [HttpPost]
        public IActionResult ApproveArtisan(string id)
        {
            if (!_adminService.UpdateArtisanStatus(id, "approved"))
                return NotFound(new { ok = false });
            return Json(new { ok = true, status = "approved" });
        }

        [HttpPost]
        public IActionResult RejectArtisan(string id, string? reason = null)
        {
            if (!_adminService.UpdateArtisanStatus(id, "rejected", reason))
                return NotFound(new { ok = false });
            return Json(new { ok = true, status = "rejected" });
        }

        [HttpPost]
        public IActionResult SaveService([FromBody] SaveServiceInput input)
        {
            if (string.IsNullOrWhiteSpace(input.Name))
                return BadRequest(new { ok = false, message = "Service name is required." });

            var svc = _adminService.SaveService(input);
            return Json(new { ok = true, service = svc });
        }

        [HttpPost]
        public IActionResult ToggleService(string id)
        {
            if (!_adminService.ToggleService(id, out var isActive))
                return NotFound(new { ok = false });
            return Json(new { ok = true, isActive });
        }

        [HttpPost]
        public IActionResult DispatchOrder(string id)
        {
            if (!_adminService.DispatchOrder(id))
                return NotFound(new { ok = false });
            return Json(new { ok = true, status = "In Progress" });
        }

        [HttpPost]
        public IActionResult ReleasePayment(string id)
        {
            if (!_adminService.ReleasePayment(id))
                return NotFound(new { ok = false });
            return Json(new { ok = true, status = "settled" });
        }

        [HttpPost]
        public IActionResult ToggleReview(string id)
        {
            if (!_adminService.ToggleReviewVisibility(id, out var isHidden))
                return NotFound(new { ok = false });
            return Json(new { ok = true, isHidden });
        }

        [HttpPost]
        public IActionResult ResolveComplaint([FromBody] ResolveComplaintInput input)
        {
            if (string.IsNullOrWhiteSpace(input.Id) || string.IsNullOrWhiteSpace(input.Note))
                return BadRequest(new { ok = false });

            if (!_adminService.ResolveComplaint(input.Id, input.Outcome ?? "Resolved", input.Note))
                return NotFound(new { ok = false });

            return Json(new { ok = true, status = "resolved" });
        }

        [HttpPost]
        public IActionResult ArchiveComplaint(string id)
        {
            if (!_adminService.ArchiveComplaint(id))
                return NotFound(new { ok = false });
            return Json(new { ok = true, status = "archived" });
        }

        [HttpPost]
        public IActionResult SaveSettings([FromBody] AdminSettingsViewModel model)
        {
            var adminName = User.Identity?.Name ?? "Admin";
            var saved = _adminService.SaveSettings(model, adminName);
            return Json(new { ok = true, settings = saved });
        }
    }

    public class ResolveComplaintInput
    {
        public string Id { get; set; } = string.Empty;
        public string? Outcome { get; set; }
        public string Note { get; set; } = string.Empty;
    }
}
