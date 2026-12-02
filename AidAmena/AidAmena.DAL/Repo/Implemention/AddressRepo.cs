using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace AidAmena.DAL.Repo.Implemention
{
    public class AddressRepo : IAddressRepo
    {
        private readonly AidAmenaDbContext _context;

        public AddressRepo(AidAmenaDbContext context)
        {
            _context = context;
        }

        public (bool, string?) Create(Address address)
        {
            try
            {
                var villageExists = _context.Villages
                    .Any(v => v.Id == address.VillageId);

                if (!villageExists)
                    return (false, "Village not found");

                var userExists = _context.Users
                    .Any(u => u.Id == address.UserId);

                if (!userExists)
                    return (false, "User not found");

                _context.Addresses.Add(address);
                _context.SaveChanges();

                return (true, "Address created successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?) Edit(Address newAddress, int oldAddressId)
        {
            try
            {
                var address = _context.Addresses
                    .Find(oldAddressId);

                if (address == null)
                    return (false, "Address not found");

                var villageExists = _context.Villages
                    .Any(v => v.Id == newAddress.VillageId);

                if (!villageExists)
                    return (false, "Village not found");

                address.Label = newAddress.Label;
                address.Street = newAddress.Street;
                address.Building = newAddress.Building;
                address.Apartment = newAddress.Apartment;
                address.Latitude = newAddress.Latitude;
                address.Longitude = newAddress.Longitude;
                address.VillageId = newAddress.VillageId;

                _context.SaveChanges();

                return (true, "Address updated successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, List<Address>?) GetAll()
        {
            try
            {
                var addresses = _context.Addresses
                    .Include(a => a.Village)
                        .ThenInclude(v => v!.City)
                            .ThenInclude(c => c!.Governorate)
                    .Include(a => a.User)
                    .AsNoTracking()
                    .ToList();

                return (true, null, addresses);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, Address?) GetById(int addressId)
        {
            try
            {
                var address = _context.Addresses
                    .Include(a => a.Village)
                        .ThenInclude(v => v!.City)
                            .ThenInclude(c => c!.Governorate)
                    .Include(a => a.User)
                    .AsNoTracking()
                    .FirstOrDefault(a => a.Id == addressId);

                if (address == null)
                    return (false, "Address not found", null);

                return (true, null, address);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, List<Address>?) GetByUserId(string userId)
{
    try
    {
        if (string.IsNullOrWhiteSpace(userId))
            return (false, "Invalid User ID", null);

        var addresses = _context.Addresses
    .Where(a => a.UserId == userId)
    .Include(a => a.User)
    .Include(a => a.Village)
        .ThenInclude(v => v!.City)
            .ThenInclude(c => c!.Governorate)
    .AsNoTracking()
    .ToList();

        return (true, null, addresses);
    }
    catch (Exception ex)
    {
        return (false, ex.Message, null);
    }
}

        public (bool, string?) Delete(int addressId)
        {
            try
            {
                var address = _context.Addresses
                    .Include(a => a.ServiceRequests)
                    .FirstOrDefault(a => a.Id == addressId);

                if (address == null)
                    return (false, "Address not found");

                if (address.ServiceRequests != null &&
                    address.ServiceRequests.Any())
                {
                    return (false,
                        "Cannot delete address because it has service requests");
                }

                _context.Addresses.Remove(address);
                _context.SaveChanges();

                return (true, "Address deleted successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}