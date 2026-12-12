namespace AidAmena.BLL.DTOs
{
    public class ReviewDto
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public int Quality { get; set; }
        public int Price { get; set; }
        public int Punctuality { get; set; }
        public int Communication { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ServiceRequestId { get; set; }
        public string? CustomerId { get; set; }
        public string? ArtisanId { get; set; }
    }
}
