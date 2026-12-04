
namespace AidAmena.DAL.Entities
{
    public class Customer
    {
        [Key]
        public string Id { get; set; }

        public ICollection<ServiceRequest> ServiceRequests { get; set; }
            = new List<ServiceRequest>();
    }
}
