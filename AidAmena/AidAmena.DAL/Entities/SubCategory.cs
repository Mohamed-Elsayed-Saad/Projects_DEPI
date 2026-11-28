
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AidAmena.DAL.Entities
{
    public class SubCategory
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        // Relationship with Category
        [ForeignKey(nameof(Category))]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        // Relationship with ServiceRequest
        public ICollection<ServiceRequest>? ServiceRequests { get; set; }
    }
}
