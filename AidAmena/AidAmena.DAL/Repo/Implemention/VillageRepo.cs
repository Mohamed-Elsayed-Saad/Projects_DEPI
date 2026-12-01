
using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace AidAmena.DAL.Repo.Implemention
{
    public class VillageRepo : IVillageRepo
    {
        private readonly AidAmenaDbContext _context;

        public VillageRepo(AidAmenaDbContext context)
        {
            _context = context;
        }

        public (bool, string?) Create(Village village)
        {
            try
            {
                var cityExists = _context.Cities
                    .Any(c => c.Id == village.CityId);

                if (!cityExists)
                    return (false, "City not found");

                _context.Villages.Add(village);
                _context.SaveChanges();

                return (true, "Village created successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?) Edit(Village newVillage, int oldVillageId)
        {
            try
            {
                var village = _context.Villages.Find(oldVillageId);

                if (village == null)
                    return (false, "Village not found");

                var cityExists = _context.Cities
                    .Any(c => c.Id == newVillage.CityId);

                if (!cityExists)
                    return (false, "City not found");

                village.Name = newVillage.Name;
                village.CityId = newVillage.CityId;

                _context.SaveChanges();

                return (true, "Village updated successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, List<Village>?) GetAll()
        {
            try
            {
                var villages = _context.Villages
                    .Include(v => v.City)
                    .ThenInclude(c => c!.Governorate)
                    .AsNoTracking()
                    .ToList();

                return (true, null, villages);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, Village?) GetById(int villageId)
        {
            try
            {
                var village = _context.Villages
                    .Include(v => v.City)
                    .ThenInclude(c => c!.Governorate)
                    .AsNoTracking()
                    .FirstOrDefault(v => v.Id == villageId);

                if (village == null)
                    return (false, "Village not found", null);

                return (true, null, village);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, List<Village>?) GetByCityId(int cityId)
        {
            try
            {
                var villages = _context.Villages
                    .Where(v => v.CityId == cityId)
                    .Include(v => v.City)
                    .AsNoTracking()
                    .ToList();

                return (true, null, villages);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?) Delete(int villageId)
        {
            try
            {
                var village = _context.Villages
                    .Include(v => v.Addresses)
                    .FirstOrDefault(v => v.Id == villageId);

                if (village == null)
                    return (false, "Village not found");

                if (village.Addresses != null && village.Addresses.Any())
                    return (false, "Cannot delete village because it has addresses");

                _context.Villages.Remove(village);
                _context.SaveChanges();

                return (true, "Village deleted successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
