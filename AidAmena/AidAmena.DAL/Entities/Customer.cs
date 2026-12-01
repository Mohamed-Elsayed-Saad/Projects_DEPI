using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AidAmena.DAL.Entities
{
    public class Customer
    {
        [Key] 
        public string Id { get; set; } = string.Empty;

        public ICollection<Review>? User_Review { get; set; } = new List<Review>();
        public ICollection<ServiceRequest>? User_ServiceRequest { get; set; } = new List<ServiceRequest>();
        public ICollection<Complaint>? User_Complaint { get; set; } = new List<Complaint>();
    }
}
//id
// icollectoin if review , ServiceRequest and Complaint to handle Customer feed back and requests
