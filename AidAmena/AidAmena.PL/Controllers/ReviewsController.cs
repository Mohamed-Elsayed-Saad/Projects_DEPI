using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.PL.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AidAmena.PL.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public IActionResult Index()
        {
            var (success, message, reviews) =
                _reviewService.GetAll();

            if (!success || reviews == null)
            {
                TempData["Error"] = message;
                return View(new List<ReviewViewModel>());
            }

            var viewModels = reviews.Select(r => new ReviewViewModel
            {
                Id = r.Id,
                Rating = r.Rating,
                Comment = r.Comment,
                CustomerId = r.CustomerId,
                ArtisanId = r.ArtisanId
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
        public IActionResult Create(ReviewViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            var dto = new ReviewDto
            {
                Rating = viewModel.Rating,
                Comment = viewModel.Comment,
                Quality = viewModel.Quality,
                Price = viewModel.Price,
                Punctuality = viewModel.Punctuality,
                Communication = viewModel.Communication,
                ServiceRequestId = viewModel.ServiceRequestId,
                CustomerId = viewModel.CustomerId,
                ArtisanId = viewModel.ArtisanId
            };

            var (success, message) =
                _reviewService.Create(dto);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Could not create Review");
                return View(viewModel);
            }

            TempData["Success"] = message ?? "Review created successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var (success, message, review) =
                _reviewService.GetById(id);

            if (!success || review == null)
            {
                TempData["Error"] = message;
                return RedirectToAction(nameof(Index));
            }

            var viewModel = new ReviewViewModel
            {
                Id = review.Id,
                Rating = review.Rating,
                Comment = review.Comment,
                Quality = review.Quality,
                Price = review.Price,
                Punctuality = review.Punctuality,
                Communication = review.Communication
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ReviewViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            var dto = new ReviewDto
            {
                Rating = viewModel.Rating,
                Comment = viewModel.Comment,
                Quality = viewModel.Quality,
                Price = viewModel.Price,
                Punctuality = viewModel.Punctuality,
                Communication = viewModel.Communication
            };

            var (success, message) =
                _reviewService.Edit(dto, viewModel.Id);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Could not update Review");
                return View(viewModel);
            }

            TempData["Success"] = message ?? "Review updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var (success, message) =
                _reviewService.Delete(id);

            if (success)
                TempData["Success"] = message ?? "Review deleted successfully";
            else
                TempData["Error"] = message;

            return RedirectToAction(nameof(Index));
        }
    }
}
