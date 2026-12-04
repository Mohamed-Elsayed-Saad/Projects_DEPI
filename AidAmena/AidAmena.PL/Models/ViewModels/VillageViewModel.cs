using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AidAmena.PL.Models.ViewModels
{
    public class VillageViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Village name is required")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        [Display(Name = "Village Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a City")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid City")]
        [Display(Name = "City")]
        public int CityId { get; set; }

        public string? CityName { get; set; }

        public int GovernorateId { get; set; }

        public string? GovernorateName { get; set; }

        public IEnumerable<SelectListItem> Cities { get; set; }
            = new List<SelectListItem>();
    }
}