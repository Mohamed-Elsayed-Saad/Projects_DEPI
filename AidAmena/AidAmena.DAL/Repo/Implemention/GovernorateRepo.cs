using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace AidAmena.DAL.Repo.Implemention
{
    public class GovernorateRepo : IGovernorateRepo
    {
        private readonly AidAmenaDbContext _context;

        public GovernorateRepo(AidAmenaDbContext context)
        {
            _context = context;
        }

        public (bool, string?) Create(Governorate governorate)
        {
            try
            {
                _context.Governorates.Add(governorate);
                _context.SaveChanges();

                return (true, "Governorate created successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?) Edit(Governorate newGovernorate, int oldGovernorateId)
        {
            try
            {
                var governorate = _context.Governorates
                    .Find(oldGovernorateId);

                if (governorate == null)
                    return (false, "Governorate not found");

                governorate.Name = newGovernorate.Name;

                _context.SaveChanges();

                return (true, "Governorate updated successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, List<Governorate>?) GetAll()
        {
            try
            {
                var governorates = _context.Governorates.ToList();

                return (true, null, governorates);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, Governorate?) GetById(int governorateId)
        {
            try
            {
                var governorate = _context.Governorates
                    .Find(governorateId);

                if (governorate == null)
                    return (false, "Governorate not found", null);

                return (true, null, governorate);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?) Delete(int governorateId)
        {
            try
            {
                var governorate = _context.Governorates
                    .Find(governorateId);

                if (governorate == null)
                    return (false, "Governorate not found");

                _context.Governorates.Remove(governorate);
                _context.SaveChanges();

                return (true, "Governorate deleted successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}