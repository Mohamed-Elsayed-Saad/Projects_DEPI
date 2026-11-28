using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AidAmena.DAL.Entities
{
    public class User
    {
        [Key]
        public string Id { get; set; }

        [Required]
        [StringLength(100)
        public string Name { get; set; }

        [Phone]
        [StringLength(20)]
        public string Phone { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string ProfileImagePath { get; set; }

        public string PasswordHashed { get; set; }
        public string Stauts { get; set; }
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