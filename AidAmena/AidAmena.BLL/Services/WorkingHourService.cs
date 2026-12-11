using AidAmena.BLL.Interfaces;
using AidAmena.BLL.ViewModels.ArtisanViewmodel;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.BLL.Services
{
    public class WorkingHourService : IWorkingHourService
    {

        private readonly IArtisanWorkingHourRepo _workingHourRepo;
        private readonly IArtisanRepo _artisanRepo;

        public WorkingHourService(IArtisanWorkingHourRepo workingHourRepo, IArtisanRepo artisanRepo)
        {
            _workingHourRepo = workingHourRepo;
            _artisanRepo = artisanRepo;
        }

        private static ArtisanWorkingHourViewModel MapToVM(ArtisanWorkingHour w) => new()
        {
            Id = w.Id,
            Day = w.Day,
            FromTime = w.FromTime,
            ToTime = w.ToTime,
            ArtisanId = w.ArtisanId
        };

        private (bool, string?, string?) GetArtisanId(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return (false, "Invalid user id", null);

            var (success, message, artisan) = _artisanRepo.GetByUserId(userId);

            if (!success || artisan == null)
                return (false, message ?? "Artisan not found", null);

            return (true, null, artisan.Id);
        }

        // True if the new time range overlaps another range on the same day
        private bool HasOverlap(string artisanId, ArtisanWorkingHourViewModel vm, int? ignoreId)
        {
            var (success, _, hours) = _workingHourRepo.GetByArtisanId(artisanId);

            if (!success || hours == null)
                return false;

            return hours.Any(w =>
                w.Id != ignoreId &&
                w.Day == vm.Day &&
                vm.FromTime < w.ToTime &&
                vm.ToTime > w.FromTime);
        }

        public (bool, string?, List<ArtisanWorkingHourViewModel>?) GetMyWorkingHours(string userId)
        {
            var (ok, msg, artisanId) = GetArtisanId(userId);
            if (!ok) return (false, msg, null);

            var (success, message, hours) = _workingHourRepo.GetByArtisanId(artisanId!);

            if (!success || hours == null)
                return (false, message, null);

            return (true, null, hours
                .OrderBy(w => w.Day)
                .ThenBy(w => w.FromTime)
                .Select(MapToVM)
                .ToList());
        }

        public (bool, string?, ArtisanWorkingHourViewModel?) GetById(int id, string userId)
        {
            if (id <= 0)
                return (false, "Invalid working hour id", null);

            var (ok, msg, artisanId) = GetArtisanId(userId);
            if (!ok) return (false, msg, null);

            var (success, message, hour) = _workingHourRepo.GetById(id);

            if (!success || hour == null)
                return (false, message, null);

            // Ownership check
            if (hour.ArtisanId != artisanId)
                return (false, "Working hour not found", null);

            return (true, null, MapToVM(hour));
        }

        public (bool, string?) Add(string userId, ArtisanWorkingHourViewModel vm)
        {
            if (vm == null)
                return (false, "Invalid data");

            if (vm.ToTime <= vm.FromTime)
                return (false, "End time must be after start time.");

            var (ok, msg, artisanId) = GetArtisanId(userId);
            if (!ok) return (false, msg);

            if (HasOverlap(artisanId!, vm, null))
                return (false, "This time range overlaps with an existing working hour.");

            var entity = new ArtisanWorkingHour
            {
                Day = vm.Day,
                FromTime = vm.FromTime,
                ToTime = vm.ToTime,
                ArtisanId = artisanId!
            };

            return _workingHourRepo.Create(entity);
        }

        public (bool, string?) Edit(string userId, ArtisanWorkingHourViewModel vm)
        {
            if (vm == null || vm.Id <= 0)
                return (false, "Invalid data");

            if (vm.ToTime <= vm.FromTime)
                return (false, "End time must be after start time.");

            // Ownership check
            var (found, foundMsg, _) = GetById(vm.Id, userId);
            if (!found)
                return (false, foundMsg);

            var (ok, msg, artisanId) = GetArtisanId(userId);
            if (!ok) return (false, msg);

            if (HasOverlap(artisanId!, vm, vm.Id))
                return (false, "This time range overlaps with an existing working hour.");

            var updated = new ArtisanWorkingHour
            {
                Day = vm.Day,
                FromTime = vm.FromTime,
                ToTime = vm.ToTime
            };

            return _workingHourRepo.Edit(updated, vm.Id);
        }

        public (bool, string?) Delete(string userId, int id)
        {
            var (found, foundMsg, _) = GetById(id, userId);
            if (!found)
                return (false, foundMsg);

            return _workingHourRepo.Delete(id);
        }
    }
}
