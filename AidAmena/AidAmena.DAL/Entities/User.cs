
namespace AidAmena.DAL.Entities
{
    public class User
    {
        [Key]
        public string Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
       public string Role { get; set; }
        public string Stauts { get; set; }

        public ICollection<Address> Addresses { get; set; } = new List<Address>();
        public Customer? Customer { get; set; }
    }
}
// id name phone email password profileimage createdat stauts role
