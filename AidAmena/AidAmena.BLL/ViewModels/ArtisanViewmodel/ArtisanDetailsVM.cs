using AidAmena.DAL.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.BLL.ViewModels.ArtisanViewmodel
{
    public class ArtisanDetailsVM
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string Profession { get; set; }
        public string? ProfileImageUrl { get; set; }

        public int ExperienceYears { get; set; }

        public AvailabilityStatus AvailabilityStatus { get; set; }

        public decimal AvgRating { get; set; }
    public decimal BasePrice { get; set; }

        public int CompletedJobs { get; set; }

        public List<string> ServedCities { get; set; } = new();

        public List<string> SubCategories { get; set; } = new();

        public List<string> Certificates { get; set; } = new();

        public List<string> PortfolioImages { get; set; } = new();

        public List<string> WorkingHours { get; set; } = new();
    }
}
