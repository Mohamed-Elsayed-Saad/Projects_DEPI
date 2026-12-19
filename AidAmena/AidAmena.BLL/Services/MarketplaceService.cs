using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Enum;
using Microsoft.EntityFrameworkCore;

namespace AidAmena.BLL.Services;

public sealed class MarketplaceService(AidAmenaDbContext context) : IMarketplaceService
{
    public async Task<List<FavoriteArtisanDto>> GetFavoritesAsync(string userId) => await context.Favorites.AsNoTracking()
        .Where(item => item.UserId == userId && item.Artisan.VerificationStatus == VerificationStatus.Approved)
        .Include(item => item.Artisan).ThenInclude(artisan => artisan.User)
        .Include(item => item.Artisan).ThenInclude(artisan => artisan.ServedCities)
        .OrderByDescending(item => item.CreatedAt)
        .Select(item => new FavoriteArtisanDto
        {
            ArtisanId = item.ArtisanId,
            Name = item.Artisan.User.Name,
            Profession = item.Artisan.Profession,
            ProfileImageUrl = item.Artisan.User.ProfileImageUrl,
            Rating = item.Artisan.AvgRating,
            BasePrice = item.Artisan.BasePrice,
            CompletedJobs = item.Artisan.CompletedJobs,
            Availability = item.Artisan.AvailabilityStatus.ToString(),
            Cities = item.Artisan.ServedCities.Select(city => city.Name).ToList()
        }).ToListAsync();

    public async Task<(bool, string?)> AddFavoriteAsync(string userId, string artisanId)
    {
        if (!await context.Customers.AnyAsync(customer => customer.Id == userId)) return (false, "Customer account not found.");
        if (!await context.Artisans.AnyAsync(artisan => artisan.Id == artisanId && artisan.VerificationStatus == VerificationStatus.Approved)) return (false, "Artisan not found.");
        if (await context.Favorites.AnyAsync(item => item.UserId == userId && item.ArtisanId == artisanId)) return (true, "Already saved.");
        context.Favorites.Add(new Favorite { UserId = userId, ArtisanId = artisanId });
        await context.SaveChangesAsync();
        return (true, "Artisan added to favorites.");
    }

    public async Task<(bool, string?)> RemoveFavoriteAsync(string userId, string artisanId)
    {
        var favorite = await context.Favorites.FirstOrDefaultAsync(item => item.UserId == userId && item.ArtisanId == artisanId);
        if (favorite is null) return (false, "Favorite not found.");
        context.Favorites.Remove(favorite);
        await context.SaveChangesAsync();
        return (true, "Artisan removed from favorites.");
    }

    public async Task<(bool, string?, List<ChatMessageDto>?)> GetChatMessagesAsync(string userId, int requestId)
    {
        var request = await context.ServiceRequests.AsNoTracking().Include(item => item.Artisan)
            .FirstOrDefaultAsync(item => item.Id == requestId);
        if (request is null || (request.CustomerId != userId && request.Artisan?.UserId != userId))
            return (false, "Request not found.", null);
        var messages = await context.ChatMessages.AsNoTracking().Where(item => item.ServiceRequestId == requestId)
            .Include(item => item.Sender).OrderBy(item => item.SentAt).ToListAsync();
        return (true, null, messages.Select(item => new ChatMessageDto
        {
            Id = item.Id, SenderUserId = item.SenderUserId,
            SenderName = item.Sender.Name, Message = item.Message, SentAt = item.SentAt
        }).ToList());
    }

    public async Task<(bool, string?, ChatMessageDto?)> SendChatMessageAsync(string userId, int requestId, string messageText)
    {
        messageText = messageText?.Trim() ?? string.Empty;
        if (messageText.Length is 0 or > 2000) return (false, "Message must contain 1 to 2,000 characters.", null);
        var request = await context.ServiceRequests.Include(item => item.Artisan)
            .FirstOrDefaultAsync(item => item.Id == requestId);
        if (request is null || (request.CustomerId != userId && request.Artisan?.UserId != userId))
            return (false, "Request not found.", null);
        if (request.ArtisanId is null || request.Status is "Open" or "Cancelled")
            return (false, "Chat is available after an offer has been accepted.", null);
        var sender = await context.Users.AsNoTracking().FirstOrDefaultAsync(item => item.Id == userId);
        if (sender is null) return (false, "Account not found.", null);
        var message = new ChatMessage { ServiceRequestId = requestId, SenderUserId = userId, Message = messageText, SentAt = DateTime.UtcNow };
        context.ChatMessages.Add(message);
        await context.SaveChangesAsync();
        return (true, null, new ChatMessageDto { Id = message.Id, SenderUserId = userId, SenderName = sender.Name, Message = message.Message, SentAt = message.SentAt });
    }

    public async Task<(bool, string?)> UpdateArtisanLocationAsync(string userId, int requestId, double latitude, double longitude)
    {
        if (latitude is < -90 or > 90 || longitude is < -180 or > 180) return (false, "Location coordinates are invalid.");
        var request = await context.ServiceRequests.Include(item => item.Artisan)
            .FirstOrDefaultAsync(item => item.Id == requestId && item.Artisan != null && item.Artisan.UserId == userId);
        if (request is null) return (false, "Assigned job not found.");
        if (request.Status is not ("OnTheWay" or "Arrived")) return (false, "Location sharing is only available while travelling to the customer.");
        request.ArtisanLatitude = latitude;
        request.ArtisanLongitude = longitude;
        request.LocationUpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool, string?, List<AdditionalCostDto>?)> GetAdditionalCostsAsync(string userId, int requestId)
    {
        var request = await context.ServiceRequests.AsNoTracking().Include(item => item.Artisan)
            .FirstOrDefaultAsync(item => item.Id == requestId);
        if (request is null || (request.CustomerId != userId && request.Artisan?.UserId != userId)) return (false, "Request not found.", null);
        var costs = await context.AdditionalCosts.AsNoTracking().Where(item => item.ServiceRequestId == requestId)
            .OrderByDescending(item => item.CreatedAt).Select(item => new AdditionalCostDto
            {
                Id = item.ID, Amount = item.Cost, Reason = item.Reason, Status = item.Status, CreatedAt = item.CreatedAt
            }).ToListAsync();
        return (true, null, costs);
    }

    public async Task<(bool, string?)> RequestAdditionalCostAsync(string artisanUserId, int requestId, CreateAdditionalCostDto input)
    {
        if (input.Amount is < 1 or > 1000000 || string.IsNullOrWhiteSpace(input.Reason) || input.Reason.Length > 500)
            return (false, "Enter a valid additional amount and explain why it is needed.");
        var request = await context.ServiceRequests.Include(item => item.Artisan).Include(item => item.Payment)
            .FirstOrDefaultAsync(item => item.Id == requestId && item.Artisan != null && item.Artisan.UserId == artisanUserId);
        if (request is null) return (false, "Assigned job not found.");
        if (request.Status != "InProgress") return (false, "Additional costs can only be requested while work is in progress.");
        if (request.Payment is not null && request.Payment.Status != PaymentStatus.Pending)
            return (false, "The payment has already been processed, so the job total can no longer be changed.");
        context.AdditionalCosts.Add(new AdditionalCost { ServiceRequestId = requestId, Cost = input.Amount, Reason = input.Reason.Trim(), Status = "Pending" });
        AddNotification(request.CustomerId, $"The artisan requested an additional EGP {input.Amount} for request #{request.Id}. Review it before work continues.");
        await context.SaveChangesAsync();
        return (true, "Additional cost sent to the customer for approval.");
    }

    public async Task<(bool, string?)> DecideAdditionalCostAsync(string customerUserId, int costId, AdditionalCostDecisionDto input)
    {
        var cost = await context.AdditionalCosts.Include(item => item.ServiceRequest)
            .FirstOrDefaultAsync(item => item.ID == costId && item.ServiceRequest.CustomerId == customerUserId);
        if (cost is null) return (false, "Additional cost request not found.");
        if (cost.Status != "Pending") return (false, "This additional cost has already been decided.");
        var payment = await context.Payments.FirstOrDefaultAsync(item => item.ServiceRequestId == cost.ServiceRequestId);
        if (input.Approved && payment is not null && payment.Status != PaymentStatus.Pending)
            return (false, "The payment has already been processed, so this extra cost cannot be added.");
        cost.Status = input.Approved ? "Approved" : "Rejected";
        cost.CustomerNote = input.Note?.Trim();
        cost.ResolvedAt = DateTime.UtcNow;
        if (input.Approved)
        {
            var request = cost.ServiceRequest;
            var acceptedOfferPrice = await context.Offers.AsNoTracking()
                .Where(offer => offer.ServiceRequestId == request.Id && offer.Status == "Accepted")
                .Select(offer => (decimal?)offer.Price).FirstOrDefaultAsync();
            var previouslyApprovedCosts = await context.AdditionalCosts.AsNoTracking()
                .Where(item => item.ServiceRequestId == request.Id && item.ID != cost.ID && item.Status == "Approved")
                .SumAsync(item => (decimal?)item.Cost) ?? 0m;
            var basePrice = acceptedOfferPrice ?? Math.Max(0m, request.TotalPrice - previouslyApprovedCosts);
            request.TotalPrice = basePrice + previouslyApprovedCosts + cost.Cost;

            var setting = await context.PlatformSettings.AsNoTracking().FirstOrDefaultAsync(item => item.Key == "CommissionRate");
            var rate = decimal.TryParse(setting?.Value, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var configured) ? Math.Clamp(configured, 0m, 0.5m) : 0.15m;
            if (payment is null)
            {
                payment = new Payment { ServiceRequestId = request.Id, PaymentMethod = PaymentMethod.Cash, Status = PaymentStatus.Pending };
                context.Payments.Add(payment);
            }
            payment.Amount = request.TotalPrice;
            payment.PlatformRevenue = Math.Round(payment.Amount * rate, 2);
            payment.CommissionRate = rate;
            payment.ArtisanEarnings = payment.Amount - payment.PlatformRevenue;
        }
        var artisanUserId = await context.Artisans.Where(item => item.Id == cost.ServiceRequest.ArtisanId).Select(item => item.UserId).FirstOrDefaultAsync();
        if (!string.IsNullOrWhiteSpace(artisanUserId)) AddNotification(artisanUserId, $"The customer {(input.Approved ? "approved" : "declined")} the additional cost for request #{cost.ServiceRequestId}.");
        await context.SaveChangesAsync();
        return (true, input.Approved ? "Additional cost approved." : "Additional cost declined.");
    }

    public async Task<(bool, string?, object?)> GetArtisanEarningsAsync(string userId)
    {
        var artisan = await context.Artisans.AsNoTracking().FirstOrDefaultAsync(item => item.UserId == userId);
        if (artisan is null) return (false, "Artisan profile not found.", null);
        var payments = await context.Payments.AsNoTracking().Where(payment => payment.ServiceRequest.ArtisanId == artisan.Id)
            .OrderByDescending(payment => payment.CreatedAt).Select(payment => new { payment.ID, payment.Amount, payment.ArtisanEarnings, Status = payment.Status.ToString(), Method = payment.PaymentMethod.ToString(), payment.CreatedAt, payment.ServiceRequestId }).ToListAsync();
        var payouts = await context.PayoutRequests.AsNoTracking().Where(item => item.ArtisanId == artisan.Id)
            .OrderByDescending(item => item.CreatedAt).Select(item => new { item.Id, item.Amount, item.Method, item.Status, item.CreatedAt, item.AdminNote }).ToListAsync();
        var reservedPayouts = payouts.Where(item => item.Status == "Pending").Sum(item => item.Amount);
        return (true, null, new
        {
            balance = Math.Max(0m, artisan.Balance - reservedPayouts),
            totalEarned = payments.Where(item => item.Status == PaymentStatus.Success.ToString()).Sum(item => item.ArtisanEarnings),
            pendingAmount = payments.Where(item => item.Status == PaymentStatus.Pending.ToString()).Sum(item => item.ArtisanEarnings),
            commissionPaid = payments.Where(item => item.Status == PaymentStatus.Success.ToString()).Sum(item => item.Amount - item.ArtisanEarnings),
            payments,
            payouts
        });
    }

    public async Task<(bool, string?)> RequestPayoutAsync(string userId, RequestPayoutDto input)
    {
        var method = input.Method?.Trim();
        if (input.Amount <= 0 || method is null || !new[] { "InstaPay", "Fawry", "Vodafone Cash" }.Contains(method, StringComparer.OrdinalIgnoreCase) || string.IsNullOrWhiteSpace(input.AccountDetails) || input.AccountDetails.Length > 300)
            return (false, "Enter a valid amount, payout method, and account details.");
        if (method.Equals("Vodafone Cash", StringComparison.OrdinalIgnoreCase) && !System.Text.RegularExpressions.Regex.IsMatch(input.AccountDetails.Trim(), @"^(?:\+?20)?1[0125]\d{8}$|^01[0125]\d{8}$"))
            return (false, "Enter a valid Egyptian mobile number for Vodafone Cash.");
        if (method.Equals("Fawry", StringComparison.OrdinalIgnoreCase) && !System.Text.RegularExpressions.Regex.IsMatch(input.AccountDetails.Trim(), @"^(?:\+?20)?1[0125]\d{8}$|^01[0125]\d{8}$"))
            return (false, "Enter the Egyptian mobile number registered with Fawry.");
        var artisan = await context.Artisans.FirstOrDefaultAsync(item => item.UserId == userId);
        if (artisan is null) return (false, "Artisan profile not found.");
        var reserved = await context.PayoutRequests.Where(item => item.ArtisanId == artisan.Id && item.Status == "Pending").SumAsync(item => (decimal?)item.Amount) ?? 0m;
        if (input.Amount > artisan.Balance - reserved) return (false, "Requested amount exceeds your available balance.");
        context.PayoutRequests.Add(new PayoutRequest { ArtisanId = artisan.Id, Amount = input.Amount, Method = method, AccountDetails = input.AccountDetails.Trim() });
        await context.SaveChangesAsync();
        return (true, "Payout request submitted for admin review.");
    }

    public async Task<(bool, string?)> ProcessPayoutAsync(int payoutId, bool approved, string? note)
    {
        var payout = await context.PayoutRequests.Include(item => item.Artisan).FirstOrDefaultAsync(item => item.Id == payoutId);
        if (payout is null) return (false, "Payout request not found.");
        if (payout.Status != "Pending") return (false, "Payout request was already processed.");
        if (approved)
        {
            var reserved = await context.PayoutRequests.Where(item => item.ArtisanId == payout.ArtisanId && item.Status == "Pending" && item.Id != payout.Id).SumAsync(item => (decimal?)item.Amount) ?? 0m;
            if (payout.Amount > payout.Artisan.Balance - reserved) return (false, "Artisan balance no longer covers this payout.");
            payout.Artisan.Balance -= payout.Amount;
            payout.Status = "Paid";
        }
        else payout.Status = "Rejected";
        payout.AdminNote = note?.Trim();
        payout.ProcessedAt = DateTime.UtcNow;
        AddNotification(payout.Artisan.UserId, $"Your EGP {payout.Amount} payout request was {payout.Status.ToLowerInvariant()}.");
        await context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool, string?)> AddRequestImageAsync(string customerUserId, int requestId, string imageUrl)
    {
        var request = await context.ServiceRequests.FirstOrDefaultAsync(item => item.Id == requestId && item.CustomerId == customerUserId);
        if (request is null) return (false, "Request not found.");
        if (request.Status != "Open") return (false, "Request photos can only be added before an offer is accepted.");
        if (request.Images.Count >= 5) return (false, "A request can have up to five photos.");
        request.Images.Add(imageUrl);
        await context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool, string?)> AddArtisanJobPhotoAsync(string artisanUserId, int requestId, string stage, string imageUrl)
    {
        var request = await context.ServiceRequests.Include(item => item.Artisan)
            .FirstOrDefaultAsync(item => item.Id == requestId && item.Artisan != null && item.Artisan.UserId == artisanUserId);
        if (request is null) return (false, "Assigned job not found.");
        var before = string.Equals(stage, "before", StringComparison.OrdinalIgnoreCase);
        var after = string.Equals(stage, "after", StringComparison.OrdinalIgnoreCase);
        if (!before && !after) return (false, "Photo stage must be before or after.");
        if (before && request.Status is not ("Scheduled" or "OnTheWay" or "Arrived" or "InProgress")) return (false, "Before photos are not available for this job status.");
        if (after && request.Status is not ("InProgress" or "Completed")) return (false, "After photos are only available during or after the job.");
        var photos = before ? request.BeforePhotos : request.AfterPhotos;
        if (photos.Count >= 10) return (false, "A job stage can have up to ten photos.");
        photos.Add(imageUrl);
        await context.SaveChangesAsync();
        return (true, null);
    }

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
        var customer = await context.Customers.FirstOrDefaultAsync(item => item.Id == userId);
        if (customer is null)
            return (false, "Customer profile not found.");
        if (!await context.Villages.AnyAsync(village => village.Id == request.VillageId))
            return (false, "Selected area was not found.");

        var label = request.Label.Trim();
        var street = request.Street.Trim();
        var existingAddress = await context.Addresses.FirstOrDefaultAsync(address => address.UserId == userId
            && address.VillageId == request.VillageId && address.Label == label && address.Street == street);
        if (existingAddress is not null)
        {
            customer.HomeVillageId ??= request.VillageId;
            await context.SaveChangesAsync();
            return (true, "Address already saved.");
        }

        context.Addresses.Add(new Address
        {
            Label = label, Street = street,
            Building = request.Building?.Trim(), Apartment = request.Apartment?.Trim(),
            VillageId = request.VillageId, UserId = userId
        });
        customer.HomeVillageId ??= request.VillageId;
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

    public async Task<RequestFormOptionsDto> GetRequestFormOptionsAsync(string userId, string? artisanId = null)
    {
        var customer = await context.Customers.FirstOrDefaultAsync(item => item.Id == userId);
        var homeVillageId = customer?.HomeVillageId;
        var addresses = await GetAddressesAsync(userId);
        var savedAddresses = addresses.Item3 ?? new List<AddressDto>();
        // Older accounts may have a saved address but no HomeVillageId. Use their
        // home-labeled address (or first saved address) as the default location.
        homeVillageId ??= savedAddresses.FirstOrDefault(address =>
            string.Equals(address.Label, "Home", StringComparison.OrdinalIgnoreCase))?.VillageId
            ?? savedAddresses.FirstOrDefault()?.VillageId;
        if (customer is not null && customer.HomeVillageId is null && homeVillageId.HasValue)
            customer.HomeVillageId = homeVillageId.Value;
        if (homeVillageId.HasValue && !(addresses.Item3 ?? new List<AddressDto>()).Any(address => address.VillageId == homeVillageId.Value))
        {
            context.Addresses.Add(new Address { Label = "Home", Street = "Home address", VillageId = homeVillageId.Value, UserId = userId });
            if (customer is not null) customer.HomeVillageId ??= homeVillageId.Value;
            await context.SaveChangesAsync();
            addresses = await GetAddressesAsync(userId);
        }
        else if (context.ChangeTracker.HasChanges())
        {
            await context.SaveChangesAsync();
        }
        var orderedAddresses = (addresses.Item3 ?? new List<AddressDto>())
            .OrderByDescending(address => homeVillageId.HasValue && address.VillageId == homeVillageId.Value).ToList();
        var services = await context.SubCategories.AsNoTracking().Include(item => item.Category).OrderBy(item => item.Name)
            .Select(item => new ServiceOptionDto { Id = item.Id, Name = item.Name, CategoryName = item.Category!.Name }).ToListAsync();
        var selectedArtisan = string.IsNullOrWhiteSpace(artisanId) ? null : await context.Artisans.AsNoTracking()
            .Where(artisan => artisan.Id == artisanId && artisan.VerificationStatus == VerificationStatus.Approved)
            .Select(artisan => new ArtisanPricingOptionDto
            {
                Id = artisan.Id, Name = artisan.User.Name, Profession = artisan.Profession, BasePrice = artisan.BasePrice,
                ServiceIds = artisan.SubCategories.Select(service => service.Id).ToList(),
                CityIds = artisan.ServedCities.Select(city => city.Id).ToList()
            })
            .FirstOrDefaultAsync();
        if (selectedArtisan is not null && selectedArtisan.ServiceIds.Count == 0)
            selectedArtisan.ServiceIds = services.Where(service => TradeServiceMatcher.Matches(selectedArtisan.Profession, service.Name, service.CategoryName))
                .Select(service => service.Id).ToList();

        return new RequestFormOptionsDto
        {
            Services = services,
            Addresses = orderedAddresses,
            SelectedArtisan = selectedArtisan,
            HomeVillageId = homeVillageId,
            Villages = await context.Villages.AsNoTracking().Include(village => village.City)!.ThenInclude(city => city!.Governorate)
                .OrderBy(village => village.Name)
                .Select(village => new LocationOptionDto { Id = village.Id, Name = village.Name, NameAr = village.NameAr, CityId = village.CityId, GovernorateId = village.City!.GovernorateId, City = village.City!.Name, CityAr = village.City.NameAr, Governorate = village.City.Governorate!.Name, GovernorateAr = village.City.Governorate.NameAr })
                .ToListAsync()
        };
    }

    public async Task<(bool, string?, RequestSummaryDto?)> CreateRequestAsync(string userId, CreateRequestDto input)
    {
        var title = input.Title?.Trim() ?? string.Empty;
        var description = input.Description?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(description))
            return (false, "Add a title or describe the issue.", null);
        if (title.Length > 120)
            return (false, "Keep the request title within 120 characters.", null);
        if (string.IsNullOrWhiteSpace(description)) description = title;
        var storedDescription = string.IsNullOrWhiteSpace(title) ? description : $"{title}\n{description}";
        if (storedDescription.Length > 1000)
            return (false, "Keep the title and issue details within 1,000 characters.", null);
        if (input.CustomerBudget is < 0 or > 10000000m)
            return (false, "Enter a valid customer budget.", null);
        var todayInEgypt = GetTodayInEgypt();
        if (input.PreferredDate == default || input.PreferredDate < todayInEgypt)
            return (false, "Choose today or a later date.", null);
        if (!await context.Customers.AnyAsync(customer => customer.Id == userId))
            return (false, "Customer profile not found.", null);
        var requestedService = await context.SubCategories.AsNoTracking().Where(category => category.Id == input.SubCategoryId)
            .Select(category => new { category.Name, CategoryName = category.Category!.Name }).FirstOrDefaultAsync();
        if (requestedService is null)
            return (false, "Selected service was not found.", null);
        var requestLocation = await context.Addresses.Where(address => address.Id == input.AddressId && address.UserId == userId)
            .Select(address => new { CityId = (int?)address.Village!.CityId, GovernorateId = (int?)address.Village.City!.GovernorateId })
            .FirstOrDefaultAsync();
        if (requestLocation?.CityId is null || requestLocation.GovernorateId is null)
            return (false, "Choose one of your saved addresses.", null);

        if (!string.IsNullOrWhiteSpace(input.ArtisanId))
        {
            var selectedArtisan = await context.Artisans.AsNoTracking().Include(artisan => artisan.SubCategories).ThenInclude(service => service.Category)
                .Include(artisan => artisan.ServedCities).FirstOrDefaultAsync(artisan => artisan.Id == input.ArtisanId && artisan.VerificationStatus == VerificationStatus.Approved);
            var selectedService = await context.SubCategories.AsNoTracking().Include(service => service.Category).FirstOrDefaultAsync(service => service.Id == input.SubCategoryId);
            var serviceMatches = selectedArtisan is not null && (selectedArtisan.SubCategories.Count > 0
                ? selectedArtisan.SubCategories.Any(service => service.Id == input.SubCategoryId)
                : selectedService is not null && TradeServiceMatcher.Matches(selectedArtisan.Profession, selectedService.Name, selectedService.Category?.Name));
            if (!serviceMatches || selectedArtisan is null || selectedArtisan.ServedCities.All(city => city.Id != requestLocation.CityId.Value))
                return (false, "This artisan does not serve the selected service in your address area.", null);
        }

        var request = new ServiceRequest
        {
            Description = storedDescription,
            SubCategoryId = input.SubCategoryId,
            AddressId = input.AddressId,
            CustomerId = userId,
            ArtisanId = string.IsNullOrWhiteSpace(input.ArtisanId) ? null : input.ArtisanId,
            Urgency = string.IsNullOrWhiteSpace(input.Urgency) ? "Flexible" : input.Urgency.Trim(),
            Status = "Open",
            Notes = input.Notes?.Trim(),
            CustomerBudget = input.CustomerBudget,
            PreferredSchedule = new PreferredSchedule { Date = input.PreferredDate, Time = input.PreferredTime },
            CreatedAt = DateTime.UtcNow
        };
        await using var transaction = await context.Database.BeginTransactionAsync();
        context.ServiceRequests.Add(request);
        await context.SaveChangesAsync();
        context.ServiceRequestStatusHistory.Add(new ServiceRequestStatusHistory { ServiceRequestId = request.Id, ActorUserId = userId, Status = request.Status, Note = "Request created" });

        var candidateArtisans = await context.Artisans.AsNoTracking()
            .Where(artisan => artisan.VerificationStatus == VerificationStatus.Approved
                && (string.IsNullOrWhiteSpace(input.ArtisanId) || artisan.Id == input.ArtisanId)
                && artisan.ServedCities.Any(city => city.GovernorateId == requestLocation.GovernorateId.Value))
            .Select(artisan => artisan.UserId).Distinct().ToListAsync();
        foreach (var artisanUserId in candidateArtisans)
            AddNotification(artisanUserId, "A new service request is available in your governorate.");

        await context.SaveChangesAsync();
        await transaction.CommitAsync();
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
            ArtisanProfileImageUrl = offer.Artisan?.User?.ProfileImageUrl,
            ArtisanProfession = offer.Artisan?.Profession,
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
        var governorateIds = await context.Artisans.Where(item => item.Id == artisan.Id)
            .SelectMany(item => item.ServedCities.Select(city => city.GovernorateId)).Distinct().ToListAsync();
        if (governorateIds.Count == 0)
            return (true, "No service area is selected on your profile. Add at least one city before browsing requests.", new List<RequestSummaryDto>());
        var requests = await RequestQuery().Where(request => request.Status == "Open" && request.ArtisanId == null
                && governorateIds.Contains(request.Address!.Village!.City!.GovernorateId))
            .OrderByDescending(request => request.CreatedAt).ToListAsync();
        var mapped = requests.Select(request =>
        {
            var dto = MapRequest(request);
            dto.ArtisanOfferStatus = request.Offers.FirstOrDefault(offer => offer.ArtisanId == artisan.Id)?.Status;
            return dto;
        }).ToList();
        return (true, mapped.Count == 0 ? "No open requests are available in your governorates yet." : null, mapped);
    }

    public async Task<(bool, string?, List<RequestSummaryDto>?)> GetArtisanJobsAsync(string artisanUserId)
    {
        var artisan = await context.Artisans.AsNoTracking().FirstOrDefaultAsync(item => item.UserId == artisanUserId);
        if (artisan is null) return (false, "Artisan profile not found.", null);
        if (artisan.VerificationStatus != VerificationStatus.Approved)
            return (false, "Your artisan profile must be approved before receiving jobs.", new List<RequestSummaryDto>());
        var requests = await RequestQuery().Where(request => request.ArtisanId == artisan.Id ||
                request.Offers.Any(offer => offer.ArtisanId == artisan.Id && offer.Status == "Pending"))
            .OrderByDescending(request => request.CreatedAt).ToListAsync();
        var mapped = requests.Select(request =>
        {
            var dto = MapRequest(request);
            dto.ArtisanOfferStatus = request.Offers.FirstOrDefault(offer => offer.ArtisanId == artisan.Id)?.Status;
            return dto;
        }).ToList();
        return (true, null, mapped);
    }

    public async Task<(bool, string?, RequestSummaryDto?)> GetArtisanJobAsync(string artisanUserId, int requestId)
    {
        var request = await RequestQuery().FirstOrDefaultAsync(item => item.Id == requestId &&
            item.Artisan != null && item.Artisan.VerificationStatus == VerificationStatus.Approved &&
            (item.Artisan.UserId == artisanUserId || item.Offers.Any(offer => offer.Artisan.UserId == artisanUserId && offer.Status == "Pending")));
        return request is null
            ? (false, "Assigned job not found.", null)
            : (true, null, MapRequest(request));
    }

    public async Task<(bool, string?)> CreateOfferAsync(string artisanUserId, CreateOfferDto input)
    {
        if (input.Price <= 0) return (false, "Offer price must be greater than zero.");
        var artisan = await context.Artisans.Include(item => item.SubCategories).ThenInclude(service => service.Category)
            .Include(item => item.ServedCities).FirstOrDefaultAsync(item => item.UserId == artisanUserId);
        if (artisan is null) return (false, "Artisan profile not found.");
        if (artisan.VerificationStatus != VerificationStatus.Approved) return (false, "Your artisan profile is awaiting approval.");
        var request = await context.ServiceRequests.Include(item => item.SubCategory).ThenInclude(service => service!.Category)
            .Include(item => item.Address).ThenInclude(address => address!.Village)
            .FirstOrDefaultAsync(item => item.Id == input.ServiceRequestId && item.Status == "Open"
                && (item.ArtisanId == null || item.ArtisanId == artisan.Id));
        if (request is null) return (false, "This request is no longer accepting offers.");
        var hasConfiguredServices = artisan.SubCategories.Count > 0;
        var canServeRequest = hasConfiguredServices
            ? artisan.SubCategories.Any(category => category.Id == request.SubCategoryId)
            : TradeServiceMatcher.Matches(artisan.Profession, request.SubCategory.Name, request.SubCategory.Category?.Name);
        canServeRequest = canServeRequest && artisan.ServedCities.Any(city => city.Id == request.Address!.Village!.CityId);
        if (!canServeRequest) return (false, "This request is outside your approved services or service area.");
        if (await context.Offers.AnyAsync(offer => offer.ServiceRequestId == request.Id && offer.ArtisanId == artisan.Id && offer.Status == "Pending"))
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

    public async Task<(bool, string?)> DeclineAssignedRequestAsync(string artisanUserId, int requestId)
    {
        var artisan = await context.Artisans.FirstOrDefaultAsync(item => item.UserId == artisanUserId);
        if (artisan is null) return (false, "Artisan profile not found.");
        if (artisan.VerificationStatus != VerificationStatus.Approved) return (false, "Your artisan profile is awaiting approval.");
        var request = await context.ServiceRequests.Include(item => item.Offers)
            .FirstOrDefaultAsync(item => item.Id == requestId && item.Status == "Open" &&
                (item.ArtisanId == artisan.Id || item.Offers.Any(offer => offer.ArtisanId == artisan.Id && offer.Status == "Pending")));
        if (request is null) return (false, "This request is no longer assigned to you or is no longer open.");
        var pendingOffer = request.Offers.FirstOrDefault(offer => offer.ArtisanId == artisan.Id && offer.Status == "Pending");
        if (pendingOffer is not null) pendingOffer.Status = "Rejected";
        if (request.ArtisanId == artisan.Id) request.ArtisanId = null;
        AddNotification(request.CustomerId, $"The artisan withdrew their offer for request #{request.Id}. Your request remains available to other approved artisans.");
        await context.SaveChangesAsync();
        return (true, "Request declined and returned to the available marketplace.");
    }

    public async Task<(bool, string?)> AcceptOfferAsync(string customerUserId, int offerId)
    {
        var offer = await context.Offers.Include(item => item.ServiceRequest)
            .FirstOrDefaultAsync(item => item.Id == offerId && item.ServiceRequest.CustomerId == customerUserId);
        if (offer is null) return (false, "Offer not found.");
        if (offer.ServiceRequest.Status != "Open" || offer.Status != "Pending") return (false, "This request is no longer open.");

        var commissionSetting = await context.PlatformSettings.AsNoTracking().FirstOrDefaultAsync(item => item.Key == "CommissionRate");
        var commissionRate = decimal.TryParse(commissionSetting?.Value, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var configuredRate)
            ? Math.Clamp(configuredRate, 0m, 0.5m)
            : 0.15m;

        var request = offer.ServiceRequest;
        request.ArtisanId = offer.ArtisanId;
        request.TotalPrice = offer.Price;
        request.Status = "Scheduled";
        offer.Status = "Accepted";
        if (!await context.Payments.AnyAsync(payment => payment.ServiceRequestId == request.Id))
        {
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
        context.ServiceRequestStatusHistory.Add(new ServiceRequestStatusHistory { ServiceRequestId = request.Id, ActorUserId = customerUserId, Status = request.Status, Note = "Offer accepted" });
        await context.SaveChangesAsync();
        return (true, "Offer accepted.");
    }

    public async Task<(bool, string?)> CancelRequestAsync(string customerUserId, int requestId)
    {
        var request = await context.ServiceRequests.FirstOrDefaultAsync(item => item.Id == requestId && item.CustomerId == customerUserId);
        if (request is null) return (false, "Request not found.");
        if (request.Status is not ("Open" or "Scheduled")) return (false, "This request can no longer be cancelled.");
        request.Status = "Cancelled";
        context.ServiceRequestStatusHistory.Add(new ServiceRequestStatusHistory { ServiceRequestId = request.Id, ActorUserId = customerUserId, Status = request.Status, Note = "Cancelled by customer" });
        await context.SaveChangesAsync();
        return (true, "Request cancelled.");
    }

    public async Task<(bool, string?)> UpdateJobStatusAsync(string artisanUserId, int requestId, string status)
    {
        if (status is not ("OnTheWay" or "Arrived" or "InProgress" or "Completed")) return (false, "Unsupported job status.");
        var request = await context.ServiceRequests.Include(item => item.Artisan)
            .FirstOrDefaultAsync(item => item.Id == requestId && item.Artisan!.UserId == artisanUserId && item.Artisan.VerificationStatus == VerificationStatus.Approved);
        if (request is null) return (false, "Assigned job not found.");
        if (status == "OnTheWay" && request.Status != "Scheduled") return (false, "Only scheduled jobs can start travel.");
        if (status == "Arrived" && request.Status != "OnTheWay") return (false, "Mark the job on the way before arrival.");
        if (status == "InProgress" && request.Status is not ("OnTheWay" or "Arrived")) return (false, "Start travelling before starting the job.");
        if (status == "Completed" && request.Status != "InProgress") return (false, "Start the job before marking it complete.");
        if (status == "Completed" && (request.BeforePhotos.Count == 0 || request.AfterPhotos.Count == 0))
            return (false, "Upload at least one before photo and one after photo before completing the job.");
        request.Status = status;
        request.ArtisanLatitude = null;
        request.ArtisanLongitude = null;
        request.LocationUpdatedAt = null;
        context.ServiceRequestStatusHistory.Add(new ServiceRequestStatusHistory { ServiceRequestId = request.Id, ActorUserId = artisanUserId, Status = status });
        if (status == "Completed")
        {
            request.Artisan!.CompletedJobs++;
            AddNotification(request.CustomerId, $"Request #{request.Id} was marked complete. Review the payment and leave a review.");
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
        if (artisan is not null)
        {
            artisan.Bio = profile.Bio?.Trim();
            if (profile.Profession is not null)
            {
                if (string.IsNullOrWhiteSpace(profile.Profession) || profile.Profession.Trim().Length > 100)
                    return (false, "Enter a trade name up to 100 characters.");
                artisan.Profession = profile.Profession.Trim();
            }
            if (profile.ExperienceYears is < 0 or > 60)
                return (false, "Experience must be between 0 and 60 years.");
            if (profile.ExperienceYears.HasValue) artisan.ExperienceYears = profile.ExperienceYears.Value;
            if (profile.BasePrice is < 0)
                return (false, "Base price cannot be negative.");
            if (profile.BasePrice.HasValue) artisan.BasePrice = profile.BasePrice.Value;
        }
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
        return (true, null, notifications.Select(item => new NotificationDto
        {
            Id = item.Id,
            Message = item.Message ?? string.Empty,
            ActionUrl = GetCompletedRequestPaymentUrl(item.Message),
            IsRead = item.IsRead,
            CreatedAt = item.CreatedAt
        }).ToList());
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
        .Include(request => request.Payment)
        .Include(request => request.StatusHistory)
        .Include(request => request.Customer)!.ThenInclude(customer => customer!.User)
        .Include(request => request.Artisan)!.ThenInclude(artisan => artisan!.User);

    private static AddressDto MapAddress(Address address) => new()
    {
        Id = address.Id, Label = address.Label, Street = address.Street, Building = address.Building,
        Apartment = address.Apartment, Latitude = address.Latitude, Longitude = address.Longitude,
        VillageId = address.VillageId, CityId = address.Village?.CityId ?? 0, VillageName = address.Village?.Name, VillageNameAr = address.Village?.NameAr,
        CityName = address.Village?.City?.Name, CityNameAr = address.Village?.City?.NameAr, GovernorateName = address.Village?.City?.Governorate?.Name, GovernorateNameAr = address.Village?.City?.Governorate?.NameAr,
        UserId = address.UserId, UserName = address.User?.Name
    };

    private static RequestSummaryDto MapRequest(ServiceRequest request) => new()
    {
        Id = request.Id,
        Title = GetRequestTitle(request),
        Description = GetRequestDescription(request),
        Status = request.Status, Urgency = request.Urgency,
        CreatedAt = request.CreatedAt, PreferredDate = request.PreferredSchedule.Date, PreferredTime = request.PreferredSchedule.Time,
        SubCategoryId = request.SubCategoryId, SubCategory = request.SubCategory?.Name ?? "Service",
        AddressId = request.AddressId, AddressLabel = request.Address?.Label ?? string.Empty,
        Area = string.Join(", ", new[] { request.Address?.Village?.Name, request.Address?.Village?.City?.Name, request.Address?.Village?.City?.Governorate?.Name }.Where(value => !string.IsNullOrWhiteSpace(value))),
        Notes = request.Notes, TotalPrice = request.TotalPrice,
        CustomerBudget = request.CustomerBudget,
        AcceptedOfferPrice = request.Offers?.FirstOrDefault(offer => offer.Status == "Accepted")?.Price ?? request.TotalPrice,
        CommissionRate = request.Payment?.CommissionRate ?? 0m,
        PlatformCommission = request.Payment?.PlatformRevenue ?? 0m,
        ArtisanEarnings = request.Payment?.ArtisanEarnings ?? 0m,
        PaymentMethod = request.Payment?.PaymentMethod.ToString(),
        PaymentStatus = request.Payment?.Status.ToString(),
        OfferCount = request.Offers?.Count ?? 0,
        ArtisanName = request.Artisan?.User?.Name,
        ArtisanProfileImageUrl = request.Artisan?.User?.ProfileImageUrl,
        ArtisanProfession = request.Artisan?.Profession,
        CustomerName = request.Customer?.User?.Name,
        CustomerProfileImageUrl = request.Customer?.User?.ProfileImageUrl,
        Images = request.Images.ToList(), BeforePhotos = request.BeforePhotos.ToList(), AfterPhotos = request.AfterPhotos.ToList()
        , ArtisanLatitude = request.ArtisanLatitude, ArtisanLongitude = request.ArtisanLongitude,
        LocationUpdatedAt = request.LocationUpdatedAt,
        StatusHistory = request.StatusHistory.OrderBy(eventItem => eventItem.CreatedAt).Select(eventItem => new RequestStatusEventDto { Status = eventItem.Status, CreatedAt = eventItem.CreatedAt, Note = eventItem.Note }).ToList()
    };

    private static string GetRequestTitle(ServiceRequest request)
    {
        var separator = request.Description.IndexOf('\n');
        return separator > 0 ? request.Description[..separator] : request.SubCategory?.Name ?? "Service";
    }

    private static string GetRequestDescription(ServiceRequest request)
    {
        var separator = request.Description.IndexOf('\n');
        return separator >= 0 ? request.Description[(separator + 1)..] : request.Description;
    }

    private void AddNotification(string userId, string message) => context.Notifications.Add(new Notification
    {
        Id = Guid.NewGuid().ToString(), UserId = userId, Message = message, CreatedAt = DateTime.UtcNow
    });

    private static string? GetCompletedRequestPaymentUrl(string? message)
    {
        const string marker = "Request #";
        if (string.IsNullOrWhiteSpace(message) || !message.Contains("was marked complete", StringComparison.OrdinalIgnoreCase))
            return null;
        var markerIndex = message.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (markerIndex < 0) return null;
        var digits = new string(message[(markerIndex + marker.Length)..].TakeWhile(char.IsDigit).ToArray());
        return int.TryParse(digits, out var requestId) && requestId > 0
            ? $"/Customer/Payment?id={requestId}"
            : null;
    }

    private static DateOnly GetTodayInEgypt()
    {
        try
        {
            var timeZoneId = OperatingSystem.IsWindows() ? "Egypt Standard Time" : "Africa/Cairo";
            var egyptNow = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, TimeZoneInfo.FindSystemTimeZoneById(timeZoneId));
            return DateOnly.FromDateTime(egyptNow.DateTime);
        }
        catch (TimeZoneNotFoundException)
        {
            return DateOnly.FromDateTime(DateTime.Today);
        }
        catch (InvalidTimeZoneException)
        {
            return DateOnly.FromDateTime(DateTime.Today);
        }
    }
}
