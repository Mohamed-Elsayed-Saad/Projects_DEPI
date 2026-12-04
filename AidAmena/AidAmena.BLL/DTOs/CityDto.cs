namespace AidAmena.BLL.DTOs
{
    public class CityDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int GovernorateId { get; set; }

        public string? GovernorateName { get; set; }
    }
}