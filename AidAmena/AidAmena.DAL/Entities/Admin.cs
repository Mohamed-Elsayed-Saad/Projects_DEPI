using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AidAmena.DAL.Entities
{
    public class Admin
    {
        [Key] 
        public string Id { get; set; } = string.Empty;
        //navigation prop for one to one user
        public User? User { get; set; }
        public ICollection<Artisan> VerifiedArtisans { get; set; } = new List<Artisan>();

      
    }
}

//id