
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AidAmena.DAL.Entities
{
    public class City
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? NameAr { get; set; }

        [MaxLength(30)]
        public string? SourceId { get; set; }

        // Relationship with Governorate
        [ForeignKey(nameof(Governorate))]
        public int GovernorateId { get; set; }

        public Governorate? Governorate { get; set; }

        // One City has many Villages
        public ICollection<Village>? Villages { get; set; }
    }
}
