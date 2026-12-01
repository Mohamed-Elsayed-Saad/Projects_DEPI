using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AidAmena.DAL.Entities
{
    public class ServiceRequest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        public List<string> Images { get; set; } = new();

        public List<string> BeforePhotos { get; set; } = new();

        public List<string> AfterPhotos { get; set; } = new();

        [MaxLength(500)]
        public string? Notes { get; set; }

        public PreferredSchedule PreferredSchedule { get; set; } = null!;

        [MaxLength(50)]
        public string Urgency { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Status { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        public DateTime CreatedAt { get; set; }
        #region Navigation Properties
        //Navigation Property
        public int SubCategoryId { get; set; }      // الـ FK
        public SubCategory SubCategory { get; set; } = null!; // الـ Navigation Property

        public int? ArtisanId { get; set; }   // nullable  FK
        public Artisan? Artisan { get; set; } // الـ Navigation Property

        public ICollection<Offer> Offers { get; set; } = new List<Offer>();

        public ICollection<AdditionalCost> AdditionalCosts { get; set; } = new List<AdditionalCost>();

        public ICollection<UsedMaterial> UsedMaterials { get; set; } = new List<UsedMaterial>();

        public Review? Review { get; set; }

        public Payment? Payment { get; set; }
        public ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();

        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public int AddressId { get; set; }
        public Address Address { get; set; } = null!;




        #endregion
    }

}
