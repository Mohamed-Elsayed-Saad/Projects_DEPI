
using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.PL.Models.ViewModels;
using AidAmena.PL.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AidAmena.PL.Controllers
{
    [SessionRole("Admin")]
    public class CityController : Controller
    {
        private readonly ICityService _cityService;
        private readonly IGovernorateService _governorateService;

        public CityController(
            ICityService cityService,
            IGovernorateService governorateService)
        {
            _cityService = cityService;
            _governorateService = governorateService;
        }

        private List<SelectListItem> GetGovernorates()
        {
            var (success, message, governorates) =
                _governorateService.GetAll();

            if (!success || governorates == null)
            {
                ViewBag.Error = message;
                return new List<SelectListItem>();
            }

            return governorates.Select(g => new SelectListItem
            {
                Value = g.Id.ToString(),
                Text = g.Name
            }).ToList();
        }

        // GET: City
        public IActionResult Index()
        {
            var (success, message, cities) = _cityService.GetAll();

            if (!success || cities == null)
            {
                ViewBag.Error = message;
                return View(new List<CityViewModel>());
            }

            var viewModels = cities.Select(c => new CityViewModel
            {
                Id = c.Id,
                Name = c.Name,
                GovernorateId = c.GovernorateId,
                GovernorateName = c.GovernorateName
            }).ToList();

            return View(viewModels);
        }

        // GET: City/Create
        [HttpGet]
        public IActionResult Create()
        {
            var model = new CityViewModel
            {
                Governorates = GetGovernorates()
            };

            return View(model);
        }

        // POST: City/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CityViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Governorates = GetGovernorates();
                return View(model);
            }

            var cityDto = new CityDto
            {
                Name = model.Name,
                GovernorateId = model.GovernorateId
            };

            var (success, message) = _cityService.Create(cityDto);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Unable to create City");
                model.Governorates = GetGovernorates();
                return View(model);
            }

            TempData["Success"] = message;
            return RedirectToAction(nameof(Index));
        }

        // GET: City/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var (success, message, city) = _cityService.GetById(id);

            if (!success || city == null)
            {
                TempData["Error"] = message;
                return RedirectToAction(nameof(Index));
            }

            var model = new CityViewModel
            {
                Id = city.Id,
                Name = city.Name,
                GovernorateId = city.GovernorateId,
                GovernorateName = city.GovernorateName,
                Governorates = GetGovernorates()
            };

            return View(model);
        }

        // POST: City/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CityViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Governorates = GetGovernorates();
                return View(model);
            }

            var cityDto = new CityDto
            {
                Id = model.Id,
                Name = model.Name,
                GovernorateId = model.GovernorateId
            };

            var (success, message) = _cityService.Update(cityDto);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Unable to update City");
                model.Governorates = GetGovernorates();
                return View(model);
            }

            TempData["Success"] = message;
            return RedirectToAction(nameof(Index));
        }

        // POST: City/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var (success, message) = _cityService.Delete(id);

            if (success)
                TempData["Success"] = message;
            else
                TempData["Error"] = message;

            return RedirectToAction(nameof(Index));
        }
    }
}
