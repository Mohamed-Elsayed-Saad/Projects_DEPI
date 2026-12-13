
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AidAmena.DAL.Entities
{
    public class Village
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? NameAr { get; set; }

        [MaxLength(30)]
        public string? SourceId { get; set; }

        // Relationship with City
        [ForeignKey(nameof(City))]
        public int CityId { get; set; }

        public City? City { get; set; }

        // One Village has many Addresses
        public ICollection<Address>? Addresses { get; set; }
    }
}
