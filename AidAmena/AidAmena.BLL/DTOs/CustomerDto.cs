
using System.ComponentModel.DataAnnotations;

namespace AidAmena.BLL.DTOs
{
    public class CustomerDto
    {
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Name is required")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        public int ServiceRequestsCount { get; set; }
    }
}
