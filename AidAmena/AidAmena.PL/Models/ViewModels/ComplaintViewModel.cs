using AidAmena.DAL.Enum;
using System.ComponentModel.DataAnnotations;

namespace AidAmena.PL.Models.ViewModels
{
    public class ComplaintViewModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(2000)]
        public string? Description { get; set; }

        [Required]
        public ComplaintIssueType? IssueType { get; set; }

        public ComplaintStatus Status { get; set; }

        // Attachments are edited in the form as one comma-separated text,
        // and converted to/from the DTO's List<string> in the controller.
        public string? AttachmentsText { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? Resolution { get; set; }
        public string? AdminNote { get; set; }
        public DateTime? ResolvedAt { get; set; }

        public int ServiceRequestId { get; set; }

        public string? CustomerId { get; set; }
        public string? CustomerName { get; set; }

        public string? AdminId { get; set; }
    }
}
