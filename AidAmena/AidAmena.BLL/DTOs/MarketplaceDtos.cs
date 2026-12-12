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
    public string Description { get; set; } = string.Empty;
    public int SubCategoryId { get; set; }
    public int AddressId { get; set; }
    public string Urgency { get; set; } = "Flexible";
    public DateOnly PreferredDate { get; set; }
    public TimeOnly PreferredTime { get; set; }
    public string? Notes { get; set; }
}

public sealed class RequestSummaryDto
{
    public int Id { get; set; }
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
    public int OfferCount { get; set; }
    public string? ArtisanName { get; set; }
}

public sealed class OfferDto
{
    public int Id { get; set; }
    public int ServiceRequestId { get; set; }
    public string ArtisanId { get; set; } = string.Empty;
    public string ArtisanName { get; set; } = string.Empty;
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
}

public sealed class NotificationDto
{
    public string Id { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class ServiceOptionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public sealed class RequestFormOptionsDto
{
    public List<ServiceOptionDto> Services { get; set; } = new();
    public List<AddressDto> Addresses { get; set; } = new();
    public List<LocationOptionDto> Villages { get; set; } = new();
}

public sealed class JobStatusDto { public string Status { get; set; } = string.Empty; }
public sealed class AvailabilityDto { public bool IsAvailable { get; set; } }
public sealed class LocationOptionDto { public int Id { get; set; } public string Name { get; set; } = string.Empty; public string City { get; set; } = string.Empty; public string Governorate { get; set; } = string.Empty; }
