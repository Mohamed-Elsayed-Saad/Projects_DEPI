using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmenaPL.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AidAmenaPL.Controllers
{
    public class UsedMaterialsController : Controller
    {
        private readonly IUsedMaterialService _usedMaterialService;

        public UsedMaterialsController(IUsedMaterialService usedMaterialService)
        {
            _usedMaterialService = usedMaterialService;
        }

        public IActionResult Index()
        {
            var (success, message, materials) = _usedMaterialService.GetAll();

            if (!success || materials == null)
            {
                TempData["Error"] = message;
                return View(new List<UsedMaterialViewModel>());
            }

            var list = new List<UsedMaterialViewModel>();
            foreach (var m in materials)
            {
                var vm = new UsedMaterialViewModel();
                vm.ServiceRequestId = m.ServiceRequestId;
                vm.MaterialNo = m.MaterialNo;
                vm.Name = m.Name;
                vm.Cost = m.Cost;
                vm.Quantity = m.Quantity;
                list.Add(vm);
            }

            return View(list);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(UsedMaterialViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            var dto = new UsedMaterialDto();
            dto.ServiceRequestId = viewModel.ServiceRequestId;
            dto.Name = viewModel.Name;
            dto.Cost = viewModel.Cost;
            dto.Quantity = viewModel.Quantity;
            // MaterialNo stays 0, the repo gives it the next number

            var (success, message) = _usedMaterialService.Create(dto);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Could not create UsedMaterial");
                return View(viewModel);
            }

            TempData["Success"] = message ?? "UsedMaterial created successfully";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int serviceRequestId, int materialNo)
        {
            var (success, message, material) = _usedMaterialService.GetById(serviceRequestId, materialNo);

            if (!success || material == null)
            {
                TempData["Error"] = message;
                return RedirectToAction(nameof(Index));
            }

            var viewModel = new UsedMaterialViewModel();
            viewModel.ServiceRequestId = material.ServiceRequestId;
            viewModel.MaterialNo = material.MaterialNo;
            viewModel.Name = material.Name;
            viewModel.Cost = material.Cost;
            viewModel.Quantity = material.Quantity;

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(UsedMaterialViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            var dto = new UsedMaterialDto();
            dto.Name = viewModel.Name;
            dto.Cost = viewModel.Cost;
            dto.Quantity = viewModel.Quantity;

            var (success, message) = _usedMaterialService.Edit(dto, viewModel.ServiceRequestId, viewModel.MaterialNo);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Could not update UsedMaterial");
                return View(viewModel);
            }

            TempData["Success"] = message ?? "UsedMaterial updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int serviceRequestId, int materialNo)
        {
            var (success, message) = _usedMaterialService.Delete(serviceRequestId, materialNo);

            if (success)
                TempData["Success"] = message ?? "UsedMaterial deleted successfully";
            else
                TempData["Error"] = message;

            return RedirectToAction(nameof(Index));
        }
    }
}
