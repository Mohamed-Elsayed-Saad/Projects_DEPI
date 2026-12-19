
namespace AidAmena.BLL.ViewModels.ArtisanViewmodel
{
    public class PortfolioItemViewModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public IFormFile? Image { get; set; }

        public string? ArtisanId { get; set; }
    }
}
