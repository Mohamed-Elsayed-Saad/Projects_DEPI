using AidAmena.DAL.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.BLL.ViewModels.ArtisanViewmodel
{
    public class ArtisanReviewVM
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string NationalId { get; set; }
        public string Profession { get; set; }
        public int ExperienceYears { get; set; }
        public VerificationStatus VerificationStatus { get; set; }
        public List<CertificateViewModel> Certificates { get; set; } = new();
    }
}
