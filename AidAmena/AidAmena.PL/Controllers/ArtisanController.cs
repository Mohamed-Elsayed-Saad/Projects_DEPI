//<<<<<<< HEAD
﻿using AidAmena.BLL.Interfaces;
using AidAmena.BLL.ViewModels.ArtisanViewmodel;
using Microsoft.AspNetCore.Mvc;
using AidAmena.PL.Filters;
using System.Text.Encodings.Web;
using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;

namespace AidAmena.PL.Controllers
{
    public class ArtisanController : Controller
    {
        private readonly IArtisanService _artisanService;

        public ArtisanController(IArtisanService artisanService)
        {
            _artisanService = artisanService;
        }

        // GET: /Artisan
        public IActionResult Index(ArtisanFilterVM filter)
        {
            var (success, message, result) = _artisanService.GetList(filter);

            if (!success || result == null)
            {
                TempData["Error"] = message ?? "Could not load artisans.";
                return View(new PagedResult<ArtisanListItemVM>());
            }

            ViewBag.Filter = filter;
            return View(result);
        }

        // GET: /Artisan/Details/{id}
        public IActionResult Details(string id)
        {
            var (success, message, artisan) = _artisanService.GetDetails(id);

            if (!success || artisan == null)
                return NotFound();

            return View(artisan);
        }

        // The logged-in user's id (comes from the login cookie, M1 sets it)
        private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

        // GET: /Artisan/MyProfile
        [Authorize(Roles = "Artisan")]
        public IActionResult MyProfile()
        {
            var (success, message, profile) = _artisanService.GetMyProfile(CurrentUserId!);

            if (!success || profile == null)
                return NotFound();

            return View(profile);
        }

        // GET: /Artisan/Edit
        [Authorize(Roles = "Artisan")]
        public IActionResult Edit()
        {
            var (success, message, vm) = _artisanService.GetForEdit(CurrentUserId!);

            if (!success || vm == null)
                return NotFound();

            return View(vm);
        }

        // POST: /Artisan/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Artisan")]
        public IActionResult Edit(ArtisanEditVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var (success, message) = _artisanService.Edit(CurrentUserId!, vm);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, message ?? "Could not update the profile.");
                return View(vm);
            }

            TempData["Success"] = "Profile updated successfully.";
            return RedirectToAction(nameof(MyProfile));
        }
        // GET: /Artisan/ManageSpecializations
        [Authorize(Roles = "Artisan")]
        public IActionResult ManageSpecializations()
        {
            var (success, message, vm) = _artisanService.GetManageSpecializations(CurrentUserId!);

            if (!success || vm == null)
                return NotFound();

            return View(vm);
        }

        // POST: /Artisan/ManageSpecializations
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Artisan")]
        public IActionResult ManageSpecializations(ManageSpecializationsVM vm)
        {
            var (success, message) = _artisanService.SaveSpecializations(
                CurrentUserId!, vm.SelectedSubCategoryIds);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, message ?? "Could not save specializations.");

                // Reload the dropdown options and keep what the user selected
                var (ok, _, fresh) = _artisanService.GetManageSpecializations(CurrentUserId!);
                if (ok && fresh != null)
                {
                    fresh.SelectedSubCategoryIds = vm.SelectedSubCategoryIds;
                    return View(fresh);
                }

                return View(vm);
            }

            TempData["Success"] = "Specializations updated successfully.";
            return RedirectToAction(nameof(MyProfile));
        }

        // GET: /Artisan/ManageServiceAreas
        [Authorize(Roles = "Artisan")]
        public IActionResult ManageServiceAreas()
        {
            var (success, message, vm) = _artisanService.GetManageServiceAreas(CurrentUserId!);

            if (!success || vm == null)
                return NotFound();

            return View(vm);
        }

        // POST: /Artisan/ManageServiceAreas
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Artisan")]
        public IActionResult ManageServiceAreas(ManageServiceAreasVM vm)
        {
            var (success, message) = _artisanService.SaveServiceAreas(
                CurrentUserId!, vm.SelectedCityIds);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, message ?? "Could not save service areas.");

[SessionRole("Artisan")]
public sealed class ArtisanController : Controller
{
    private static readonly IReadOnlyDictionary<string, string> Pages = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["Index"] = "dashboard.html",
        ["Dashboard"] = "dashboard.html",
        ["Available"] = "available.html",
        ["Earnings"] = "earnings.html",
        ["Job"] = "job.html",
        ["Jobs"] = "jobs.html",
        ["Notifications"] = "notifications.html",
        ["Profile"] = "profile.html",
        ["Schedule"] = "schedule.html"
    };

    private readonly IWebHostEnvironment _environment;
    private readonly IAntiforgery _antiforgery;
    private readonly IMarketplaceService _marketplace;

    public ArtisanController(IWebHostEnvironment environment, IAntiforgery antiforgery, IMarketplaceService marketplace)
    {
        _environment = environment;
        _antiforgery = antiforgery;
        _marketplace = marketplace;
    }

        public IActionResult Index() => Show(nameof(Index));
        public IActionResult Dashboard() => Show(nameof(Dashboard));
        public IActionResult Available() => Show(nameof(Available));
        public IActionResult Earnings() => Show(nameof(Earnings));
        public IActionResult Job() => Show(nameof(Job));
        public IActionResult Jobs() => Show(nameof(Jobs));
        public IActionResult Notifications() => Show(nameof(Notifications));
        public IActionResult Profile() => Show(nameof(Profile));
        public IActionResult Schedule() => Show(nameof(Schedule));

    [HttpGet("/Artisan/Data/requests")]
    public async Task<IActionResult> AvailableRequests()
    {
        var result = await _marketplace.GetAvailableRequestsAsync(CurrentUserId);
        return Json(new { success = result.Success, message = result.Message, data = result.Data });
    }

    [HttpGet("/Artisan/Data/jobs")]
    public async Task<IActionResult> JobsData()
    {
        var result = await _marketplace.GetArtisanJobsAsync(CurrentUserId);
        return Json(new { success = result.Success, message = result.Message, data = result.Data });
    }

    [HttpPost("/Artisan/Data/offers"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOffer([FromBody] CreateOfferDto model)
    {
        var result = await _marketplace.CreateOfferAsync(CurrentUserId, model);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpPost("/Artisan/Data/jobs/{id:int}/status"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateJobStatus(int id, [FromBody] JobStatusDto model)
    {
        var result = await _marketplace.UpdateJobStatusAsync(CurrentUserId, id, model.Status);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpPost("/Artisan/Data/availability"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SetAvailability([FromBody] AvailabilityDto model)
    {
        var result = await _marketplace.SetAvailabilityAsync(CurrentUserId, model.IsAvailable);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpPost("/Artisan/Data/profile"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto model)
    {
        var result = await _marketplace.UpdateProfileAsync(CurrentUserId, model);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpGet("/Artisan/Data/notifications")]
    public async Task<IActionResult> NotificationData()
    {
        var result = await _marketplace.GetNotificationsAsync(CurrentUserId);
        return Json(new { success = result.Success, data = result.Data });
    }

    [HttpPost("/Artisan/Data/notifications/{id}/read"), ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkNotificationRead(string id)
    {
        var result = await _marketplace.MarkNotificationReadAsync(CurrentUserId, id);
        return result.Success ? Ok(new { success = true }) : NotFound(new { success = false, message = result.Message });
    }

    private string CurrentUserId => HttpContext.Session.GetString("Auth.UserId") ?? string.Empty;

    private IActionResult Show(string page)
    {
        if (!string.Equals(HttpContext.Session.GetString("Auth.Role"), "Artisan", StringComparison.OrdinalIgnoreCase))
            return RedirectToAction("ArtisanLogin", "Auth");

        var path = Path.Combine(_environment.ContentRootPath, "ProtectedPages", "account-pages", "artisan", Pages[page]);
        if (!System.IO.File.Exists(path)) return NotFound();

        var html = System.IO.File.ReadAllText(path);
        var name = HtmlEncoder.Default.Encode(HttpContext.Session.GetString("Auth.UserName") ?? "Artisan");
        var email = HtmlEncoder.Default.Encode(HttpContext.Session.GetString("Auth.Email") ?? string.Empty);
        var phone = HtmlEncoder.Default.Encode(HttpContext.Session.GetString("Auth.Phone") ?? string.Empty);
        html = html.Replace("Mahmoud El-Sayed", name, StringComparison.Ordinal)
                   .Replace("Mahmoud", name, StringComparison.Ordinal)
                   .Replace("محمود", name, StringComparison.Ordinal);

        var token = HtmlEncoder.Default.Encode(_antiforgery.GetAndStoreTokens(HttpContext).RequestToken ?? string.Empty);
        html = html.Replace("</head>", $"<meta name=\"csrf-token\" content=\"{token}\"><meta name=\"account-name\" content=\"{name}\"><meta name=\"account-email\" content=\"{email}\"><meta name=\"account-phone\" content=\"{phone}\"></head>", StringComparison.OrdinalIgnoreCase)
                   .Replace("</body>", "<script src=\"/account-assets/js/marketplace.js\"></script></body>", StringComparison.OrdinalIgnoreCase);
        return Content(AddLogoutForm(html), "text/html; charset=utf-8");
    }

        private string AddLogoutForm(string html)
        {
            if (!html.Contains("data-action=\"logout\"", StringComparison.Ordinal)) return html;

            var tokens = _antiforgery.GetAndStoreTokens(HttpContext);
            var requestToken = HtmlEncoder.Default.Encode(tokens.RequestToken ?? string.Empty);
            const string script = "<script>document.addEventListener('click',function(e){const b=e.target.closest('[data-action=\"logout\"]');if(!b)return;e.preventDefault();e.stopImmediatePropagation();document.getElementById('aidamena-logout-form').submit();},true);</script>";
            var logoutForm = $"<form id=\"aidamena-logout-form\" method=\"post\" action=\"/Auth/Logout\" hidden><input type=\"hidden\" name=\"__RequestVerificationToken\" value=\"{requestToken}\"></form>{script}";
            return html.Replace("</body>", logoutForm + "</body>", StringComparison.OrdinalIgnoreCase);
            //>>>>>>> origin/main
        }
    }

    }

