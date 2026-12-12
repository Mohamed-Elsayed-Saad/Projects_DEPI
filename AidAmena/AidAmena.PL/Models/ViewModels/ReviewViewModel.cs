using System.ComponentModel.DataAnnotations;

namespace AidAmena.PL.Models.ViewModels
{
    public class ReviewViewModel
    {
        public int Id { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [MaxLength(1000)]
        public string? Comment { get; set; }

        [Range(1, 5)]
        public int Quality { get; set; }

        [Range(1, 5)]
        public int Price { get; set; }

        [Range(1, 5)]
        public int Punctuality { get; set; }

        [Range(1, 5)]
        public int Communication { get; set; }

        public int ServiceRequestId { get; set; }
        public string? CustomerId { get; set; }
        public string? ArtisanId { get; set; }
    }
}
