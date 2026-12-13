
using Microsoft.EntityFrameworkCore;

namespace AidAmena.DAL.Entities
{
    public class Artisan : AdminConfigration
    {
        public string Id { get; set; }

        public string NationalId { get; set; } // الرقم القومي 

        public string Profession {  get; set; } // المهنه الاساسيه 

        [MaxLength(2000)]
        public string? Bio { get; set; }

        public DateTime? NationalIdExpiry { get; set; }

        public int  ExperienceYears { get; set; }

        public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.UnderReview;

        public AvailabilityStatus AvailabilityStatus { get; set; }// حاله العاميل متاح ولا لا 
        [Precision(18, 2)]

        public decimal Balance { get; set; }// الرصيد 
        [Precision(18, 2)]


        public decimal AvgRating {  get; set; }

        [Precision(18, 2)]
        public decimal BasePrice { get; set; }

        public int? HomeVillageId { get; set; }
        public Village? HomeVillage { get; set; }

        public int CompletedJobs { get; set; }// عدد الطلابات الي الحرفي انهاها 













        // relation
        
        [ForeignKey("User")]
        public string UserId { get; set; }
        public User User { get; set; }

        
        [ForeignKey("VerifiedBy")]
        public string? VerifiedByAdminId { get; set; }
        public Admin VerifiedBy { get; set; }

     
        public List<City> ServedCities { get; set; } = new();

       
        public List<SubCategory> SubCategories { get; set; } = new();

       
        public List<ServiceRequest> AssignedRequests { get; set; } = new();

        
        public List<Offer> Offers { get; set; } = new();

        
        public List<Review> Reviews { get; set; } = new();

       
        public List<Certificate> Certificates { get; set; } = new();

        

        public List<PortfolioItem> PortfolioItems { get; set; } = new();
        public List<ArtisanWorkingHour> ArtisanWorkingHours { get; set; } = new();

    }

    

}

