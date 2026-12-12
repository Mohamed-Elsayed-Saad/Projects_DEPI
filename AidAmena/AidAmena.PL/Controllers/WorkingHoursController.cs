using AidAmena.BLL.Interfaces;
using AidAmena.BLL.ViewModels.ArtisanViewmodel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AidAmena.PL.Controllers
{
    [Authorize(Roles = "Artisan")]

    public class WorkingHoursController : Controller
    {
        private readonly IWorkingHourService _workingHourService;

        public WorkingHoursController(IWorkingHourService workingHourService)
        {
            _workingHourService = workingHourService;
        }

        private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

        // GET: /WorkingHours
        public IActionResult Index()
        {
            var (success, message, list) = _workingHourService.GetMyWorkingHours(CurrentUserId!);

            if (!success || list == null)
            {
                TempData["Error"] = message ?? "Could not load working hours.";
                return View(new List<ArtisanWorkingHourViewModel>());
            }

            return View(list);
        }

        // GET: /WorkingHours/Add
        public IActionResult Add()
        {
            return View(new ArtisanWorkingHourViewModel());
        }

        // POST: /WorkingHours/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(ArtisanWorkingHourViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var (success, message) = _workingHourService.Add(CurrentUserId!, vm);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, message ?? "Could not save the working hour.");
                return View(vm);
            }

            TempData["Success"] = "Working hour added successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /WorkingHours/Edit/{id}
        public IActionResult Edit(int id)
        {
            var (success, message, vm) = _workingHourService.GetById(id, CurrentUserId!);

            if (!success || vm == null)
                return NotFound();

            return View(vm);
        }

        // POST: /WorkingHours/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ArtisanWorkingHourViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var (success, message) = _workingHourService.Edit(CurrentUserId!, vm);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, message ?? "Could not update the working hour.");
                return View(vm);
            }

            TempData["Success"] = "Working hour updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /WorkingHours/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var (success, message) = _workingHourService.Delete(CurrentUserId!, id);

            if (success)
                TempData["Success"] = "Working hour deleted successfully.";
            else
                TempData["Error"] = message ?? "Could not delete the working hour.";

            return RedirectToAction(nameof(Index));
        }
    }
}
