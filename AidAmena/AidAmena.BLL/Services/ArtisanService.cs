using AidAmena.BLL.Interfaces;
using AidAmena.BLL.ViewModels.ArtisanViewmodel;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Enum;
using AidAmena.DAL.Repo.Abstraction;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.BLL.Services
{
    public class ArtisanService : IArtisanService
    {
        private readonly IArtisanRepo _artisanRepo;

        public ArtisanService(IArtisanRepo artisanRepo)
        {
            _artisanRepo = artisanRepo;
        }

        // ---------------- Mapping ----------------

        private static ArtisanListItemVM MapToListItem(Artisan a) => new()
        {
            Id = a.Id,
            Name = a.User?.Name ?? string.Empty,
            ProfileImageUrl = a.User?.ProfileImageUrl,
            Profession = a.Profession,
            AvgRating = a.AvgRating,
            BasePrice = a.BasePrice,
            ExperienceYears = a.ExperienceYears,
            CompletedJobs = a.CompletedJobs,
            AvailabilityStatus = a.AvailabilityStatus
        };

        private static ArtisanDetailsVM MapToDetails(Artisan a) => new()
        {
            Id = a.Id,
            Name = a.User?.Name ?? string.Empty,
            ProfileImageUrl = a.User?.ProfileImageUrl,
            Profession = a.Profession,
            ExperienceYears = a.ExperienceYears,
            AvailabilityStatus = a.AvailabilityStatus,
            AvgRating = a.AvgRating,
            BasePrice = a.BasePrice,
            CompletedJobs = a.CompletedJobs,
            ServedCities = a.ServedCities.Select(c => c.Name).ToList(),
            SubCategories = a.SubCategories.Select(s => s.Name).ToList(),
            Certificates = a.Certificates.Select(c => c.CertificateName).ToList(),
            PortfolioImages = a.PortfolioItems
                .Where(p => !string.IsNullOrEmpty(p.ImageUrl))
                .Select(p => p.ImageUrl!)
                .ToList(),
            WorkingHours = a.ArtisanWorkingHours
                .OrderBy(w => w.Day)
                .Select(w => $"{w.Day}: {w.FromTime:hh\\:mm tt} - {w.ToTime:hh\\:mm tt}")
                .ToList()
        };

        private static ArtisanProfileVM MapToProfile(Artisan a) => new()
        {
            Id = a.Id,
            Profession = a.Profession,
            ExperienceYears = a.ExperienceYears,
            VerificationStatus = a.VerificationStatus,
            AvailabilityStatus = a.AvailabilityStatus,
            Balance = a.Balance,
            AvgRating = a.AvgRating,
            CompletedJobs = a.CompletedJobs
        };

        // ---------------- Public pages ----------------

        public (bool, string?, PagedResult<ArtisanListItemVM>?) GetList(ArtisanFilterVM filter)
        {
            filter ??= new ArtisanFilterVM();

            if (filter.Page < 1) filter.Page = 1;
            if (filter.PageSize < 1) filter.PageSize = 9;

            var (success, message, artisans, total) = _artisanRepo.Search(
                filter.SubCategoryId,
                filter.CityId,
                filter.MinRating,
                filter.MinPrice,
                filter.MaxPrice,
                filter.Profession,
                filter.OnlyAvailable,
                filter.Page,
                filter.PageSize);

            if (!success || artisans == null)
                return (false, message, null);

            return (true, null, new PagedResult<ArtisanListItemVM>
            {
                Items = artisans.Select(MapToListItem).ToList(),
                TotalCount = total,
                Page = filter.Page,
                PageSize = filter.PageSize
            });
        }

        public (bool, string?, ArtisanDetailsVM?) GetDetails(string artisanId)
        {
            if (string.IsNullOrWhiteSpace(artisanId))
                return (false, "Invalid artisan id", null);

            var (success, message, artisan) = _artisanRepo.GetByIdWithDetails(artisanId);

            if (!success || artisan == null)
                return (false, message, null);

            // Only approved artisans have a public profile
            if (artisan.VerificationStatus != VerificationStatus.Approved)
                return (false, "Artisan not found", null);

            return (true, null, MapToDetails(artisan));
        }

        // ---------------- Artisan dashboard ----------------

        public (bool, string?, ArtisanProfileVM?) GetMyProfile(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return (false, "Invalid user id", null);

            var (success, message, artisan) = _artisanRepo.GetByUserId(userId);

            if (!success || artisan == null)
                return (false, message, null);

            return (true, null, MapToProfile(artisan));
        }

        public (bool, string?, ArtisanEditVM?) GetForEdit(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return (false, "Invalid user id", null);

            var (success, message, artisan) = _artisanRepo.GetByUserId(userId);

            if (!success || artisan == null)
                return (false, message, null);

            return (true, null, new ArtisanEditVM
            {
                NationalId = artisan.NationalId,
                Profession = artisan.Profession,
                ExperienceYears = artisan.ExperienceYears,
                AvailabilityStatus = artisan.AvailabilityStatus,
                BasePrice = artisan.BasePrice
            });
        }

        public (bool, string?) Edit(string userId, ArtisanEditVM vm)
        {
            if (vm == null)
                return (false, "Invalid data");

            if (string.IsNullOrWhiteSpace(userId))
                return (false, "Invalid user id");

            var (success, message, artisan) = _artisanRepo.GetByUserId(userId);

            if (!success || artisan == null)
                return (false, message ?? "Artisan not found");

            if (vm.AvailabilityStatus == AvailabilityStatus.Available && artisan.VerificationStatus != VerificationStatus.Approved)
                return (false, "Your account must be approved before you can accept jobs.");

            var updated = new Artisan
            {
                NationalId = vm.NationalId.Trim(),
                Profession = vm.Profession.Trim(),
                ExperienceYears = vm.ExperienceYears,
                AvailabilityStatus = vm.AvailabilityStatus,
                BasePrice = vm.BasePrice
            };

            return _artisanRepo.Edit(updated, artisan.Id);
        }

        // ---------------- Specializations and service areas ----------------

        public (bool, string?, List<int>?) GetSelectedSubCategoryIds(string userId)
        {
            var (success, message, artisan) = GetArtisanWithDetailsByUser(userId);

            if (!success || artisan == null)
                return (false, message, null);

            return (true, null, artisan.SubCategories.Select(s => s.Id).ToList());
        }

        public (bool, string?) SaveSpecializations(string userId, List<int> subCategoryIds)
        {
            var (success, message, artisan) = _artisanRepo.GetByUserId(userId);

            if (!success || artisan == null)
                return (false, message ?? "Artisan not found");

            return _artisanRepo.UpdateSpecializations(
                artisan.Id, subCategoryIds ?? new List<int>());
        }

        public (bool, string?, List<int>?) GetSelectedCityIds(string userId)
        {
            var (success, message, artisan) = GetArtisanWithDetailsByUser(userId);

            if (!success || artisan == null)
                return (false, message, null);

            return (true, null, artisan.ServedCities.Select(c => c.Id).ToList());
        }

        public (bool, string?) SaveServiceAreas(string userId, List<int> cityIds)
        {
            var (success, message, artisan) = _artisanRepo.GetByUserId(userId);

            if (!success || artisan == null)
                return (false, message ?? "Artisan not found");

            return _artisanRepo.UpdateServedCities(
                artisan.Id, cityIds ?? new List<int>());
        }

        // ---------------- Admin verification ----------------

        private static PendingArtisanVM MapToPending(Artisan a) => new()
        {
            Id = a.Id,
            Name = a.User?.Name ?? string.Empty,
            NationalId = a.NationalId,
            Profession = a.Profession,
            ExperienceYears = a.ExperienceYears,
            City = a.ServedCities.FirstOrDefault()?.Name,
            SubmittedOn = a.CreatedOn,
            Certificates = a.Certificates.Select(c => new CertificateViewModel
            {
                Id = c.Id,
                CertificateName = c.CertificateName,
                FileUrl = c.FileUrl,
                ArtisanId = c.ArtisanId
            }).ToList()
        };

        public (bool, string?, List<PendingArtisanVM>?) GetPending()
        {
            var (success, message, artisans) = _artisanRepo.GetPending();

            if (!success || artisans == null)
                return (false, message, null);

            return (true, null, artisans.Select(MapToPending).ToList());
        }

        public (bool, string?, ArtisanReviewVM?) GetForReview(string artisanId)
        {
            if (string.IsNullOrWhiteSpace(artisanId))
                return (false, "Invalid artisan id", null);

            var (success, message, artisan) = _artisanRepo.GetByIdWithDetails(artisanId);

            if (!success || artisan == null)
                return (false, message, null);

            return (true, null, new ArtisanReviewVM
            {
                Id = artisan.Id,
                Name = artisan.User?.Name ?? string.Empty,
                NationalId = artisan.NationalId,
                Profession = artisan.Profession,
                ExperienceYears = artisan.ExperienceYears,
                VerificationStatus = artisan.VerificationStatus,
                Certificates = artisan.Certificates.Select(c => new CertificateViewModel
                {
                    Id = c.Id, // change to c.Id if you renamed it
                    CertificateName = c.CertificateName,
                    FileUrl = c.FileUrl,
                    ArtisanId = c.ArtisanId
                }).ToList()
            });
        }

        public (bool, string?) Verify(string artisanId, string adminId)
        {
            if (string.IsNullOrWhiteSpace(artisanId))
                return (false, "Invalid artisan id");

            var result = _artisanRepo.UpdateVerification(
                artisanId, VerificationStatus.Approved, adminId);

            // TODO: send a notification to the artisan via INotificationService (M1)
            return result;
        }

        public (bool, string?) Reject(string artisanId, string adminId)
        {
            if (string.IsNullOrWhiteSpace(artisanId))
                return (false, "Invalid artisan id");

            var result = _artisanRepo.UpdateVerification(
                artisanId, VerificationStatus.Rejected, adminId);

            // TODO: send a notification to the artisan via INotificationService (M1)
            return result;
        }

        // ---------------- Helpers ----------------

        private (bool, string?, Artisan?) GetArtisanWithDetailsByUser(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return (false, "Invalid user id", null);

            var (success, message, artisan) = _artisanRepo.GetByUserId(userId);

            if (!success || artisan == null)
                return (false, message, null);

            return _artisanRepo.GetByIdWithDetails(artisan.Id);
        }
        public (bool, string?, ManageSpecializationsVM?) GetManageSpecializations(string userId)
        {
            var (ok, msg, selected) = GetSelectedSubCategoryIds(userId);
            if (!ok || selected == null)
                return (false, msg, null);

            var (success, message, options) = _artisanRepo.GetAllSubCategoryOptions();
            if (!success || options == null)
                return (false, message, null);

            return (true, null, new ManageSpecializationsVM
            {
                SelectedSubCategoryIds = selected,
                AvailableSubCategories = options
                    .Select(o => new SelectListItem(o.Name, o.Id.ToString()))
                    .ToList()
            });
        }

        public (bool, string?, ManageServiceAreasVM?) GetManageServiceAreas(string userId)
        {
            var (ok, msg, selected) = GetSelectedCityIds(userId);
            if (!ok || selected == null)
                return (false, msg, null);

            var (success, message, options) = _artisanRepo.GetAllCityOptions();
            if (!success || options == null)
                return (false, message, null);

            return (true, null, new ManageServiceAreasVM
            {
                SelectedCityIds = selected,
                AvailableCities = options
                    .Select(o => new SelectListItem(o.Name, o.Id.ToString()))
                    .ToList()
            });
        }
    }
}
