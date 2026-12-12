using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Enum;
using Microsoft.EntityFrameworkCore;

namespace AidAmena.BLL.Services;

public sealed class MarketplaceService(AidAmenaDbContext context) : IMarketplaceService
{
    public async Task<(bool, string?, List<AddressDto>?)> GetAddressesAsync(string userId)
    {
        var addresses = await context.Addresses.AsNoTracking()
            .Where(address => address.UserId == userId)
            .Include(address => address.Village)!.ThenInclude(village => village!.City)!.ThenInclude(city => city!.Governorate)
            .ToListAsync();
        return (true, null, addresses.Select(MapAddress).ToList());
    }

    public async Task<(bool, string?)> CreateAddressAsync(string userId, CreateAddressDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Label) || string.IsNullOrWhiteSpace(request.Street) || request.VillageId <= 0)
            return (false, "Enter an address label, street, and area.");
        if (!await context.Customers.AnyAsync(customer => customer.Id == userId))
            return (false, "Customer profile not found.");
        if (!await context.Villages.AnyAsync(village => village.Id == request.VillageId))
            return (false, "Selected area was not found.");

        context.Addresses.Add(new Address
        {
            Label = request.Label.Trim(), Street = request.Street.Trim(),
            Building = request.Building?.Trim(), Apartment = request.Apartment?.Trim(),
            VillageId = request.VillageId, UserId = userId
        });
        await context.SaveChangesAsync();
        return (true, "Address saved.");
    }

    public async Task<(bool, string?)> UpdateAddressAsync(string userId, int id, CreateAddressDto request)
    {
        var address = await context.Addresses.FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId);
        if (address is null) return (false, "Address not found.");
        if (string.IsNullOrWhiteSpace(request.Label) || string.IsNullOrWhiteSpace(request.Street) || request.VillageId <= 0)
            return (false, "Enter an address label, street, and area.");
        if (!await context.Villages.AnyAsync(village => village.Id == request.VillageId))
            return (false, "Selected area was not found.");

        address.Label = request.Label.Trim();
        address.Street = request.Street.Trim();
        address.Building = request.Building?.Trim();
        address.Apartment = request.Apartment?.Trim();
        address.VillageId = request.VillageId;
        await context.SaveChangesAsync();
        return (true, "Address updated.");
    }

    public async Task<(bool, string?)> DeleteAddressAsync(string userId, int id)
    {
        var address = await context.Addresses.Include(item => item.ServiceRequests)
            .FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId);
        if (address is null) return (false, "Address not found.");
        if (address.ServiceRequests?.Count > 0) return (false, "This address is attached to a service request.");
        context.Addresses.Remove(address);
        await context.SaveChangesAsync();
        return (true, "Address deleted.");
    }

    public async Task<(bool, string?, List<RequestSummaryDto>?)> GetCustomerRequestsAsync(string userId)
    {
        var requests = await RequestQuery().Where(request => request.CustomerId == userId)
            .OrderByDescending(request => request.CreatedAt).ToListAsync();
        return (true, null, requests.Select(MapRequest).ToList());
    }

    public async Task<RequestFormOptionsDto> GetRequestFormOptionsAsync(string userId)
    {
        var addresses = await GetAddressesAsync(userId);
        var services = await context.SubCategories.AsNoTracking().OrderBy(item => item.Name)
            .Select(item => new ServiceOptionDto { Id = item.Id, Name = item.Name }).ToListAsync();
        return new RequestFormOptionsDto
        {
            Services = services,
            Addresses = addresses.Item3 ?? new List<AddressDto>(),
            Villages = await context.Villages.AsNoTracking().Include(village => village.City)!.ThenInclude(city => city!.Governorate)
                .OrderBy(village => village.Name)
                .Select(village => new LocationOptionDto { Id = village.Id, Name = village.Name, City = village.City!.Name, Governorate = village.City.Governorate!.Name })
                .ToListAsync()
        };
    }

    public async Task<(bool, string?, RequestSummaryDto?)> CreateRequestAsync(string userId, CreateRequestDto input)
    {
        if (string.IsNullOrWhiteSpace(input.Description) || input.Description.Trim().Length > 1000)
            return (false, "Describe the issue in 1,000 characters or fewer.", null);
        if (input.PreferredDate < DateOnly.FromDateTime(DateTime.Today))
            return (false, "Choose today or a later date.", null);
        if (!await context.Customers.AnyAsync(customer => customer.Id == userId))
            return (false, "Customer profile not found.", null);
        if (!await context.SubCategories.AnyAsync(category => category.Id == input.SubCategoryId))
            return (false, "Selected service was not found.", null);
        if (!await context.Addresses.AnyAsync(address => address.Id == input.AddressId && address.UserId == userId))
            return (false, "Choose one of your saved addresses.", null);

        var request = new ServiceRequest
        {
            Description = input.Description.Trim(),
            SubCategoryId = input.SubCategoryId,
            AddressId = input.AddressId,
            CustomerId = userId,
            Urgency = string.IsNullOrWhiteSpace(input.Urgency) ? "Flexible" : input.Urgency.Trim(),
            Status = "Open",
            Notes = input.Notes?.Trim(),
            PreferredSchedule = new PreferredSchedule { Date = input.PreferredDate, Time = input.PreferredTime },
            CreatedAt = DateTime.UtcNow
        };
        context.ServiceRequests.Add(request);
        await context.SaveChangesAsync();
        var saved = await RequestQuery().FirstAsync(item => item.Id == request.Id);
        return (true, null, MapRequest(saved));
    }

    public async Task<(bool, string?, RequestSummaryDto?, List<OfferDto>?)> GetCustomerRequestAsync(string userId, int requestId)
    {
        var request = await RequestQuery().Include(item => item.Offers).ThenInclude(offer => offer.Artisan).ThenInclude(artisan => artisan.User)
            .FirstOrDefaultAsync(item => item.Id == requestId && item.CustomerId == userId);
        if (request is null) return (false, "Request not found.", null, null);
        var offers = request.Offers.Select(offer => new OfferDto
        {
            Id = offer.Id, ServiceRequestId = offer.ServiceRequestId, ArtisanId = offer.ArtisanId,
            ArtisanName = offer.Artisan?.User?.Name ?? "Artisan", Price = offer.Price,
            Status = offer.Status, CreatedAt = offer.CreatedAt
        }).ToList();
        return (true, null, MapRequest(request), offers);
    }

    public async Task<(bool, string?, List<RequestSummaryDto>?)> GetAvailableRequestsAsync(string artisanUserId)
    {
        var artisan = await context.Artisans.AsNoTracking().FirstOrDefaultAsync(item => item.UserId == artisanUserId);
        if (artisan is null) return (false, "Artisan profile not found.", null);
        if (artisan.VerificationStatus != VerificationStatus.Approved)
            return (false, "Your artisan profile must be approved before receiving jobs.", new List<RequestSummaryDto>());
        var requests = await RequestQuery().Where(request => request.Status == "Open" && request.ArtisanId == null)
            .OrderByDescending(request => request.CreatedAt).ToListAsync();
        return (true, null, requests.Select(MapRequest).ToList());
    }

    public async Task<(bool, string?, List<RequestSummaryDto>?)> GetArtisanJobsAsync(string artisanUserId)
    {
        var artisan = await context.Artisans.AsNoTracking().FirstOrDefaultAsync(item => item.UserId == artisanUserId);
        if (artisan is null) return (false, "Artisan profile not found.", null);
        var requests = await RequestQuery().Where(request => request.ArtisanId == artisan.Id)
            .OrderByDescending(request => request.CreatedAt).ToListAsync();
        return (true, null, requests.Select(MapRequest).ToList());
    }

    public async Task<(bool, string?)> CreateOfferAsync(string artisanUserId, CreateOfferDto input)
    {
        if (input.Price <= 0) return (false, "Offer price must be greater than zero.");
        var artisan = await context.Artisans.FirstOrDefaultAsync(item => item.UserId == artisanUserId);
        if (artisan is null) return (false, "Artisan profile not found.");
        if (artisan.VerificationStatus != VerificationStatus.Approved) return (false, "Your artisan profile is awaiting approval.");
        var request = await context.ServiceRequests.FirstOrDefaultAsync(item => item.Id == input.ServiceRequestId && item.Status == "Open" && item.ArtisanId == null);
        if (request is null) return (false, "This request is no longer accepting offers.");
        if (await context.Offers.AnyAsync(offer => offer.ServiceRequestId == request.Id && offer.ArtisanId == artisan.Id))
            return (false, "You already sent an offer for this request.");

        context.Offers.Add(new Offer
        {
            ServiceRequestId = request.Id, ArtisanId = artisan.Id, Price = input.Price,
            Status = "Pending", CreatedAt = DateTime.UtcNow
        });
        AddNotification(request.CustomerId, "A new artisan offer is ready to review.");
        await context.SaveChangesAsync();
        return (true, "Offer sent.");
    }

    public async Task<(bool, string?)> AcceptOfferAsync(string customerUserId, int offerId)
    {
        var offer = await context.Offers.Include(item => item.ServiceRequest)
            .FirstOrDefaultAsync(item => item.Id == offerId && item.ServiceRequest.CustomerId == customerUserId);
        if (offer is null) return (false, "Offer not found.");
        if (offer.ServiceRequest.Status != "Open" || offer.Status != "Pending") return (false, "This request is no longer open.");

        var request = offer.ServiceRequest;
        request.ArtisanId = offer.ArtisanId;
        request.TotalPrice = offer.Price;
        request.Status = "Scheduled";
        offer.Status = "Accepted";
        if (!await context.Payments.AnyAsync(payment => payment.ServiceRequestId == request.Id))
        {
            const decimal commissionRate = 0.15m;
            context.Payments.Add(new Payment
            {
                ServiceRequestId = request.Id,
                Amount = offer.Price,
                CommissionRate = commissionRate,
                PlatformRevenue = Math.Round(offer.Price * commissionRate, 2),
                ArtisanEarnings = Math.Round(offer.Price * (1 - commissionRate), 2),
                PaymentMethod = PaymentMethod.Cash,
                Status = PaymentStatus.Pending,
                CreatedAt = DateTime.UtcNow
            });
        }
        var otherOffers = await context.Offers.Where(item => item.ServiceRequestId == request.Id && item.Id != offer.Id).ToListAsync();
        foreach (var otherOffer in otherOffers) otherOffer.Status = "Rejected";
        var artisanUserId = await context.Artisans.Where(item => item.Id == offer.ArtisanId).Select(item => item.UserId).FirstAsync();
        AddNotification(artisanUserId, $"Your offer for request #{request.Id} was accepted.");
        await context.SaveChangesAsync();
        return (true, "Offer accepted.");
    }

    public async Task<(bool, string?)> CancelRequestAsync(string customerUserId, int requestId)
    {
        var request = await context.ServiceRequests.FirstOrDefaultAsync(item => item.Id == requestId && item.CustomerId == customerUserId);
        if (request is null) return (false, "Request not found.");
        if (request.Status is not ("Open" or "Scheduled")) return (false, "This request can no longer be cancelled.");
        request.Status = "Cancelled";
        await context.SaveChangesAsync();
        return (true, "Request cancelled.");
    }

    public async Task<(bool, string?)> UpdateJobStatusAsync(string artisanUserId, int requestId, string status)
    {
        if (status is not ("InProgress" or "Completed")) return (false, "Unsupported job status.");
        var request = await context.ServiceRequests.Include(item => item.Artisan)
            .FirstOrDefaultAsync(item => item.Id == requestId && item.Artisan!.UserId == artisanUserId);
        if (request is null) return (false, "Assigned job not found.");
        if (status == "InProgress" && request.Status != "Scheduled") return (false, "Only scheduled jobs can be started.");
        if (status == "Completed" && request.Status != "InProgress") return (false, "Start the job before marking it complete.");
        request.Status = status;
        if (status == "Completed")
        {
            request.Artisan!.CompletedJobs++;
            AddNotification(request.CustomerId, $"Request #{request.Id} was marked complete. You can now leave a review.");
        }
        await context.SaveChangesAsync();
        return (true, "Job status updated.");
    }

    public async Task<(bool, string?)> CreateReviewAsync(string customerUserId, CreateReviewDto input)
    {
        if (new[] { input.Rating, input.Communication, input.Quality, input.Price, input.Punctuality }.Any(value => value is < 1 or > 5))
            return (false, "Ratings must be from 1 to 5.");
        var request = await context.ServiceRequests.Include(item => item.Artisan)
            .FirstOrDefaultAsync(item => item.Id == input.ServiceRequestId && item.CustomerId == customerUserId);
        if (request is null || request.Status != "Completed" || request.ArtisanId is null)
            return (false, "Only completed assigned jobs can be reviewed.");
        if (await context.Reviews.AnyAsync(review => review.ServiceRequestId == request.Id))
            return (false, "This request already has a review.");

        context.Reviews.Add(new Review
        {
            ServiceRequestId = request.Id, CustomerId = customerUserId, ArtisanId = request.ArtisanId,
            Rating = input.Rating, Communication = input.Communication, Quality = input.Quality,
            Price = input.Price, Punctuality = input.Punctuality, Comment = input.Comment?.Trim(), CreatedAt = DateTime.UtcNow
        });
        var ratings = await context.Reviews.Where(review => review.ArtisanId == request.ArtisanId).Select(review => (decimal)review.Rating).ToListAsync();
        request.Artisan.AvgRating = ratings.Count == 0 ? input.Rating : (ratings.Sum() + input.Rating) / (ratings.Count + 1);
        AddNotification(request.Artisan.UserId, $"A customer reviewed your work on request #{request.Id}.");
        await context.SaveChangesAsync();
        return (true, "Review saved.");
    }

    public async Task<(bool, string?)> CreateComplaintAsync(string customerUserId, CreateComplaintDto input)
    {
        if (string.IsNullOrWhiteSpace(input.Description) || input.IssueType is null)
            return (false, "Choose an issue type and describe the problem.");
        var requestExists = await context.ServiceRequests.AnyAsync(item => item.Id == input.ServiceRequestId && item.CustomerId == customerUserId);
        if (!requestExists) return (false, "Request not found.");
        context.Complaints.Add(new Complaint
        {
            ServiceRequestId = input.ServiceRequestId, CustomerId = customerUserId,
            Description = input.Description.Trim(), IssueType = input.IssueType, Status = ComplaintStatus.Open
        });
        await context.SaveChangesAsync();
        return (true, "Complaint sent to support.");
    }

    public async Task<(bool, string?)> UpdateProfileAsync(string userId, UpdateProfileDto profile)
    {
        if (string.IsNullOrWhiteSpace(profile.Name) || string.IsNullOrWhiteSpace(profile.Phone))
            return (false, "Name and phone are required.");
        var user = await context.Users.FirstOrDefaultAsync(item => item.Id == userId);
        if (user is null) return (false, "Account not found.");
        user.Name = profile.Name.Trim();
        user.Phone = profile.Phone.Trim();
        var artisan = await context.Artisans.FirstOrDefaultAsync(item => item.UserId == userId);
        if (artisan is not null) artisan.Bio = profile.Bio?.Trim();
        await context.SaveChangesAsync();
        return (true, "Profile updated.");
    }

    public async Task<(bool, string?)> SetAvailabilityAsync(string userId, bool isAvailable)
    {
        var artisan = await context.Artisans.FirstOrDefaultAsync(item => item.UserId == userId);
        if (artisan is null) return (false, "Artisan profile not found.");
        if (isAvailable && artisan.VerificationStatus != VerificationStatus.Approved)
            return (false, "Only approved artisans can accept jobs.");
        artisan.AvailabilityStatus = isAvailable ? AvailabilityStatus.Available : AvailabilityStatus.Offline;
        await context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool, string?, List<NotificationDto>?)> GetNotificationsAsync(string userId)
    {
        var notifications = await context.Notifications.AsNoTracking().Where(item => item.UserId == userId)
            .OrderByDescending(item => item.CreatedAt).ToListAsync();
        return (true, null, notifications.Select(item => new NotificationDto { Id = item.Id, Message = item.Message ?? string.Empty, IsRead = item.IsRead, CreatedAt = item.CreatedAt }).ToList());
    }

    public async Task<(bool, string?)> MarkNotificationReadAsync(string userId, string notificationId)
    {
        var notification = await context.Notifications.FirstOrDefaultAsync(item => item.Id == notificationId && item.UserId == userId);
        if (notification is null) return (false, "Notification not found.");
        notification.IsRead = true;
        await context.SaveChangesAsync();
        return (true, null);
    }

    private IQueryable<ServiceRequest> RequestQuery() => context.ServiceRequests.AsNoTracking()
        .Include(request => request.SubCategory)
        .Include(request => request.Address)!.ThenInclude(address => address!.Village)!.ThenInclude(village => village!.City)!.ThenInclude(city => city!.Governorate)
        .Include(request => request.Offers)
        .Include(request => request.Artisan)!.ThenInclude(artisan => artisan!.User);

    private static AddressDto MapAddress(Address address) => new()
    {
        Id = address.Id, Label = address.Label, Street = address.Street, Building = address.Building,
        Apartment = address.Apartment, Latitude = address.Latitude, Longitude = address.Longitude,
        VillageId = address.VillageId, VillageName = address.Village?.Name,
        CityName = address.Village?.City?.Name, GovernorateName = address.Village?.City?.Governorate?.Name,
        UserId = address.UserId, UserName = address.User?.Name
    };

    private static RequestSummaryDto MapRequest(ServiceRequest request) => new()
    {
        Id = request.Id, Description = request.Description, Status = request.Status, Urgency = request.Urgency,
        CreatedAt = request.CreatedAt, PreferredDate = request.PreferredSchedule.Date, PreferredTime = request.PreferredSchedule.Time,
        SubCategoryId = request.SubCategoryId, SubCategory = request.SubCategory?.Name ?? "Service",
        AddressId = request.AddressId, AddressLabel = request.Address?.Label ?? string.Empty,
        Area = string.Join(", ", new[] { request.Address?.Village?.Name, request.Address?.Village?.City?.Name, request.Address?.Village?.City?.Governorate?.Name }.Where(value => !string.IsNullOrWhiteSpace(value))),
        Notes = request.Notes, TotalPrice = request.TotalPrice, OfferCount = request.Offers?.Count ?? 0,
        ArtisanName = request.Artisan?.User?.Name
    };

    private void AddNotification(string userId, string message) => context.Notifications.Add(new Notification
    {
        Id = Guid.NewGuid().ToString(), UserId = userId, Message = message, CreatedAt = DateTime.UtcNow
    });
}
