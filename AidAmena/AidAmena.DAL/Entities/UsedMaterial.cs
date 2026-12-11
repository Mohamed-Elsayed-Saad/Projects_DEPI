//<<<<<<< HEAD

using Microsoft.EntityFrameworkCore;

//=======
﻿using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
//>>>>>>> origin/main
namespace AidAmena.DAL.Entities
{
    [PrimaryKey(nameof(ServiceRequestId), nameof(MaterialNo))]  // BECAUSE THIS ENTITY IS WEAK AND DONT HAVE ID (composite key) 
    public class UsedMaterial
    {
        public int MaterialNo { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
        public decimal Cost { get; set; }

        public int Quantity { get; set; }

        [ForeignKey("ServiceRequest")]
        public int ServiceRequestId { get; set; }
        public ServiceRequest ServiceRequest { get; set; } = null!;
    }
}
