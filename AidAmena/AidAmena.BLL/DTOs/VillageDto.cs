
namespace AidAmena.BLL.DTOs
{
    public class VillageDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int CityId { get; set; }

        public string? CityName { get; set; }

        public int GovernorateId { get; set; }

        public string? GovernorateName { get; set; }
    }
}
