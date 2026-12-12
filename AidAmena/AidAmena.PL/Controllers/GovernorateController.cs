
using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.PL.Models.ViewModels;
using AidAmena.PL.Filters;
using Microsoft.AspNetCore.Mvc;

namespace AidAmena.PL.Controllers
{
    [SessionRole("Admin")]
    public class GovernorateController : Controller
    {
        private readonly IGovernorateService _governorateService;

        public GovernorateController(IGovernorateService governorateService)
        {
            _governorateService = governorateService;
        }

        // GET: Governorate
        public IActionResult Index()
        {
            var (success, message, governorates) =
                _governorateService.GetAll();

            if (!success || governorates == null)
            {
                ViewBag.Error = message;
                return View(new List<GovernorateViewModel>());
            }

            var viewModels = governorates.Select(g => new GovernorateViewModel
            {
                Id = g.Id,
                Name = g.Name
            }).ToList();

            return View(viewModels);
        }

        // GET: Governorate/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Governorate/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(GovernorateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var governorateDto = new GovernorateDto
            {
                Name = model.Name
            };

            var (success, message) = _governorateService.Create(governorateDto);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Unable to create Governorate");
                return View(model);
            }

            TempData["Success"] = message;
            return RedirectToAction(nameof(Index));
        }

        // GET: Governorate/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var (success, message, governorate) =
                _governorateService.GetById(id);

            if (!success || governorate == null)
            {
                TempData["Error"] = message;
                return RedirectToAction(nameof(Index));
            }

            var model = new GovernorateViewModel
            {
                Id = governorate.Id,
                Name = governorate.Name
            };

            return View(model);
        }

        // POST: Governorate/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(GovernorateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var governorateDto = new GovernorateDto
            {
                Id = model.Id,
                Name = model.Name
            };

            var (success, message) = _governorateService.Update(governorateDto);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Unable to update Governorate");
                return View(model);
            }

            TempData["Success"] = message;
            return RedirectToAction(nameof(Index));
        }

        // POST: Governorate/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var (success, message) = _governorateService.Delete(id);

            if (success)
                TempData["Success"] = message;
            else
                TempData["Error"] = message;

            return RedirectToAction(nameof(Index));
        }
    }
}
