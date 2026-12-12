using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Enum;
using AidAmena.DAL.Repo.Abstraction;

namespace AidAmena.BLL.Services
{
    public class ComplaintService : IComplaintService
    {
        private readonly IComplaintRepo _complaintRepo;

        public ComplaintService(IComplaintRepo complaintRepo)
        {
            _complaintRepo = complaintRepo;
        }

        public (bool, string?) Create(ComplaintDto dto)
        {
            return _complaintRepo.Create(ToEntity(dto));
        }

        public (bool, string?) Delete(int id)
        {
            return _complaintRepo.Delete(id);
        }

        public (bool, string?) Edit(ComplaintDto dto, int oldId)
        {
            var complaint = ToEntity(dto);

            // Resolving a complaint stamps the time automatically.
            if (complaint.Status == ComplaintStatus.Resolved && complaint.ResolvedAt == null)
                complaint.ResolvedAt = DateTime.UtcNow;

            return _complaintRepo.Edit(complaint, oldId);
        }

        public (bool, string?, List<ComplaintDto>?) GetAll()
        {
            var (success, message, complaints) = _complaintRepo.GetAll();
            if (!success || complaints == null)
                return (false, message, null);

            var list = new List<ComplaintDto>();
            foreach (var c in complaints)
                list.Add(ToDto(c));

            return (true, null, list);
        }

        public (bool, string?, ComplaintDto?) GetById(int id)
        {
            var (success, message, complaint) = _complaintRepo.GetById(id);
            if (!success || complaint == null)
                return (false, message, null);

            return (true, null, ToDto(complaint));
        }

        public (bool, string?, List<ComplaintDto>?) GetByCustomer(string customerId)
        {
            var (success, message, complaints) = _complaintRepo.GetByCustomer(customerId);
            if (!success || complaints == null)
                return (false, message, null);

            var list = new List<ComplaintDto>();
            foreach (var c in complaints)
                list.Add(ToDto(c));

            return (true, null, list);
        }

        private Complaint ToEntity(ComplaintDto dto)
        {
            var complaint = new Complaint();
            complaint.Description = dto.Description;
            complaint.IssueType = dto.IssueType;
            complaint.Status = dto.Status;
            complaint.Attachments = dto.Attachments;
            complaint.Resolution = dto.Resolution;
            complaint.AdminNote = dto.AdminNote;
            complaint.ResolvedAt = dto.ResolvedAt;
            complaint.ServiceRequestId = dto.ServiceRequestId;
            complaint.CustomerId = dto.CustomerId!;
            complaint.AdminId = dto.AdminId;
            return complaint;
        }

        private ComplaintDto ToDto(Complaint c)
        {
            var dto = new ComplaintDto();
            dto.Id = c.Id;
            dto.Description = c.Description;
            dto.IssueType = c.IssueType;
            dto.Status = c.Status;
            dto.Attachments = c.Attachments;
            dto.CreatedAt = c.CreatedAt;
            dto.Resolution = c.Resolution;
            dto.AdminNote = c.AdminNote;
            dto.ResolvedAt = c.ResolvedAt;
            dto.ServiceRequestId = c.ServiceRequestId;
            dto.CustomerId = c.CustomerId;
            dto.CustomerName = c.Customer != null ? c.Customer.Id : null;
            dto.AdminId = c.AdminId;
            return dto;
        }
    }
}
