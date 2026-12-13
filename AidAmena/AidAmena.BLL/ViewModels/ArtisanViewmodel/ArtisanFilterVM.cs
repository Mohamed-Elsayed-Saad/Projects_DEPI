using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.BLL.ViewModels.ArtisanViewmodel
{
    
      public class ArtisanFilterVM
    {
        public int? SubCategoryId { get; set; }
        public int? CityId { get; set; }
        public decimal? MinRating { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? Profession { get; set; }
        public bool OnlyAvailable { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 9;
    }
}
