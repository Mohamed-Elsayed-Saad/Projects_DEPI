using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.DAL.Repo.Implemention
{
    public class ArtisanRepo : IArtisanRepo
    {
        private readonly AidAmenaDbContext _dbContext;

        public ArtisanRepo(AidAmenaDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public (bool, string?) Create(Artisan artisan)
        {

            try
            {
                _dbContext.Artisans.Add(artisan);
                _dbContext.SaveChanges();

                return (true, "Artisan created successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string) Delete(string ArtisanId)
        {
            try
            {
                var artisan = _dbContext.Artisans
                    .FirstOrDefault(a => a.Id == ArtisanId);

                if (artisan == null)
                    return (false, "Artisan not found");

                _dbContext.Artisans.Remove(artisan);
                _dbContext.SaveChanges();

                return (true, "Artisan deleted successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
        public (bool, string?, Artisan?) GetByUserId(string userId)
        {
            try
            {
                var artisan = _dbContext.Artisans
                    .AsNoTracking()
                    .Include(a => a.User)
                    .FirstOrDefault(a => a.UserId == userId);

                if (artisan == null)
                    return (false, "Artisan not found", null);

                return (true, null, artisan);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }
        public (bool, string?) Edit(Artisan newartisan, string oldartisanID)
        {
            try
            {
                var oldArtisan = _dbContext.Artisans
                    .FirstOrDefault(a => a.Id == oldartisanID);

                if (oldArtisan == null)
                    return (false, "Artisan not found");

                oldArtisan.NationalId = newartisan.NationalId;
                oldArtisan.Profession = newartisan.Profession;
                oldArtisan.ExperienceYears = newartisan.ExperienceYears;
                oldArtisan.AvailabilityStatus = newartisan.AvailabilityStatus;

                _dbContext.SaveChanges();

                return (true, "Artisan updated successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, List<Artisan>?) GetALL()
        {
            try
            {
                var artisans = _dbContext.Artisans
                    .AsNoTracking()
                    .ToList();

                return (true, null, artisans);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, Artisan?) GetById(string ArtisanId)
        {
            try
            {
                var artisan = _dbContext.Artisans
                    .AsNoTracking()
                    .FirstOrDefault(a => a.Id == ArtisanId);

                if (artisan == null)
                    return (false, "Artisan not found", null);

                return (true, null, artisan);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }
        public (bool, string?, List<Artisan>?, int) Search(int? subCategoryId, int? cityId,
    decimal? minRating, bool onlyAvailable, int page, int pageSize)
        {
            try
            {
                var query = _dbContext.Artisans
                    .AsNoTracking()
                    .Include(a => a.User)
                    .Where(a => a.VerificationStatus == VerificationStatus.Approved);

                if (subCategoryId.HasValue)
                    query = query.Where(a => a.SubCategories.Any(s => s.Id == subCategoryId.Value));

                if (cityId.HasValue)
                    query = query.Where(a => a.ServedCities.Any(c => c.Id == cityId.Value));

                if (minRating.HasValue)
                    query = query.Where(a => a.AvgRating >= minRating.Value);

                if (onlyAvailable)
                    query = query.Where(a => a.AvailabilityStatus == AvailabilityStatus.Available);

                var total = query.Count();

                var items = query
                    .OrderByDescending(a => a.AvgRating)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return (true, null, items, total);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null, 0);
            }
        }
        public (bool, string?, List<Artisan>?) GetPending()
        {
            try
            {
                var list = _dbContext.Artisans
                                      .AsNoTracking()
                                      .Include(a => a.User)
                                      .Include(a => a.ServedCities)
                                      .Include(a => a.Certificates)
                                      .AsSplitQuery()
                                      .Where(a => a.VerificationStatus == VerificationStatus.UnderReview
                                      || a.VerificationStatus == VerificationStatus.Pending)
                                      .OrderBy(a => a.CreatedOn)
                                       .ToList();

                return (true, null, list);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }
        public (bool, string?) UpdateVerification(string artisanId, VerificationStatus status, string adminId)
        {
            try
            {
                var artisan = _dbContext.Artisans.FirstOrDefault(a => a.Id == artisanId);

                if (artisan == null)
                    return (false, "Artisan not found");

                artisan.VerificationStatus = status;
                artisan.VerifiedByAdminId = adminId;
                artisan.ModifiedOn = DateTime.Now;

                _dbContext.SaveChanges();

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
        public (bool, string?, Artisan?) GetByIdWithDetails(string artisanId)
        {
            try
            {
                var artisan = _dbContext.Artisans
                    .AsNoTracking()
                    .Include(a => a.User)
                    .Include(a => a.SubCategories)
                    .Include(a => a.ServedCities)
                    .Include(a => a.Certificates)
                    .Include(a => a.PortfolioItems)
                    .Include(a => a.ArtisanWorkingHours)
                    .AsSplitQuery()
                    .FirstOrDefault(a => a.Id == artisanId);

                if (artisan == null)
                    return (false, "Artisan not found", null);

                return (true, null, artisan);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }
        public (bool, string?) UpdateSpecializations(string artisanId, List<int> subCategoryIds)
        {
            try
            {
                var artisan = _dbContext.Artisans
                    .Include(a => a.SubCategories)
                    .FirstOrDefault(a => a.Id == artisanId);

                if (artisan == null)
                    return (false, "Artisan not found");

                var selected = _dbContext.SubCategories
                    .Where(s => subCategoryIds.Contains(s.Id))
                    .ToList();

                artisan.SubCategories.Clear();
                artisan.SubCategories.AddRange(selected);

                _dbContext.SaveChanges();

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?) UpdateServedCities(string artisanId, List<int> cityIds)
        {
            try
            {
                var artisan = _dbContext.Artisans
                    .Include(a => a.ServedCities)
                    .FirstOrDefault(a => a.Id == artisanId);

                if (artisan == null)
                    return (false, "Artisan not found");

                var selected = _dbContext.Cities
                    .Where(c => cityIds.Contains(c.Id))
                    .ToList();

                artisan.ServedCities.Clear();
                artisan.ServedCities.AddRange(selected);

                _dbContext.SaveChanges();

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
        public (bool, string?, List<(int Id, string Name)>?) GetAllSubCategoryOptions()
        {
            try
            {
                var list = _dbContext.SubCategories
                    .AsNoTracking()
                    .OrderBy(s => s.Name)
                    .Select(s => new { s.Id, s.Name })
                    .AsEnumerable()
                    .Select(x => (x.Id, x.Name))
                    .ToList();

                return (true, null, list);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, List<(int Id, string Name)>?) GetAllCityOptions()
        {
            try
            {
                var list = _dbContext.Cities
                    .AsNoTracking()
                    .OrderBy(c => c.Name)
                    .Select(c => new { c.Id, c.Name })
                    .AsEnumerable()
                    .Select(x => (x.Id, x.Name))
                    .ToList();

                return (true, null, list);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }
    }
}
