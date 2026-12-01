using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AidAmena.DAL.Entities
{
    public class Notification
    {
        [Key] public string Id { get; set; } = string.Empty;
        public string? Message { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }= DateTime.Now;
        // foreign key prop
        public string UserId { get; set; } = string.Empty;

        //nav prop back to the User
        public User User { get; set; } = null!;
    }
}
//id message IsRead CreatedAt