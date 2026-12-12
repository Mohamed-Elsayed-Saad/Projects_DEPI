using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AidAmena.BLL.ViewModels.ArtisanViewmodel
{
    public class ArtisanWorkingHourViewModel : IValidatableObject
    {
        public int Id { get; set; }

        [Required]
        public DayOfWeek Day { get; set; }

        [Required]
        public TimeOnly FromTime { get; set; }

        [Required]
        public TimeOnly ToTime { get; set; }

        public string? ArtisanId { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (ToTime <= FromTime)
            {
                yield return new ValidationResult(
                    "End time must be after start time.",
                    new[] { nameof(ToTime) });
            }
        }
    }
}
