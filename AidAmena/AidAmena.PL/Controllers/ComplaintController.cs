using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.PL.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AidAmena.PL.Controllers
{
    public class ComplaintsController : Controller
    {
        private readonly IComplaintService _complaintService;

        public ComplaintsController(IComplaintService complaintService)
        {
            _complaintService = complaintService;
        }

        public IActionResult Index()
        {
            var (success, message, complaints) =
                _complaintService.GetAll();

            if (!success || complaints == null)
            {
                TempData["Error"] = message;
                return View(new List<ComplaintViewModel>());
            }

            var viewModels = complaints.Select(c => new ComplaintViewModel
            {
                Id = c.Id,
                Description = c.Description,
                IssueType = c.IssueType,
                Status = c.Status,
                CreatedAt = c.CreatedAt,
                ServiceRequestId = c.ServiceRequestId,
                CustomerId = c.CustomerId,
                CustomerName = c.CustomerName,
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
        public IActionResult Create(ComplaintViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            var dto = new ComplaintDto
            {
                Description = viewModel.Description,
                IssueType = viewModel.IssueType,
                ServiceRequestId = viewModel.ServiceRequestId,
                CustomerId = viewModel.CustomerId,
                Attachments = string.IsNullOrWhiteSpace(viewModel.AttachmentsText)
                    ? null
                    : viewModel.AttachmentsText
                        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .ToList()
            };

            var (success, message) =
                _complaintService.Create(dto);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Could not create Complaint");
                return View(viewModel);
            }

            TempData["Success"] = message ?? "Complaint created successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var (success, message, complaint) =
                _complaintService.GetById(id);

            if (!success || complaint == null)
            {
                TempData["Error"] = message;
                return RedirectToAction(nameof(Index));
            }

            var viewModel = new ComplaintViewModel
            {
                Id = complaint.Id,
                Description = complaint.Description,
                IssueType = complaint.IssueType,
                Status = complaint.Status,
                AttachmentsText = complaint.Attachments != null
                    ? string.Join(", ", complaint.Attachments)
                    : null,
                Resolution = complaint.Resolution,
                AdminNote = complaint.AdminNote,
                ResolvedAt = complaint.ResolvedAt,
                ServiceRequestId = complaint.ServiceRequestId,
                CustomerId = complaint.CustomerId,
                AdminId = complaint.AdminId
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ComplaintViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            var dto = new ComplaintDto
            {
                Description = viewModel.Description,
                IssueType = viewModel.IssueType,
                Status = viewModel.Status,
                Attachments = string.IsNullOrWhiteSpace(viewModel.AttachmentsText)
                    ? null
                    : viewModel.AttachmentsText
                        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .ToList(),
                Resolution = viewModel.Resolution,
                AdminNote = viewModel.AdminNote,
                ResolvedAt = viewModel.ResolvedAt,
                AdminId = viewModel.AdminId
            };

            var (success, message) =
                _complaintService.Edit(dto, viewModel.Id);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Could not update Complaint");
                return View(viewModel);
            }

            TempData["Success"] = message ?? "Complaint updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var (success, message) =
                _complaintService.Delete(id);

            if (success)
                TempData["Success"] = message ?? "Complaint deleted successfully";
            else
                TempData["Error"] = message;

            return RedirectToAction(nameof(Index));
        }
    }
}
