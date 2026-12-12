using System.ComponentModel.DataAnnotations;

namespace AidAmenaPL.Models.ViewModels
{
    public class UsedMaterialViewModel
    {

        public int ServiceRequestId { get; set; }
        public int MaterialNo { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        public decimal Cost { get; set; }

        public int Quantity { get; set; }

        public decimal TotalCost => Cost * Quantity;
    }
}
