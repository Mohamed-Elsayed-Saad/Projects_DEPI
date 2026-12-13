using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace AidAmena.DAL.Repo.Implemention;

public sealed class ArtisanRepo(AidAmenaDbContext context) : IArtisanRepo
{
    public (bool, string?) Create(Artisan artisan)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(artisan.UserId) || !context.Users.Any(user => user.Id == artisan.UserId))
                return (false, "User profile not found.");
            if (string.IsNullOrWhiteSpace(artisan.Id)) artisan.Id = Guid.NewGuid().ToString();
            context.Artisans.Add(artisan);
            context.SaveChanges();
            return (true, "Artisan created.");
        }
        catch (DbUpdateException)
        {
            return (false, "Could not save artisan profile.");
        }
    }

    public (bool, string) Delete(string artisanId)
    {
        var artisan = context.Artisans.Include(item => item.AssignedRequests).Include(item => item.Offers)
            .FirstOrDefault(item => item.Id == artisanId);
        if (artisan is null) return (false, "Artisan not found.");
        if (artisan.AssignedRequests.Count > 0 || artisan.Offers.Count > 0)
            return (false, "An artisan with requests or offers cannot be deleted.");
        context.Artisans.Remove(artisan);
        context.SaveChanges();
        return (true, "Artisan deleted.");
    }

    public (bool, string?) Edit(Artisan newartisan, string oldartisanID)
    {
        var artisan = context.Artisans.FirstOrDefault(item => item.Id == oldartisanID);
        if (artisan is null) return (false, "Artisan not found.");
        artisan.NationalId = newartisan.NationalId;
        artisan.Profession = newartisan.Profession;
        artisan.Bio = newartisan.Bio;
        artisan.NationalIdExpiry = newartisan.NationalIdExpiry;
        artisan.ExperienceYears = newartisan.ExperienceYears;
        artisan.AvailabilityStatus = newartisan.AvailabilityStatus;
        artisan.BasePrice = newartisan.BasePrice;
        context.SaveChanges();
        return (true, "Artisan updated.");
    }

    public (bool, string?, List<Artisan>?) GetALL()
    {
        var artisans = context.Artisans.AsNoTracking().Include(item => item.User)
            .OrderBy(item => item.User.Name).ToList();
        return (true, null, artisans);
    }

    public (bool, string?, Artisan?) GetById(string ArtisanId)
    {
        var artisan = context.Artisans.AsNoTracking().Include(item => item.User)
            .FirstOrDefault(item => item.Id == ArtisanId);
        return artisan is null ? (false, "Artisan not found.", null) : (true, null, artisan);
    }

    public (bool, string?, Artisan?) GetByIdWithDetails(string artisanId)
    {
        var artisan = context.Artisans.AsNoTracking()
            .Include(item => item.User)
            .Include(item => item.Certificates)
            .Include(item => item.PortfolioItems)
            .Include(item => item.ArtisanWorkingHours)
            .Include(item => item.Reviews)
            .Include(item => item.ServedCities)
            .Include(item => item.SubCategories)
            .FirstOrDefault(item => item.Id == artisanId);
        return artisan is null ? (false, "Artisan not found.", null) : (true, null, artisan);
    }

    public (bool, string?, Artisan?) GetByUserId(string userId)
    {
        var artisan = context.Artisans.AsNoTracking().Include(item => item.User)
            .FirstOrDefault(item => item.UserId == userId);
        return artisan is null ? (false, "Artisan profile not found.", null) : (true, null, artisan);
    }

    public (bool, string?, List<Artisan>?, int) Search(int? subCategoryId, int? cityId,
        decimal? minRating, decimal? minPrice, decimal? maxPrice, string? profession, bool onlyAvailable, int page, int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = context.Artisans.AsNoTracking().Include(item => item.User)
            .Where(item => item.VerificationStatus == VerificationStatus.Approved).AsQueryable();
        if (subCategoryId.HasValue)
            query = query.Where(item => item.SubCategories.Any(category => category.Id == subCategoryId.Value));
        if (cityId.HasValue)
            query = query.Where(item => item.ServedCities.Any(city => city.Id == cityId.Value));
        if (minRating.HasValue)
            query = query.Where(item => item.AvgRating >= minRating.Value);
        if (minPrice.HasValue)
            query = query.Where(item => item.BasePrice >= minPrice.Value);
        if (maxPrice.HasValue)
            query = query.Where(item => item.BasePrice <= maxPrice.Value);
        if (!string.IsNullOrWhiteSpace(profession))
            query = query.Where(item => item.Profession.Contains(profession.Trim()));
        if (onlyAvailable)
            query = query.Where(item => item.AvailabilityStatus == AvailabilityStatus.Available
                && item.VerificationStatus == VerificationStatus.Approved);

        var total = query.Count();
        var items = query.OrderByDescending(item => item.AvgRating)
            .ThenBy(item => item.User.Name)
            .Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return (true, null, items, total);
    }

    public (bool, string?, List<Artisan>?) GetPending()
    {
        var artisans = context.Artisans.AsNoTracking().Include(item => item.User)
            .Where(item => item.VerificationStatus == VerificationStatus.Pending
                || item.VerificationStatus == VerificationStatus.UnderReview)
            .OrderBy(item => item.CreatedOn).ToList();
        return (true, null, artisans);
    }

    public (bool, string?) UpdateVerification(string artisanId, VerificationStatus status, string adminId)
    {
        if (status is not (VerificationStatus.Approved or VerificationStatus.Rejected or VerificationStatus.UnderReview or VerificationStatus.Pending))
            return (false, "Unsupported verification status.");
        var artisan = context.Artisans.FirstOrDefault(item => item.Id == artisanId);
        if (artisan is null) return (false, "Artisan not found.");
        artisan.VerificationStatus = status;
        artisan.VerifiedByAdminId = string.IsNullOrWhiteSpace(adminId)
            ? null
            : context.Admins.Any(admin => admin.Id == adminId) ? adminId : null;
        artisan.ModifiedOn = DateTime.UtcNow;
        artisan.ModifierUser = string.IsNullOrWhiteSpace(adminId) ? null : adminId;
        context.SaveChanges();
        return (true, null);
    }

    public (bool, string?) UpdateSpecializations(string artisanId, List<int> subCategoryIds)
    {
        var artisan = context.Artisans.Include(item => item.SubCategories)
            .FirstOrDefault(item => item.Id == artisanId);
        if (artisan is null) return (false, "Artisan not found.");
        var requestedIds = (subCategoryIds ?? new()).Distinct().ToList();
        var selected = context.SubCategories.Where(category => requestedIds.Contains(category.Id)).ToList();
        if (selected.Count != requestedIds.Count) return (false, "One or more selected services do not exist.");
        artisan.SubCategories.Clear();
        foreach (var category in selected) artisan.SubCategories.Add(category);
        context.SaveChanges();
        return (true, null);
    }

    public (bool, string?) UpdateServedCities(string artisanId, List<int> cityIds)
    {
        var artisan = context.Artisans.Include(item => item.ServedCities)
            .FirstOrDefault(item => item.Id == artisanId);
        if (artisan is null) return (false, "Artisan not found.");
        var requestedIds = (cityIds ?? new()).Distinct().ToList();
        var selected = context.Cities.Where(city => requestedIds.Contains(city.Id)).ToList();
        if (selected.Count != requestedIds.Count) return (false, "One or more selected cities do not exist.");
        artisan.ServedCities.Clear();
        foreach (var city in selected) artisan.ServedCities.Add(city);
        context.SaveChanges();
        return (true, null);
    }

    public (bool, string?, List<(int Id, string Name)>?) GetAllSubCategoryOptions()
    {
        var options = context.SubCategories.AsNoTracking().OrderBy(item => item.Name)
            .Select(item => new { item.Id, item.Name }).ToList()
            .Select(item => (item.Id, item.Name)).ToList();
        return (true, null, options);
    }

    public (bool, string?, List<(int Id, string Name)>?) GetAllCityOptions()
    {
        var options = context.Cities.AsNoTracking().OrderBy(item => item.Name)
            .Select(item => new { item.Id, item.Name }).ToList()
            .Select(item => (item.Id, item.Name)).ToList();
        return (true, null, options);
    }
}
