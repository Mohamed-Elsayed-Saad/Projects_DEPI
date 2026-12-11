namespace AidAmena.PL.Models.ViewModels.Home;

public sealed class HomePageViewModel
{
    public int HappyCustomers { get; init; } = 1248;
    public decimal VerifiedArtisansPercent { get; init; } = 98.6m;
    public decimal AverageResponseMinutes { get; init; } = 4.2m;
    public int PublishedServices { get; init; } = 50;
    public string CustomerLoginUrl { get; init; } = "";
    public string CustomerRegisterUrl { get; init; } = "";
    public string ArtisanLoginUrl { get; init; } = "";
    public string ArtisanRegisterUrl { get; init; } = "";
}
