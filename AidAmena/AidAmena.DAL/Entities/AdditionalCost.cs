namespace AidAmena.DAL.Entities
{
    public class AdditionalCost
    {
        public int ID { get; set; }

        public decimal Cost { get; set; }

        public string Reason { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ResolvedAt { get; set; }
        public string? CustomerNote { get; set; }

        public int ServiceRequestId { get; set; }

        public ServiceRequest ServiceRequest { get; set; } = null!;
    }
}
