using AidAmena.DAL.Entities;

namespace AidAmena.DAL.Repo.Abstraction
{
    public interface IPaymentRepo
    {
        (bool, string?) Create(Payment payment);
        (bool, string?) Delete(int id);
        (bool, string?) Edit(Payment newPayment, int oldId);
        (bool, string?, List<Payment>?) GetAll();
        (bool, string?, Payment?) GetById(int id);

    }
}
