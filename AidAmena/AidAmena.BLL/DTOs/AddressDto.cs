namespace AidAmena.BLL.DTOs
{
    public class AddressDto
    {
        public int Id { get; set; }

        public string Label { get; set; } = string.Empty;

        public string Street { get; set; } = string.Empty;

        public string? Building { get; set; }

        public string? Apartment { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public int VillageId { get; set; }

        public int CityId { get; set; }

        public string? VillageName { get; set; }
        public string? VillageNameAr { get; set; }

        public string? CityName { get; set; }
        public string? CityNameAr { get; set; }

        public string? GovernorateName { get; set; }
        public string? GovernorateNameAr { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string? UserName { get; set; }
    }
}
