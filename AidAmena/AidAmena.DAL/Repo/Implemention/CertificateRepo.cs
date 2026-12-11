using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.DAL.Repo.Implemention
{
    public class CertificateRepo : ICertificateRepo
    {
        private readonly AidAmenaDbContext _dbContext;

        public CertificateRepo(AidAmenaDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public (bool, string?) Create(Certificate certificate)
        {
            try
            {
                _dbContext.Certificates.Add(certificate);
                _dbContext.SaveChanges();

                return (true, "Certificate created successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?) Edit(Certificate newCertificate, int oldCertificateId)
        {
            try
            {
                var oldCertificate = _dbContext.Certificates
                    .FirstOrDefault(c => c.Id == oldCertificateId);

                if (oldCertificate == null)
                    return (false, "Certificate not found");

                oldCertificate.CertificateName = newCertificate.CertificateName;
                oldCertificate.FileUrl = newCertificate.FileUrl;

                _dbContext.SaveChanges();

                return (true, "Certificate updated successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, List<Certificate>?) GetAll()
        {
            try
            {
                var certificates = _dbContext.Certificates.ToList();



                return (true, null, certificates);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, Certificate?) GetById(int certificateId)
        {
            try
            {
                var certificate = _dbContext.Certificates
                    .FirstOrDefault(c => c.Id == certificateId);

                if (certificate == null)
                    return (false, "Certificate not found", null);

                return (true, null, certificate);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?) Delete(int certificateId)
        {
            try
            {
                var certificate = _dbContext.Certificates
                    .FirstOrDefault(c => c.Id == certificateId);

                if (certificate == null)
                    return (false, "Certificate not found");

                certificate.IsDeleted = true;
                certificate.DeletedOn = DateTime.Now;
                _dbContext.SaveChanges();

                return (true, "Certificate deleted successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, List<Certificate>?) GetByArtisanId(string artisanId)
        {
            try
            {
                var list = _dbContext.Certificates
                    .AsNoTracking()
                    .Where(c => c.ArtisanId == artisanId)
                    .ToList();
                return (true, null, list);
            }
            catch (Exception ex) {
                return (false, ex.Message, null); 
            }
        }
    }
}
