using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.PL.Models.ViewModels;
using AidAmena.PL.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AidAmena.PL.Controllers
{
    [SessionRole("Admin")]
    public class SubCategoryController : Controller
    {
        private readonly ISubCategoryService _subCategoryService;
        private readonly ICategoryService _categoryService;

        public SubCategoryController(
            ISubCategoryService subCategoryService,
            ICategoryService categoryService)
        {
            _subCategoryService = subCategoryService;
            _categoryService = categoryService;
        }

       private bool LoadCategories()
{
    var (success, message, categories) =
        _categoryService.GetAll();

    if (!success || categories == null)
    {
        ViewBag.CategoryError =
            message ?? "Could not load Categories";

        ViewBag.Categories = new List<SelectListItem>();

        return false;
    }

    ViewBag.Categories = categories.Select(c =>
        new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name
        }).ToList();

    return true;
}

        public IActionResult Index()
{
    var (success, message, subCategories) =
        _subCategoryService.GetAll();

    if (!success || subCategories == null)
    {
        TempData["Error"] = message;
        return View(new List<SubCategoryViewModel>());
    }

    var viewModels = subCategories.Select(s =>
        new SubCategoryViewModel
        {
            Id = s.Id,
            Name = s.Name,
            CategoryId = s.CategoryId,
            CategoryName = s.CategoryName
        }).ToList();

    return View(viewModels);
}

        [HttpGet]
        public IActionResult Create()
        {
            LoadCategories();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SubCategoryViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(viewModel);
            }

            var subCategoryDto = new SubCategoryDto
            {
                Name = viewModel.Name,
                CategoryId = viewModel.CategoryId
            };

            var (success, message) =
                _subCategoryService.Create(subCategoryDto);

            if (!success)
            {
                ModelState.AddModelError(
                    "",
                    message ?? "Could not create SubCategory");

                LoadCategories();
                return View(viewModel);
            }

            TempData["Success"] = message;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var (success, message, subCategory) =
                _subCategoryService.GetById(id);

            if (!success || subCategory == null)
            {
                TempData["Error"] = message;
                return RedirectToAction(nameof(Index));
            }

            var viewModel = new SubCategoryViewModel
            {
                Id = subCategory.Id,
                Name = subCategory.Name,
                CategoryId = subCategory.CategoryId
            };

            LoadCategories();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(SubCategoryViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(viewModel);
            }

            var subCategoryDto = new SubCategoryDto
            {
                Id = viewModel.Id,
                Name = viewModel.Name,
                CategoryId = viewModel.CategoryId
            };

            var (success, message) =
                _subCategoryService.Update(subCategoryDto);

            if (!success)
            {
                ModelState.AddModelError(
                    "",
                    message ?? "Could not update SubCategory");

                LoadCategories();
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
                _subCategoryService.Delete(id);

            if (success)
                TempData["Success"] = message;
            else
                TempData["Error"] = message;

            return RedirectToAction(nameof(Index));
        }
    }
}
