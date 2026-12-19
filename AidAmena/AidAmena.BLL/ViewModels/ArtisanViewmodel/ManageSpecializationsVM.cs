
namespace AidAmena.BLL.ViewModels.ArtisanViewmodel
{
    public class ManageSpecializationsVM
    {
        [Required]
        public List<int> SelectedSubCategoryIds { get; set; } = new();

        public List<SelectListItem> AvailableSubCategories { get; set; } = new();
    }
}
