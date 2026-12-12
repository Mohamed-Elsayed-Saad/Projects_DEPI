using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;

namespace AidAmena.BLL.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepo _paymentRepo;

        public PaymentService(IPaymentRepo paymentRepo)
        {
            _paymentRepo = paymentRepo;
        }

        public (bool, string?) Create(PaymentDto dto)
        {
            var payment = ToEntity(dto);

            // The commission split is calculated here, not taken from outside.
            payment.PlatformRevenue = dto.Amount * dto.CommissionRate;
            payment.ArtisanEarnings = dto.Amount - payment.PlatformRevenue;

            return _paymentRepo.Create(payment);
        }

        public (bool, string?) Delete(int id)
        {
            return _paymentRepo.Delete(id);
        }

        public (bool, string?) Edit(PaymentDto dto, int oldId)
        {
            var payment = ToEntity(dto);

            payment.PlatformRevenue = dto.Amount * dto.CommissionRate;
            payment.ArtisanEarnings = dto.Amount - payment.PlatformRevenue;

            return _paymentRepo.Edit(payment, oldId);
        }

        public (bool, string?, List<PaymentDto>?) GetAll()
        {
            var (success, message, payments) = _paymentRepo.GetAll();
            if (!success || payments == null)
                return (false, message, null);

            var list = new List<PaymentDto>();
            foreach (var p in payments)
                list.Add(ToDto(p));

            return (true, null, list);
        }

        public (bool, string?, PaymentDto?) GetById(int id)
        {
            var (success, message, payment) = _paymentRepo.GetById(id);
            if (!success || payment == null)
                return (false, message, null);

            return (true, null, ToDto(payment));
        }

        private Payment ToEntity(PaymentDto dto)
        {
            var payment = new Payment();
            payment.Amount = dto.Amount;
            payment.CommissionRate = dto.CommissionRate;
            payment.PaymentMethod = dto.PaymentMethod;
            payment.Status = dto.Status;
            payment.ServiceRequestId = dto.ServiceRequestId;
            return payment;
        }

        private PaymentDto ToDto(Payment p)
        {
            var dto = new PaymentDto();
            dto.Id = p.ID;
            dto.Amount = p.Amount;
            dto.CommissionRate = p.CommissionRate;
            dto.PlatformRevenue = p.PlatformRevenue;
            dto.ArtisanEarnings = p.ArtisanEarnings;
            dto.PaymentMethod = p.PaymentMethod;
            dto.Status = p.Status;
            dto.CreatedAt = p.CreatedAt;
            dto.ServiceRequestId = p.ServiceRequestId;
            return dto;
        }
    }
}
