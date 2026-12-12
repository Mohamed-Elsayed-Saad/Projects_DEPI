using AidAmena.BLL.DTOs;

namespace AidAmena.BLL.Interfaces;

public interface IMarketplaceService
{
    Task<(bool Success, string? Message, List<AddressDto>? Data)> GetAddressesAsync(string userId);
    Task<(bool Success, string? Message)> CreateAddressAsync(string userId, CreateAddressDto request);
    Task<(bool Success, string? Message)> UpdateAddressAsync(string userId, int id, CreateAddressDto request);
    Task<(bool Success, string? Message)> DeleteAddressAsync(string userId, int id);
    Task<(bool Success, string? Message, List<RequestSummaryDto>? Data)> GetCustomerRequestsAsync(string userId);
    Task<RequestFormOptionsDto> GetRequestFormOptionsAsync(string userId);
    Task<(bool Success, string? Message, RequestSummaryDto? Data)> CreateRequestAsync(string userId, CreateRequestDto request);
    Task<(bool Success, string? Message, RequestSummaryDto? Data, List<OfferDto>? Offers)> GetCustomerRequestAsync(string userId, int requestId);
    Task<(bool Success, string? Message, List<RequestSummaryDto>? Data)> GetAvailableRequestsAsync(string artisanUserId);
    Task<(bool Success, string? Message, List<RequestSummaryDto>? Data)> GetArtisanJobsAsync(string artisanUserId);
    Task<(bool Success, string? Message)> CreateOfferAsync(string artisanUserId, CreateOfferDto offer);
    Task<(bool Success, string? Message)> AcceptOfferAsync(string customerUserId, int offerId);
    Task<(bool Success, string? Message)> CancelRequestAsync(string customerUserId, int requestId);
    Task<(bool Success, string? Message)> UpdateJobStatusAsync(string artisanUserId, int requestId, string status);
    Task<(bool Success, string? Message)> CreateReviewAsync(string customerUserId, CreateReviewDto review);
    Task<(bool Success, string? Message)> CreateComplaintAsync(string customerUserId, CreateComplaintDto complaint);
    Task<(bool Success, string? Message)> UpdateProfileAsync(string userId, UpdateProfileDto profile);
    Task<(bool Success, string? Message)> SetAvailabilityAsync(string userId, bool isAvailable);
    Task<(bool Success, string? Message, List<NotificationDto>? Data)> GetNotificationsAsync(string userId);
    Task<(bool Success, string? Message)> MarkNotificationReadAsync(string userId, string notificationId);
}
