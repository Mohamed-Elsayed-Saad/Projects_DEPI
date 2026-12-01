using AidAmena.BLL.DTOs.Admin;

namespace AidAmena.BLL.Services.Abstraction
{
    public interface IAdminAuthService
    {
        bool ValidateAdminCredentials(string email, string password, out string adminName);
    }

    public interface IAdminOverviewService
    {
        AdminOverviewDto GetOverview();
    }

    public interface IAdminUserService
    {
        AdminUsersSummaryDto GetUsers();
        AdminUserDto AddUser(AddUserDto input);
        bool SetUserStatus(string id, string status);
        AdminUserDto? GetUserById(string id);
    }

    public interface IAdminArtisanService
    {
        AdminArtisansSummaryDto GetArtisans();
        bool UpdateArtisanStatus(string id, string status, string? reason = null);
    }

    public interface IAdminCatalogService
    {
        AdminServicesSummaryDto GetServices();
        AdminServiceDto SaveService(SaveServiceDto input);
        bool ToggleService(string id, out bool isActive);
    }

    public interface IAdminOrderService
    {
        AdminOrdersSummaryDto GetOrders();
        bool DispatchOrder(string id, string? techName = null);
    }

    public interface IAdminPaymentService
    {
        AdminPaymentsSummaryDto GetPayments();
        bool ReleasePayment(string id);
    }

    public interface IAdminReviewService
    {
        AdminReviewsSummaryDto GetReviews();
        bool ToggleReviewVisibility(string id, out bool isHidden);
    }

    public interface IAdminComplaintService
    {
        AdminComplaintsSummaryDto GetComplaints();
        bool ResolveComplaint(string id, string outcome, string note);
        bool ArchiveComplaint(string id);
    }

    public interface IAdminSettingsService
    {
        AdminSettingsDto GetSettings();
        AdminSettingsDto SaveSettings(AdminSettingsDto settings, string adminName);
    }
}
