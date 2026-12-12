using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmenaPL.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AidAmenaPL.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        public IActionResult Index()
        {
            var (success, message, payments) = _paymentService.GetAll();

            if (!success || payments == null)
            {
                TempData["Error"] = message;
                return View(new List<PaymentViewModel>());
            }

            var list = new List<PaymentViewModel>();
            foreach (var p in payments)
            {
                var vm = new PaymentViewModel();
                vm.Id = p.Id;
                vm.Amount = p.Amount;
                vm.CommissionRate = p.CommissionRate;
                vm.PaymentMethod = p.PaymentMethod;
                vm.Status = p.Status;
                vm.ServiceRequestId = p.ServiceRequestId;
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
        public IActionResult Create(PaymentViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            var dto = new PaymentDto();
            dto.Amount = viewModel.Amount;
            dto.CommissionRate = viewModel.CommissionRate;
            dto.PaymentMethod = viewModel.PaymentMethod;
            dto.ServiceRequestId = viewModel.ServiceRequestId;

            var (success, message) = _paymentService.Create(dto);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Could not create Payment");
                return View(viewModel);
            }

            TempData["Success"] = message ?? "Payment created successfully";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var (success, message, payment) = _paymentService.GetById(id);

            if (!success || payment == null)
            {
                TempData["Error"] = message;
                return RedirectToAction(nameof(Index));
            }

            var viewModel = new PaymentViewModel();
            viewModel.Id = payment.Id;
            viewModel.Amount = payment.Amount;
            viewModel.CommissionRate = payment.CommissionRate;
            viewModel.PaymentMethod = payment.PaymentMethod;
            viewModel.Status = payment.Status;
            viewModel.ServiceRequestId = payment.ServiceRequestId;

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(PaymentViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            var dto = new PaymentDto();
            dto.Amount = viewModel.Amount;
            dto.CommissionRate = viewModel.CommissionRate;
            dto.PaymentMethod = viewModel.PaymentMethod;
            dto.Status = viewModel.Status;

            var (success, message) = _paymentService.Edit(dto, viewModel.Id);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Could not update Payment");
                return View(viewModel);
            }

            TempData["Success"] = message ?? "Payment updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var (success, message) = _paymentService.Delete(id);

            if (success)
                TempData["Success"] = message ?? "Payment deleted successfully";
            else
                TempData["Error"] = message;

            return RedirectToAction(nameof(Index));
        }
    }
}
