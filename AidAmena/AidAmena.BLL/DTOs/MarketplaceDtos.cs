namespace AidAmena.BLL.DTOs;

public sealed class CreateAddressDto
{
    public string Label { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string? Building { get; set; }
    public string? Apartment { get; set; }
    public int VillageId { get; set; }
}

public sealed class CreateRequestDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int SubCategoryId { get; set; }
    public int AddressId { get; set; }
    public string Urgency { get; set; } = "Flexible";
    public DateOnly PreferredDate { get; set; }
    public TimeOnly PreferredTime { get; set; }
    public string? Notes { get; set; }
    public string? ArtisanId { get; set; }
    public decimal? CustomerBudget { get; set; }
}

public sealed class RequestSummaryDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Urgency { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateOnly PreferredDate { get; set; }
    public TimeOnly PreferredTime { get; set; }
    public int SubCategoryId { get; set; }
    public string SubCategory { get; set; } = string.Empty;
    public int AddressId { get; set; }
    public string AddressLabel { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal? CustomerBudget { get; set; }
    public string? PaymentMethod { get; set; }
    public string? PaymentStatus { get; set; }
    public int OfferCount { get; set; }
    public string? ArtisanOfferStatus { get; set; }
    public string? ArtisanName { get; set; }
    public string? ArtisanProfileImageUrl { get; set; }
    public string? ArtisanProfession { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerProfileImageUrl { get; set; }
    public decimal AcceptedOfferPrice { get; set; }
    public decimal CommissionRate { get; set; }
    public decimal PlatformCommission { get; set; }
    public decimal ArtisanEarnings { get; set; }
    public List<string> Images { get; set; } = new();
    public List<string> BeforePhotos { get; set; } = new();
    public List<string> AfterPhotos { get; set; } = new();
    public double? ArtisanLatitude { get; set; }
    public double? ArtisanLongitude { get; set; }
    public DateTime? LocationUpdatedAt { get; set; }
    public List<RequestStatusEventDto> StatusHistory { get; set; } = new();
}

public sealed class RequestStatusEventDto
{
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string? Note { get; set; }
}

public sealed class OfferDto
{
    public int Id { get; set; }
    public int ServiceRequestId { get; set; }
    public string ArtisanId { get; set; } = string.Empty;
    public string ArtisanName { get; set; } = string.Empty;
    public string? ArtisanProfileImageUrl { get; set; }
    public string? ArtisanProfession { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public sealed class CreateOfferDto
{
    public int ServiceRequestId { get; set; }
    public decimal Price { get; set; }
}

public sealed class CreateReviewDto
{
    public int ServiceRequestId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public int Communication { get; set; }
    public int Quality { get; set; }
    public int Price { get; set; }
    public int Punctuality { get; set; }
}

public sealed class CreateComplaintDto
{
    public int ServiceRequestId { get; set; }
    public string Description { get; set; } = string.Empty;
    public AidAmena.DAL.Enum.ComplaintIssueType? IssueType { get; set; }
}

public sealed class UpdateProfileDto
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? Profession { get; set; }
    public int? ExperienceYears { get; set; }
    public decimal? BasePrice { get; set; }
}

public sealed class NotificationDto
{
    public string Id { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? ActionUrl { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class FavoriteArtisanDto
{
    public string ArtisanId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Profession { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public decimal Rating { get; set; }
    public decimal BasePrice { get; set; }
    public int CompletedJobs { get; set; }
    public string Availability { get; set; } = string.Empty;
    public List<string> Cities { get; set; } = new();
}

public sealed class ChatMessageDto
{
    public int Id { get; set; }
    public string SenderUserId { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
}

public sealed class SendChatMessageDto
{
    public string Message { get; set; } = string.Empty;
}

public sealed class ServiceOptionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? CategoryName { get; set; }
}

public sealed class RequestFormOptionsDto
{
    public List<ServiceOptionDto> Services { get; set; } = new();
    public List<AddressDto> Addresses { get; set; } = new();
    public List<LocationOptionDto> Villages { get; set; } = new();
    public ArtisanPricingOptionDto? SelectedArtisan { get; set; }
    public int? HomeVillageId { get; set; }
}

public sealed class ArtisanPricingOptionDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Profession { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public List<int> ServiceIds { get; set; } = new();
    public List<int> CityIds { get; set; } = new();
}

public sealed class JobStatusDto { public string Status { get; set; } = string.Empty; }
public sealed class ArtisanLocationDto { public double Latitude { get; set; } public double Longitude { get; set; } }
public sealed class AdminPlatformSettingsDto
{
    public decimal CommissionRate { get; set; }
    public string Announcement { get; set; } = string.Empty;
    public bool AnnouncementEnabled { get; set; }
}

public sealed class CreateAdditionalCostDto
{
    public decimal Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
}
public sealed class AdditionalCostDecisionDto
{
    public bool Approved { get; set; }
    public string? Note { get; set; }
}
public sealed class AdditionalCostDto
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
public sealed class RequestPayoutDto
{
    public decimal Amount { get; set; }
    public string Method { get; set; } = string.Empty;
    public string AccountDetails { get; set; } = string.Empty;
}
public sealed class AvailabilityDto { public bool IsAvailable { get; set; } }
public sealed class LocationOptionDto { public int Id { get; set; } public string Name { get; set; } = string.Empty; public string? NameAr { get; set; } public int CityId { get; set; } public int GovernorateId { get; set; } public string City { get; set; } = string.Empty; public string? CityAr { get; set; } public string Governorate { get; set; } = string.Empty; public string? GovernorateAr { get; set; } }
