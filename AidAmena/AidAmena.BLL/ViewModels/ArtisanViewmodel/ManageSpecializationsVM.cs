using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AidAmena.BLL.ViewModels.ArtisanViewmodel
{
    public class ManageSpecializationsVM
    {
        [Required]
        public List<int> SelectedSubCategoryIds { get; set; } = new();

        public List<SelectListItem> AvailableSubCategories { get; set; } = new();
    }
}
