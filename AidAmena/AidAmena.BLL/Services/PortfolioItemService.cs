using AidAmena.BLL.Interfaces;
using AidAmena.BLL.ViewModels.ArtisanViewmodel;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.BLL.Services
{
    public class PortfolioItemService : IPortfolioItemService
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

        private readonly IPortfolioItemRepo _portfolioRepo;
        private readonly IArtisanRepo _artisanRepo;
        private readonly IFileService _fileService;

        public PortfolioItemService(
            IPortfolioItemRepo portfolioRepo,
            IArtisanRepo artisanRepo,
            IFileService fileService)
        {
            _portfolioRepo = portfolioRepo;
            _artisanRepo = artisanRepo;
            _fileService = fileService;
        }

        private static PortfolioItemViewModel MapToVM(PortfolioItem p) => new()
        {
            Id = p.Id,
            Title = p.Title,
            Description = p.Description,
            ImageUrl = p.ImageUrl,
            ArtisanId = p.ArtisanId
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

        public (bool, string?, List<PortfolioItemViewModel>?) GetMyPortfolio(string userId)
        {
            var (ok, msg, artisanId) = GetArtisanId(userId);
            if (!ok) return (false, msg, null);

            var (success, message, items) = _portfolioRepo.GetByArtisanId(artisanId!);

            if (!success || items == null)
                return (false, message, null);

            return (true, null, items.Select(MapToVM).ToList());
        }

        public (bool, string?) Add(string userId, PortfolioItemViewModel vm)
        {
            if (vm == null)
                return (false, "Invalid data");

            if (string.IsNullOrWhiteSpace(vm.Title))
                return (false, "Title is required");

            if (vm.Image == null)
                return (false, "Image is required");

            var (ok, msg, artisanId) = GetArtisanId(userId);
            if (!ok) return (false, msg);

            var (uploaded, uploadError, url) =
                _fileService.Upload(vm.Image, "portfolio", AllowedExtensions, MaxFileSize);

            if (!uploaded)
                return (false, uploadError);

            var item = new PortfolioItem
            {
                Title = vm.Title.Trim(),
                Description = vm.Description?.Trim(),
                ImageUrl = url!,
                ArtisanId = artisanId!
            };

            return _portfolioRepo.Create(item);
        }

        public (bool, string?) Delete(string userId, int id)
        {
            if (id <= 0)
                return (false, "Invalid portfolio item id");

            var (ok, msg, artisanId) = GetArtisanId(userId);
            if (!ok) return (false, msg);

            var (success, message, item) = _portfolioRepo.GetById(id);

            if (!success || item == null)
                return (false, message);

            // Ownership check
            if (item.ArtisanId != artisanId)
                return (false, "Portfolio item not found");

            return _portfolioRepo.Delete(id);
        }
    }
}
