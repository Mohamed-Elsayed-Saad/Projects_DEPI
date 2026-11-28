
using System.ComponentModel.DataAnnotations;

namespace AidAmena.PL.Models.ViewModels
{
    public class GovernorateViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Governorate name is required")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        [Display(Name = "Governorate Name")]
        public string Name { get; set; } = string.Empty;
    }
}
