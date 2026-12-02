
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AidAmena.PL.Models.ViewModels
{
    public class CityViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "City name is required")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        [Display(Name = "City Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a Governorate")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Governorate")]
        [Display(Name = "Governorate")]
        public int GovernorateId { get; set; }
        public string? GovernorateName { get; set; }

        public IEnumerable<SelectListItem> Governorates { get; set; }
            = new List<SelectListItem>();
    }
}
