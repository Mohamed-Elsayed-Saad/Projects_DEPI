using AidAmena.DAL.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AidAmena.DAL.Entities
 
{
    public class Complaint
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(2000)]
        public string? Description { get; set; }
        
        public List<String>? Attachments { get; set; }  //multivalued
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Resolution { get; set; }
        public string? AdminNote { get; set; }
        public DateTime? ResolvedAt { get; set; }

        [Required]
        public  ComplaintIssueType? IssueType { get; set; }    // nullable to make enum null then make it required 

        public ComplaintStatus Status { get; set; } = ComplaintStatus.Open;


        [ForeignKey("ServiceRequest")]
        public int ServiceRequestId { get; set; }
        public ServiceRequest ServiceRequest { get; set; } = null!;

        [ForeignKey("Customer")]
        public string CustomerId { get; set; } = null!;
        public Customer Customer { get; set; } = null!;

        [ForeignKey("Admin")]
        public string? AdminId { get; set; }
        public Admin? Admin { get; set; }

    }
}
