using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.DAL.Repo.Implemention
{
    public class ArtisanWorkingHourRepo : IArtisanWorkingHourRepo
    {
        private readonly AidAmenaDbContext _dbContext;

        public ArtisanWorkingHourRepo(AidAmenaDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public (bool, string?) Create(ArtisanWorkingHour artisanWorkingHour)
        {
            try
            {
                _dbContext.ArtisanWorkingHours.Add(artisanWorkingHour);
                _dbContext.SaveChanges();

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?) Edit(ArtisanWorkingHour newArtisanWorkingHour, int oldArtisanWorkingHourId)
        {
            try
            {
                var oldArtisanWorkingHour = _dbContext.ArtisanWorkingHours
                    .FirstOrDefault(a => a.Id == oldArtisanWorkingHourId);

                if (oldArtisanWorkingHour == null)
                    return (false, "Artisan Working Hour not found");

                oldArtisanWorkingHour.Day = newArtisanWorkingHour.Day;
                oldArtisanWorkingHour.FromTime = newArtisanWorkingHour.FromTime;
                oldArtisanWorkingHour.ToTime = newArtisanWorkingHour.ToTime;
                oldArtisanWorkingHour.ModifiedOn = DateTime.Now;

                _dbContext.SaveChanges();

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, List<ArtisanWorkingHour>?) GetAll()
        {
            try
            {
                var workingHours = _dbContext.ArtisanWorkingHours.ToList();

                return (true, null, workingHours);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, ArtisanWorkingHour?) GetById(int id)
        {
            try
            {
                var workingHour = _dbContext.ArtisanWorkingHours
                    .FirstOrDefault(a => a.Id == id);

                if (workingHour == null)
                    return (false, "Artisan Working Hour not found", null);

                return (true, null, workingHour);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?) Delete(int id)
        {
            try
            {
                var workingHour = _dbContext.ArtisanWorkingHours
                    .FirstOrDefault(a => a.Id == id);

                if (workingHour == null)
                    return (false, "Artisan Working Hour not found");

                _dbContext.ArtisanWorkingHours.Remove(workingHour);
                _dbContext.SaveChanges();

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, List<ArtisanWorkingHour>?) GetByArtisanId(string artisanId)
        {
            try
            {
                var workingHours = _dbContext.ArtisanWorkingHours
                    .Where(a => a.ArtisanId == artisanId)
                    .ToList();

                return (true, null, workingHours);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }
    }
}
