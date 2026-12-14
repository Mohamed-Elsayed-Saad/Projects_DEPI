namespace AidAmena.BLL.DTOs.Auth
{
    public class RegisterDto
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public int VillageId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        // Used when registering an artisan; ignored for customer accounts.
        public string? Profession { get; set; }
        public decimal BasePrice { get; set; }
        public string? NationalId { get; set; }
        public string? NationalIdExpiry { get; set; }
        public int? ExperienceYears { get; set; }
        public string? Bio { get; set; }
    }
}
