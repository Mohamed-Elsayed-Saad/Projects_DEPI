using AidAmena.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.DAL.Repo.Abstraction
{
    public interface IArtisanRepo
    {
        (bool, string?) Create(Artisan artisan);
        (bool, string?) Edit(Artisan newartisan, string oldartisanID); 
        (bool, string?, List<Artisan>?) GetALL();
        (bool, string?, Artisan?) GetById(string ArtisanId);

        (bool, string) Delete(string ArtisanId);
        (bool, string?, Artisan?) GetByIdWithDetails(string artisanId);
        (bool, string?, Artisan?) GetByUserId(string userId);
        (bool, string?, List<Artisan>?, int) Search(int? subCategoryId, int? cityId,
    decimal? minRating, decimal? minPrice, decimal? maxPrice, string? profession, bool onlyAvailable, int page, int pageSize);

        (bool, string?, List<Artisan>?) GetPending();
        (bool, string?) UpdateVerification(string artisanId, VerificationStatus status, string adminId);
        (bool, string?) UpdateSpecializations(string artisanId, List<int> subCategoryIds);
        (bool, string?) UpdateServedCities(string artisanId, List<int> cityIds);
        (bool, string?, List<(int Id, string Name)>?) GetAllSubCategoryOptions();
        (bool, string?, List<(int Id, string Name)>?) GetAllCityOptions();
    }
}
