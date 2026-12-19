using AidAmena.DAL.Enum;
using System.ComponentModel.DataAnnotations;
namespace AidAmena.DAL.Entities
{
    public class Payment
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public decimal Amount { get; set; }
        public decimal CommissionRate { get; set; }
        public decimal ArtisanEarnings { get; set; }
       
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public decimal PlatformRevenue { get; set; }

        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        public PaymentMethod PaymentMethod { get; set; }
        [MaxLength(80)] public string? MerchantReference { get; set; }
        [MaxLength(80)] public string? ProviderReference { get; set; }
        public int ServiceRequestId { get; set; }
        public ServiceRequest ServiceRequest { get; set; } = null!;
    }
}
