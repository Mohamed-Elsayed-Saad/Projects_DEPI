
namespace AidAmena.DAL.Entities
{
    public class PortfolioItem : AdminConfigration
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }
        [Required]
        public string ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; }


        // Foreign Key

        
        public string? ArtisanId { get; set; }

        [ForeignKey(nameof(ArtisanId))]
        public Artisan? Artisan { get; set; }
    }
}
