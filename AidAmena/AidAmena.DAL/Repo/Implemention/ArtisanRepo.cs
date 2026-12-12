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
        artisan.VerificationStatus = newartisan.VerificationStatus;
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
}
