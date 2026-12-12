using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AidAmena.BLL.ViewModels.ArtisanViewmodel
{
    public class ManageServiceAreasVM
    {
        [Required]
        public List<int> SelectedCityIds { get; set; } = new();

        public List<SelectListItem> AvailableCities { get; set; } = new();
    }
}
