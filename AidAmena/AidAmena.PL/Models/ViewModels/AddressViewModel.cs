
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AidAmena.PL.Models.ViewModels
{
    public class AddressViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Address label is required")]
        [MaxLength(50, ErrorMessage = "Label cannot exceed 50 characters")]
        [Display(Name = "Address Label")]
        public string Label { get; set; } = string.Empty;

        [Required(ErrorMessage = "Street is required")]
        [MaxLength(200, ErrorMessage = "Street cannot exceed 200 characters")]
        public string Street { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Building { get; set; }

        [MaxLength(50)]
        public string? Apartment { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        [Required(ErrorMessage = "Please select a Village")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Village")]
        [Display(Name = "Village")]
        public int VillageId { get; set; }

        public string? VillageName { get; set; }
        public string? CityName { get; set; }
        public string? GovernorateName { get; set; }

        public string UserId { get; set; } = string.Empty;
        public string? UserName { get; set; }

        public IEnumerable<SelectListItem> Villages { get; set; }
            = new List<SelectListItem>();
    }
}
