using AidAmena.BLL.ViewModels.ArtisanViewmodel;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.BLL.Interfaces
{
    public interface ICertificateService
    { 
        // All certificates of the logged-in artisan
        (bool, string?, List<CertificateViewModel>?) GetMyCertificates(string userId);

        // One certificate, only if it belongs to the logged-in artisan
        (bool, string?, CertificateViewModel?) GetById(int certificateId, string userId);

        (bool, string?) Create(string userId, CertificateViewModel vm);
        (bool, string?) Update(string userId, CertificateViewModel vm);
        (bool, string?) Delete(string userId, int certificateId);
    }
}
