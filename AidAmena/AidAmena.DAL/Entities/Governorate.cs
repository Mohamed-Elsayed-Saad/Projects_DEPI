
namespace AidAmena.DAL.Entities
{
    public class Governorate
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? NameAr { get; set; }

        [MaxLength(30)]
        public string? SourceId { get; set; }

        public ICollection<City>? Cities { get; set; }
    }
}
