
namespace AidAmena.DAL.Entities
{
    public class Customer
    {
        [Key]
        public string Id { get; set; }

        [ForeignKey(nameof(Id))]
        public User User { get; set; } = null!;

        public int? HomeVillageId { get; set; }
        public Village? HomeVillage { get; set; }

        public ICollection<ServiceRequest> ServiceRequests { get; set; }
            = new List<ServiceRequest>();
    }
}
