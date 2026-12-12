
using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.PL.Models.ViewModels;
using AidAmena.PL.Filters;
using Microsoft.AspNetCore.Mvc;

namespace AidAmena.PL.Controllers
{
    [SessionRole("Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public IActionResult Index()
        {
            var (success, message, categories) =
                _categoryService.GetAll();

            if (!success || categories == null)
            {
                TempData["Error"] = message;
                return View(new List<CategoryViewModel>());
            }

            var viewModels = categories.Select(c => new CategoryViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Icon = c.Icon
            }).ToList();

            return View(viewModels);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CategoryViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            var categoryDto = new CategoryDto
            {
                Name = viewModel.Name,
                Icon = viewModel.Icon
            };

            var (success, message) =
                _categoryService.Create(categoryDto);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Could not create Category");
                return View(viewModel);
            }

            TempData["Success"] = message;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var (success, message, category) =
                _categoryService.GetById(id);

            if (!success || category == null)
            {
                TempData["Error"] = message;
                return RedirectToAction(nameof(Index));
            }

            var viewModel = new CategoryViewModel
            {
                Id = category.Id,
                Name = category.Name,
                Icon = category.Icon
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CategoryViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            var categoryDto = new CategoryDto
            {
                Id = viewModel.Id,
                Name = viewModel.Name,
                Icon = viewModel.Icon
            };

            var (success, message) =
                _categoryService.Update(categoryDto);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Could not update Category");
                return View(viewModel);
            }

            TempData["Success"] = message;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var (success, message) =
                _categoryService.Delete(id);

            if (success)
                TempData["Success"] = message;
            else
                TempData["Error"] = message;

            return RedirectToAction(nameof(Index));
        }
    }
}
