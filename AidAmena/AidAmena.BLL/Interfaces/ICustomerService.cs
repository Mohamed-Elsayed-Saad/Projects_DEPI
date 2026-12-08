
using AidAmena.BLL.DTOs;

namespace AidAmena.BLL.Interfaces
{
    public interface ICustomerService
    {
        (bool, string?) Create(CustomerDto customerDto);

        (bool, string?) Edit(CustomerDto customerDto, string customerId);

        (bool, string?, List<CustomerDto>?) GetAll();

        (bool, string?, CustomerDto?) GetById(string customerId);

        (bool, string?) Delete(string customerId);
    }
}
