using AidAmena.BLL.Interfaces;
using AidAmena.BLL.ViewModels.ArtisanViewmodel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AidAmena.PL.Controllers
{
    [Authorize(Roles = "Artisan")]

    public class PortfolioController : Controller
    {

        private readonly IPortfolioItemService _portfolioService;

        public PortfolioController(IPortfolioItemService portfolioService)
        {
            _portfolioService = portfolioService;
        }

        private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

        // GET: /Portfolio
        public IActionResult Index()
        {
            var (success, message, list) = _portfolioService.GetMyPortfolio(CurrentUserId!);

            if (!success || list == null)
            {
                TempData["Error"] = message ?? "Could not load your portfolio.";
                return View(new List<PortfolioItemViewModel>());
            }

            return View(list);
        }

        // GET: /Portfolio/Add
        public IActionResult Add()
        {
            return View(new PortfolioItemViewModel());
        }

        // POST: /Portfolio/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(PortfolioItemViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var (success, message) = _portfolioService.Add(CurrentUserId!, vm);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, message ?? "Could not save the portfolio item.");
                return View(vm);
            }

            TempData["Success"] = "Portfolio item added successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Portfolio/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var (success, message) = _portfolioService.Delete(CurrentUserId!, id);

            if (success)
                TempData["Success"] = "Portfolio item deleted successfully.";
            else
                TempData["Error"] = message ?? "Could not delete the portfolio item.";

            return RedirectToAction(nameof(Index));
        }
    }
}
