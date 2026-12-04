
using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace AidAmena.DAL.Repo.Implemention
{
    public class CityRepo : ICityRepo
    {
        private readonly AidAmenaDbContext _context;

        public CityRepo(AidAmenaDbContext context)
        {
            _context = context;
        }

        public (bool, string?) Create(City city)
        {
            try
            {
                var governorateExists = _context.Governorates
                    .Any(g => g.Id == city.GovernorateId);

                if (!governorateExists)
                    return (false, "Governorate not found");

                _context.Cities.Add(city);
                _context.SaveChanges();

                return (true, "City created successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?) Edit(City newCity, int oldCityId)
        {
            try
            {
                var city = _context.Cities.Find(oldCityId);

                if (city == null)
                    return (false, "City not found");

                var governorateExists = _context.Governorates
                    .Any(g => g.Id == newCity.GovernorateId);

                if (!governorateExists)
                    return (false, "Governorate not found");

                city.Name = newCity.Name;
                city.GovernorateId = newCity.GovernorateId;

                _context.SaveChanges();

                return (true, "City updated successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, List<City>?) GetAll()
        {
            try
            {
                var cities = _context.Cities
                    .Include(c => c.Governorate)
                    .AsNoTracking()
                    .ToList();

                return (true, null, cities);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, City?) GetById(int cityId)
        {
            try
            {
                var city = _context.Cities
                    .Include(c => c.Governorate)
                    .AsNoTracking()
                    .FirstOrDefault(c => c.Id == cityId);

                if (city == null)
                    return (false, "City not found", null);

                return (true, null, city);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, List<City>?) GetByGovernorateId(int governorateId)
        {
            try
            {
                var cities = _context.Cities
                    .Where(c => c.GovernorateId == governorateId)
                    .Include(c => c.Governorate)
                    .AsNoTracking()
                    .ToList();

                return (true, null, cities);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?) Delete(int cityId)
        {
            try
            {
                var city = _context.Cities
                    .Include(c => c.Villages)
                    .FirstOrDefault(c => c.Id == cityId);

                if (city == null)
                    return (false, "City not found");

                if (city.Villages != null && city.Villages.Any())
                    return (false, "Cannot delete city because it has villages");

                _context.Cities.Remove(city);
                _context.SaveChanges();

                return (true, "City deleted successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
