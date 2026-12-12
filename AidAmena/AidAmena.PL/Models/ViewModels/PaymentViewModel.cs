using AidAmena.DAL.Enum;
using System.ComponentModel.DataAnnotations;

namespace AidAmenaPL.Models.ViewModels
{
    public class PaymentViewModel
    {
        public int Id { get; set; }

        [Range(0.01, 100000000)]
        public decimal Amount { get; set; }

        [Range(0, 1)]
        public decimal CommissionRate { get; set; }

        public PaymentMethod PaymentMethod { get; set; }

        public PaymentStatus Status { get; set; }

        public int ServiceRequestId { get; set; }
    }
}
