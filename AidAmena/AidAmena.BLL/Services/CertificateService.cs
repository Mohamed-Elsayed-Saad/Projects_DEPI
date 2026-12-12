using AidAmena.BLL.Interfaces;
using AidAmena.BLL.ViewModels.ArtisanViewmodel;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.BLL.Services
{
    public class CertificateService : ICertificateService
    {

        private static readonly string[] AllowedExtensions = { ".pdf", ".jpg", ".jpeg", ".png" };
        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

        private readonly ICertificateRepo _certificateRepo;
        private readonly IArtisanRepo _artisanRepo;
        private readonly IFileService _fileService;

        public CertificateService(
            ICertificateRepo certificateRepo,
            IArtisanRepo artisanRepo,
            IFileService fileService)
        {
            _certificateRepo = certificateRepo;
            _artisanRepo = artisanRepo;
            _fileService = fileService;
        }

        private static CertificateViewModel MapToVM(Certificate c) => new()
        {
            Id = c.Id,
            CertificateName = c.CertificateName,
            FileUrl = c.FileUrl,
            ArtisanId = c.ArtisanId
        };

        // Finds the artisan that belongs to the logged-in user
        private (bool, string?, string?) GetArtisanId(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return (false, "Invalid user id", null);

            var (success, message, artisan) = _artisanRepo.GetByUserId(userId);

            if (!success || artisan == null)
                return (false, message ?? "Artisan not found", null);

            return (true, null, artisan.Id);
        }

        public (bool, string?, List<CertificateViewModel>?) GetMyCertificates(string userId)
        {
            var (ok, msg, artisanId) = GetArtisanId(userId);
            if (!ok) return (false, msg, null);

            var (success, message, certificates) = _certificateRepo.GetByArtisanId(artisanId!);

            if (!success || certificates == null)
                return (false, message, null);

            return (true, null, certificates.Select(MapToVM).ToList());
        }

        public (bool, string?, CertificateViewModel?) GetById(int certificateId, string userId)
        {
            if (certificateId <= 0)
                return (false, "Invalid certificate id", null);

            var (ok, msg, artisanId) = GetArtisanId(userId);
            if (!ok) return (false, msg, null);

            var (success, message, certificate) = _certificateRepo.GetById(certificateId);

            if (!success || certificate == null)
                return (false, message, null);

            // Ownership check
            if (certificate.ArtisanId != artisanId)
                return (false, "Certificate not found", null);

            return (true, null, MapToVM(certificate));
        }

        public (bool, string?) Create(string userId, CertificateViewModel vm)
        {
            if (vm == null)
                return (false, "Invalid certificate data");

            if (string.IsNullOrWhiteSpace(vm.CertificateName))
                return (false, "Certificate name is required");

            if (vm.File == null)
                return (false, "Certificate file is required");

            var (ok, msg, artisanId) = GetArtisanId(userId);
            if (!ok) return (false, msg);

            var (uploaded, uploadError, url) =
                _fileService.Upload(vm.File, "certificates", AllowedExtensions, MaxFileSize);

            if (!uploaded)
                return (false, uploadError);

            var certificate = new Certificate
            {
                CertificateName = vm.CertificateName.Trim(),
                FileUrl = url!,
                ArtisanId = artisanId!
            };

            return _certificateRepo.Create(certificate);
        }

        public (bool, string?) Update(string userId, CertificateViewModel vm)
        {
            if (vm == null || vm.Id <= 0)
                return (false, "Invalid certificate data");

            if (string.IsNullOrWhiteSpace(vm.CertificateName))
                return (false, "Certificate name is required");

            // Makes sure the certificate belongs to this artisan
            var (found, foundMsg, existing) = GetById(vm.Id, userId);
            if (!found || existing == null)
                return (false, foundMsg);

            var fileUrl = existing.FileUrl;

            // A new file is optional when editing
            if (vm.File != null)
            {
                var (uploaded, uploadError, url) =
                    _fileService.Upload(vm.File, "certificates", AllowedExtensions, MaxFileSize);

                if (!uploaded)
                    return (false, uploadError);

                fileUrl = url;
            }

            var updated = new Certificate
            {
                CertificateName = vm.CertificateName.Trim(),
                FileUrl = fileUrl!
            };

            return _certificateRepo.Edit(updated, vm.Id);
        }

        public (bool, string?) Delete(string userId, int certificateId)
        {
            // Ownership check before deleting
            var (found, foundMsg, _) = GetById(certificateId, userId);
            if (!found)
                return (false, foundMsg);

            return _certificateRepo.Delete(certificateId);
        }
    }
}
