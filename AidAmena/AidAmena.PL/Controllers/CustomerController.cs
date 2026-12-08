
using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.PL.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AidAmena.PL.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public IActionResult Index()
        {
            var (success, message, customers) =
                _customerService.GetAll();

            if (!success || customers == null)
            {
                TempData["Error"] = message;
                return View(new List<CustomerViewModel>());
            }

            var viewModels = customers.Select(c => new CustomerViewModel
            {
                Id = c.Id,
                UserId = c.UserId,
                Name = c.Name,
                Phone = c.Phone,
                Email = c.Email,
                ServiceRequestsCount = c.ServiceRequestsCount
            }).ToList();

            return View(viewModels);
        }

        [HttpGet]
        public IActionResult Details(string id)
        {
            var (success, message, customer) =
                _customerService.GetById(id);

            if (!success || customer == null)
            {
                TempData["Error"] = message;
                return RedirectToAction(nameof(Index));
            }

            var viewModel = new CustomerViewModel
            {
                Id = customer.Id,
                UserId = customer.UserId,
                Name = customer.Name,
                Phone = customer.Phone,
                Email = customer.Email,
                ServiceRequestsCount = customer.ServiceRequestsCount
            };

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CustomerViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            var customerDto = new CustomerDto
            {
                UserId = viewModel.UserId,
                Name = viewModel.Name,
                Phone = viewModel.Phone,
                Email = viewModel.Email
            };

            var (success, message) =
                _customerService.Create(customerDto);

            if (!success)
            {
                ModelState.AddModelError(
                    "",
                    message ?? "Could not create Customer");

                return View(viewModel);
            }

            TempData["Success"] = message;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(string id)
        {
            var (success, message, customer) =
                _customerService.GetById(id);

            if (!success || customer == null)
            {
                TempData["Error"] = message;
                return RedirectToAction(nameof(Index));
            }

            var viewModel = new CustomerViewModel
            {
                Id = customer.Id,
                UserId = customer.UserId,
                Name = customer.Name,
                Phone = customer.Phone,
                Email = customer.Email,
                ServiceRequestsCount = customer.ServiceRequestsCount
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CustomerViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            var customerDto = new CustomerDto
            {
                Id = viewModel.Id,
                UserId = viewModel.UserId,
                Name = viewModel.Name,
                Phone = viewModel.Phone,
                Email = viewModel.Email
            };

            var (success, message) =
                _customerService.Edit(customerDto, viewModel.Id);

            if (!success)
            {
                ModelState.AddModelError(
                    "",
                    message ?? "Could not update Customer");

                return View(viewModel);
            }

            TempData["Success"] = message;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(string id)
        {
            var (success, message) =
                _customerService.Delete(id);

            if (success)
                TempData["Success"] = message;
            else
                TempData["Error"] = message;

            return RedirectToAction(nameof(Index));
        }
    }
}
