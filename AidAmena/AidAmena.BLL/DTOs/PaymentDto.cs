using AidAmena.DAL.Enum;

namespace AidAmena.BLL.DTOs
{
    public class PaymentDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public decimal CommissionRate { get; set; }
        public decimal PlatformRevenue { get; set; }
        public decimal ArtisanEarnings { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ServiceRequestId { get; set; }
    }
}
