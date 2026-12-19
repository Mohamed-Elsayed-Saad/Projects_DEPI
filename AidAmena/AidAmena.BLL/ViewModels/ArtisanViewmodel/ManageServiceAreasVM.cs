
namespace AidAmena.BLL.ViewModels.ArtisanViewmodel
{
    public class ManageServiceAreasVM
    {
        [Required]
        public List<int> SelectedCityIds { get; set; } = new();

        public List<SelectListItem> AvailableCities { get; set; } = new();
    }
}
