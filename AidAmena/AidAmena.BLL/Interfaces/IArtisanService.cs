using AidAmena.BLL.ViewModels.ArtisanViewmodel;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.BLL.Interfaces
{
    public interface IArtisanService
    { // Public pages
        (bool, string?, PagedResult<ArtisanListItemVM>?) GetList(ArtisanFilterVM filter);
        (bool, string?, ArtisanDetailsVM?) GetDetails(string artisanId);

        // Artisan dashboard (by logged-in user id)
        (bool, string?, ArtisanProfileVM?) GetMyProfile(string userId);
        (bool, string?, ArtisanEditVM?) GetForEdit(string userId);
        (bool, string?) Edit(string userId, ArtisanEditVM vm);

        // Specializations and service areas
        (bool, string?, List<int>?) GetSelectedSubCategoryIds(string userId);
        (bool, string?) SaveSpecializations(string userId, List<int> subCategoryIds);
        (bool, string?, List<int>?) GetSelectedCityIds(string userId);
        (bool, string?) SaveServiceAreas(string userId, List<int> cityIds);

        // Admin verification
        (bool, string?, List<PendingArtisanVM>?) GetPending();
        (bool, string?, ArtisanReviewVM?) GetForReview(string artisanId);
        public (bool, string?) Verify(string artisanId, string adminId);
        public (bool, string?) Reject(string artisanId, string adminId);
        (bool, string?, ManageSpecializationsVM?) GetManageSpecializations(string userId);
        (bool, string?, ManageServiceAreasVM?) GetManageServiceAreas(string userId);
    }
}
