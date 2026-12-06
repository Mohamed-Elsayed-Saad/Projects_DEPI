using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace AidAmena.DAL.Repo.Impelementation
{
    public class PaymentRepo:IPaymentRepo
    {
        private readonly AidAmenaDbContext _context;
        public PaymentRepo(AidAmenaDbContext context) => _context = context;

        public (bool, string?) Create(Payment payment)
        {
            try
            {
                _context.Payments.Add(payment);
                _context.SaveChanges();
                return (true, null);
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public (bool, string?) Delete(int id)
        {
            try
            {
                var payment = _context.Payments.Find(id);
                if (payment == null) return (false, "Payment not found");
                _context.Payments.Remove(payment);
                _context.SaveChanges();
                return (true, null);
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public (bool, string?) Edit(Payment newPayment, int oldId)
        {
            try
            {
                var old = _context.Payments.Find(oldId);
                if (old == null) return (false, "Payment not found");

                old.Status = newPayment.Status;
                old.Amount = newPayment.Amount;
                old.CommissionRate = newPayment.CommissionRate;
                old.ArtisanEarnings = newPayment.ArtisanEarnings;
                old.PlatformRevenue = newPayment.PlatformRevenue;
                old.PaymentMethod = newPayment.PaymentMethod;

                _context.SaveChanges();
                return (true, null);
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public (bool, string?, List<Payment>?) GetAll()
        {
            try
            {
                var list = _context.Payments.Include(p => p.ServiceRequest).ToList();
                return (true, null, list);
            }
            catch (Exception ex) { return (false, ex.Message, null); }
        }

        public (bool, string?, Payment?) GetById(int id)
        {
            try
            {
                var payment = _context.Payments
                    .Include(p => p.ServiceRequest)
                    .FirstOrDefault(p => p.ID == id);
                if (payment == null) return (false, "Payment not found", null);
                return (true, null, payment);
            }
            catch (Exception ex) { return (false, ex.Message, null); }
        }
    }
}
