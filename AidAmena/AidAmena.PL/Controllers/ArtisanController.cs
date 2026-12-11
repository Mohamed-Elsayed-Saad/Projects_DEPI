using AidAmena.BLL.Interfaces;
using AidAmena.BLL.ViewModels.ArtisanViewmodel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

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



    }
}
