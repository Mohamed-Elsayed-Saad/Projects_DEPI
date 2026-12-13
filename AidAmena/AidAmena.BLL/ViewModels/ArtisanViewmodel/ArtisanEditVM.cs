using AidAmena.DAL.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AidAmena.BLL.ViewModels.ArtisanViewmodel
{
    public class ArtisanEditVM
    {
        [Required(ErrorMessage = "The National Id is required")]
        [RegularExpression(@"^\d{14}$", ErrorMessage = "The National Id is 14 digits")]
        public string NationalId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Profession { get; set; }

        [Range(0, 60)]
        public int ExperienceYears { get; set; }

        public AvailabilityStatus AvailabilityStatus { get; set; }

        [Range(typeof(decimal), "0", "1000000")]
        public decimal BasePrice { get; set; }
    }
}
