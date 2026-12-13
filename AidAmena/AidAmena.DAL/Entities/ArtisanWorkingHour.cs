
namespace AidAmena.DAL.Entities
{
    public class ArtisanWorkingHour : AdminConfigration
    {
        
        public int Id { get; set; }

        [Required]
        public DayOfWeek Day { get; set; }

        [Required]
        public TimeOnly FromTime { get; set; }

        [Required]
        public TimeOnly ToTime { get; set; }

        // Foreign Key
        public string? ArtisanId { get; set; }

        [ForeignKey(nameof(ArtisanId))]
        public Artisan? Artisan { get; set; }
    }
}
