using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace AidAmena.DAL.Repo.Implemention;

public sealed class CertificateRepo(AidAmenaDbContext context) : ICertificateRepo
{
    public (bool, string?) Create(Certificate certificate)
    {
        if (string.IsNullOrWhiteSpace(certificate.CertificateName) || string.IsNullOrWhiteSpace(certificate.FileUrl))
            return (false, "Certificate name and file are required.");
        context.Certificates.Add(certificate);
        context.SaveChanges();
        return (true, "Certificate created.");
    }

    public (bool, string?) Delete(int certificateId)
    {
        var certificate = context.Certificates.Find(certificateId);
        if (certificate is null) return (false, "Certificate not found.");
        context.Certificates.Remove(certificate);
        context.SaveChanges();
        return (true, "Certificate deleted.");
    }

    public (bool, string?) Edit(Certificate newCertificate, int oldCertificateId)
    {
        var certificate = context.Certificates.Find(oldCertificateId);
        if (certificate is null) return (false, "Certificate not found.");
        certificate.CertificateName = newCertificate.CertificateName;
        certificate.FileUrl = newCertificate.FileUrl;
        certificate.ArtisanId = newCertificate.ArtisanId;
        context.SaveChanges();
        return (true, "Certificate updated.");
    }

    public (bool, string?, List<Certificate>?) GetAll()
    {
        var certificates = context.Certificates.AsNoTracking().Include(item => item.Artisan).ToList();
        return (true, null, certificates);
    }

    public (bool, string?, Certificate?) GetById(int certificateId)
    {
        var certificate = context.Certificates.AsNoTracking().Include(item => item.Artisan)
            .FirstOrDefault(item => item.Id == certificateId);
        return certificate is null ? (false, "Certificate not found.", null) : (true, null, certificate);
    }

    public (bool, string?, List<Certificate>?) GetByArtisanId(string artisanId)
    {
        if (string.IsNullOrWhiteSpace(artisanId)) return (false, "Artisan ID is required.", null);
        var certificates = context.Certificates.AsNoTracking()
            .Where(item => item.ArtisanId == artisanId)
            .OrderBy(item => item.CertificateName).ToList();
        return (true, null, certificates);
    }
}
