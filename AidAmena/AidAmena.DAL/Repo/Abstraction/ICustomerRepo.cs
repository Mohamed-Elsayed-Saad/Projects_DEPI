
using AidAmena.DAL.Entities;

namespace AidAmena.DAL.Repo.Abstraction
{
    public interface ICustomerRepo
    {
        (bool, string?) Create(Customer customer);

        (bool, string?) Edit(Customer newCustomer, string oldCustomerId);

        (bool, string?, List<Customer>?) GetAll();

        (bool, string?, Customer?) GetById(string customerId);

        (bool, string?) Delete(string customerId);
    }
}
