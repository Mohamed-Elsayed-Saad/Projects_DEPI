using AidAmena.BLL.Interfaces;
using AidAmena.BLL.ViewModels.ArtisanViewmodel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AidAmena.PL.Controllers
{
    [Authorize(Roles = "Artisan")]

    public class CertificateController : Controller
    {
        private readonly ICertificateService _certificateService;

        public CertificateController(ICertificateService certificateService)
        {
            _certificateService = certificateService;
        }

        private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

        // GET: /Certificate
        public IActionResult Index()
        {
            var (success, message, list) = _certificateService.GetMyCertificates(CurrentUserId!);

            if (!success || list == null)
            {
                TempData["Error"] = message ?? "Could not load certificates.";
                return View(new List<CertificateViewModel>());
            }

            return View(list);
        }

        // GET: /Certificate/Create
        public IActionResult Create()
        {
            return View(new CertificateViewModel());
        }

        // POST: /Certificate/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CertificateViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var (success, message) = _certificateService.Create(CurrentUserId!, vm);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, message ?? "Could not save the certificate.");
                return View(vm);
            }

            TempData["Success"] = "Certificate added successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Certificate/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var (success, message) = _certificateService.Delete(CurrentUserId!, id);

            if (success)
                TempData["Success"] = "Certificate deleted successfully.";
            else
                TempData["Error"] = message ?? "Could not delete the certificate.";

            return RedirectToAction(nameof(Index));
        }
    }
}
