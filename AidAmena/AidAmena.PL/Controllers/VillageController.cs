using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.PL.Models.ViewModels;
using AidAmena.PL.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AidAmena.PL.Controllers
{
    [SessionRole("Admin")]
    public class VillageController : Controller
    {
        private readonly IVillageService _villageService;
        private readonly ICityService _cityService;

        public VillageController(
            IVillageService villageService,
            ICityService cityService)
        {
            _villageService = villageService;
            _cityService = cityService;
        }

        private List<SelectListItem> GetCities()
        {
            var (success, message, cities) = _cityService.GetAll();

            if (!success || cities == null)
            {
                ViewBag.Error = message;
                return new List<SelectListItem>();
            }

            return cities.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            }).ToList();
        }

        // GET: Village
        public IActionResult Index()
        {
            var (success, message, villages) = _villageService.GetAll();

            if (!success || villages == null)
            {
                ViewBag.Error = message;
                return View(new List<VillageViewModel>());
            }

            var viewModels = villages.Select(v => new VillageViewModel
            {
                Id = v.Id,
                Name = v.Name,
                CityId = v.CityId,
                CityName = v.CityName,
                GovernorateId = v.GovernorateId,
                GovernorateName = v.GovernorateName
            }).ToList();

            return View(viewModels);
        }

        // GET: Village/Create
        [HttpGet]
        public IActionResult Create()
        {
            var model = new VillageViewModel
            {
                Cities = GetCities()
            };

            return View(model);
        }

        // POST: Village/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(VillageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Cities = GetCities();
                return View(model);
            }

            var villageDto = new VillageDto
            {
                Name = model.Name,
                CityId = model.CityId
            };

            var (success, message) = _villageService.Create(villageDto);

            if (!success)
            {
                ModelState.AddModelError(
                    "",
                    message ?? "Unable to create Village");

                model.Cities = GetCities();
                return View(model);
            }

            TempData["Success"] = message;
            return RedirectToAction(nameof(Index));
        }

        // GET: Village/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var (success, message, village) =
                _villageService.GetById(id);

            if (!success || village == null)
            {
                TempData["Error"] = message;
                return RedirectToAction(nameof(Index));
            }

            var model = new VillageViewModel
            {
                Id = village.Id,
                Name = village.Name,
                CityId = village.CityId,
                CityName = village.CityName,
                GovernorateId = village.GovernorateId,
                GovernorateName = village.GovernorateName,
                Cities = GetCities()
            };

            return View(model);
        }

        // POST: Village/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(VillageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Cities = GetCities();
                return View(model);
            }

            var villageDto = new VillageDto
            {
                Id = model.Id,
                Name = model.Name,
                CityId = model.CityId
            };

            var (success, message) =
                _villageService.Update(villageDto);

            if (!success)
            {
                ModelState.AddModelError(
                    "",
                    message ?? "Unable to update Village");

                model.Cities = GetCities();
                return View(model);
            }

            TempData["Success"] = message;
            return RedirectToAction(nameof(Index));
        }

        // POST: Village/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var (success, message) = _villageService.Delete(id);

            if (success)
                TempData["Success"] = message;
            else
                TempData["Error"] = message;

            return RedirectToAction(nameof(Index));
        }
    }
}
