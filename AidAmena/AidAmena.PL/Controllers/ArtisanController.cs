//<<<<<<< HEAD
﻿using AidAmena.BLL.Interfaces;
using AidAmena.BLL.ViewModels.ArtisanViewmodel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using System.Text.Encodings.Web;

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

                var (ok, _, fresh) = _artisanService.GetManageServiceAreas(CurrentUserId!);
                if (ok && fresh != null)
                {
                    fresh.SelectedCityIds = vm.SelectedCityIds;
                    return View(fresh);
                }

                return View(vm);
            }

            TempData["Success"] = "Service areas updated successfully.";
            return RedirectToAction(nameof(MyProfile));
        }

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

        public ArtisanController(IWebHostEnvironment environment, IAntiforgery antiforgery)
        {
            _environment = environment;
            _antiforgery = antiforgery;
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

        private IActionResult Show(string page)
        {
            if (!string.Equals(HttpContext.Session.GetString("Auth.Role"), "Artisan", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("ArtisanLogin", "Auth");

            var path = Path.Combine(_environment.WebRootPath, "account-pages", "artisan", Pages[page]);
            if (!System.IO.File.Exists(path)) return NotFound();

            var html = System.IO.File.ReadAllText(path);
            var name = HtmlEncoder.Default.Encode(HttpContext.Session.GetString("Auth.UserName") ?? "Artisan");
            html = html.Replace("Mahmoud El-Sayed", name, StringComparison.Ordinal)
                       .Replace("Mahmoud", name, StringComparison.Ordinal)
                       .Replace("محمود", name, StringComparison.Ordinal);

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



////=======
//using Microsoft.AspNetCore.Antiforgery;
//using Microsoft.AspNetCore.Mvc;
//using System.Text.Encodings.Web;

//namespace AidAmena.PL.Controllers;

//public sealed class ArtisanController : Controller
//{
//   
//}
