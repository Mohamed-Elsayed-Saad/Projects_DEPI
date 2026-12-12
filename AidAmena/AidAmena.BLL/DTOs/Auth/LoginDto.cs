namespace AidAmena.BLL.DTOs.Auth
{
    public class LoginDto
    {
        public string Identifier { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
