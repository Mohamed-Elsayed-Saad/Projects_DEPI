using AidAmena.DAL.Enum;
namespace AidAmena.BLL.DTOs
{
    public class ComplaintDto
    {
        public int Id { get; set; }
        public string? Description { get; set; }
        public ComplaintIssueType? IssueType { get; set; }
        public ComplaintStatus Status { get; set; }
        public List<string>? Attachments { get; set; }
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
