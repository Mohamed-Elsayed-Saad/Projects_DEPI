using AidAmena.DAL.Entities;

namespace AidAmena.DAL.Repo.Abstraction
{
    public interface IAddressRepo
    {
        (bool, string?) Create(Address address);

        (bool, string?) Edit(Address newAddress, int oldAddressId);

        (bool, string?, List<Address>?) GetAll();

        (bool, string?, Address?) GetById(int addressId);

        (bool, string?, List<Address>?) GetByUserId(string userId);

        (bool, string?) Delete(int addressId);
    }
}