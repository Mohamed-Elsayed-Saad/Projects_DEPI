namespace AidAmena.DAL.Entities
{
    public class AdditionalCost
    {
        public int ID { get; set; }

        public int Cost { get; set; }

        public string Reason { get; set; } = string.Empty;

        public int ServiceRequestId { get; set; }

        public ServiceRequest ServiceRequest { get; set; } = null!;
    }
}