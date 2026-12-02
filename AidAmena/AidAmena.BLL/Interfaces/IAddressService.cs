using AidAmena.BLL.DTOs;

namespace AidAmena.BLL.Interfaces
{
    public interface IAddressService
    {
        (bool, string?, List<AddressDto>?) GetAll();

        (bool, string?, AddressDto?) GetById(int id);

        (bool, string?, List<AddressDto>?) GetByUserId(string userId);

        (bool, string?) Create(AddressDto addressDto);

        (bool, string?) Update(AddressDto addressDto);

        (bool, string?) Delete(int id);
    }
}