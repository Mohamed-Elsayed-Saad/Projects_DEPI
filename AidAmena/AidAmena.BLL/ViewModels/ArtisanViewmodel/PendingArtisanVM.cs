using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.BLL.ViewModels.ArtisanViewmodel
{
    public class PendingArtisanVM
    {

        public string Id { get; set; }
        public string Name { get; set; }
        public string NationalId { get; set; }
        public string Profession { get; set; }
        public int ExperienceYears { get; set; }
        public string? City { get; set; }
        public DateTime SubmittedOn { get; set; }
        public List<CertificateViewModel> Certificates { get; set; } = new();

    }
}
