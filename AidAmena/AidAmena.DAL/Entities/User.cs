using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AidAmena.DAL.Entities
{
    public class User
    {
        [Key]
        public string Id { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string ProfileImagePath { get; set; } = string.Empty;

        public string PasswordHashed { get; set; } = string.Empty;
        public string Stauts { get; set; } = string.Empty;
        // Collection navigation property for user notifications
        public ICollection<Notification> User_Notifications { get; set; } = new List<Notification>();
        // Collection navigation property for user addresses

        public ICollection<Address> User_Addresses { get; set; } = new List<Address>();

   // User Can be an admin or Artisan or  customer

        public Admin? admin { get; set; }

     
        public Artisan? artisan { get; set; }

        public Customer? customer { get; set; }

    }
}
// id name phone email password profileimage createdat stauts role 