using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;

namespace AidAmena.BLL.Services
{
    public class AddressService : IAddressService
    {
        private readonly IAddressRepo _addressRepo;

        public AddressService(IAddressRepo addressRepo)
        {
            _addressRepo = addressRepo;
        }

        private AddressDto MapToDto(Address address)
        {
            return new AddressDto
            {
                Id = address.Id,
                Label = address.Label,
                Street = address.Street,
                Building = address.Building,
                Apartment = address.Apartment,
                Latitude = address.Latitude,
                Longitude = address.Longitude,
                VillageId = address.VillageId,
                CityId = address.Village?.CityId ?? 0,
                VillageName = address.Village?.Name,
                CityName = address.Village?.City?.Name,
                GovernorateName = address.Village?.City?.Governorate?.Name,
                UserId = address.UserId,
                UserName = address.User?.Name
            };
        }

        public (bool, string?, List<AddressDto>?) GetAll()
        {
            var (success, message, addresses) = _addressRepo.GetAll();

            if (!success || addresses == null)
                return (false, message, null);

            var addressDtos = addresses
                .Select(a => MapToDto(a))
                .ToList();

            return (true, null, addressDtos);
        }

        public (bool, string?, AddressDto?) GetById(int id)
        {
            var (success, message, address) = _addressRepo.GetById(id);

            if (!success || address == null)
                return (false, message, null);

            return (true, null, MapToDto(address));
        }

        public (bool, string?, List<AddressDto>?) GetByUserId(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return (false, "Invalid User ID", null);

            var (success, message, addresses) =
                _addressRepo.GetByUserId(userId);

            if (!success || addresses == null)
                return (false, message, null);

            var addressDtos = addresses
                .Select(a => MapToDto(a))
                .ToList();

            return (true, null, addressDtos);
        }

       public (bool, string?) Create(AddressDto addressDto)
{
    if (string.IsNullOrWhiteSpace(addressDto.Label))
        return (false, "Address label is required");

    if (string.IsNullOrWhiteSpace(addressDto.Street))
        return (false, "Street is required");

    if (addressDto.VillageId <= 0)
        return (false, "Please select a valid Village");

    if (string.IsNullOrWhiteSpace(addressDto.UserId))
        return (false, "User is required");

    var address = new Address
    {
        Label = addressDto.Label.Trim(),
        Street = addressDto.Street.Trim(),
        Building = addressDto.Building,
        Apartment = addressDto.Apartment,
        Latitude = addressDto.Latitude,
        Longitude = addressDto.Longitude,
        VillageId = addressDto.VillageId,
        UserId = addressDto.UserId
    };

    return _addressRepo.Create(address);
}

        public (bool, string?) Update(AddressDto addressDto)
{
    if (addressDto.Id <= 0)
        return (false, "Invalid Address ID");

    if (string.IsNullOrWhiteSpace(addressDto.Label))
        return (false, "Address label is required");

    if (string.IsNullOrWhiteSpace(addressDto.Street))
        return (false, "Street is required");

    if (addressDto.VillageId <= 0)
        return (false, "Please select a valid Village");

    var address = new Address
    {
        Label = addressDto.Label.Trim(),
        Street = addressDto.Street.Trim(),
        Building = addressDto.Building,
        Apartment = addressDto.Apartment,
        Latitude = addressDto.Latitude,
        Longitude = addressDto.Longitude,
        VillageId = addressDto.VillageId
    };

    return _addressRepo.Edit(address, addressDto.Id);
}
        public (bool, string?) Delete(int id)
        {
            if (id <= 0)
                return (false, "Invalid Address ID");

            return _addressRepo.Delete(id);
        }
    }
}
