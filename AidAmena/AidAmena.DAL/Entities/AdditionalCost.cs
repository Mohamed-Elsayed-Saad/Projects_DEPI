using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.DAL.Entities
{
    public class AdditionalCost
    {
        public int ID { get; set; }
        public int Cost { get; set; }
        public string Reason { get; set; } = string.Empty; // سبب الشغل الزياده 


    }
}
