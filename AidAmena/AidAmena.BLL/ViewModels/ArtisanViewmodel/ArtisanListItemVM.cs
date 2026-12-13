using AidAmena.DAL.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.BLL.ViewModels.ArtisanViewmodel
{
    public class ArtisanListItemVM
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Profession { get; set; }
        public decimal AvgRating { get; set; }
        public int ExperienceYears { get; set; }
        public int CompletedJobs { get; set; }
        public AvailabilityStatus AvailabilityStatus { get; set; }
    }
}
