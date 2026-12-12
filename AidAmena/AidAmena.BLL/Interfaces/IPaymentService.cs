using AidAmena.BLL.DTOs;

namespace AidAmena.BLL.Interfaces
{
    public interface IPaymentService
    {
        (bool, string?) Create(PaymentDto dto);
        (bool, string?) Delete(int id);
        (bool, string?) Edit(PaymentDto dto, int oldId);
        (bool, string?, List<PaymentDto>?) GetAll();
        (bool, string?, PaymentDto?) GetById(int id);
    }
}
