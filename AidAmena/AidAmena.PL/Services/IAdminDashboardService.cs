using AidAmena.PL.Models;

namespace AidAmena.PL.Services
{
    public interface IAdminDashboardService
    {
        bool ValidateAdminCredentials(string email, string password, out string adminName);

        AdminOverviewViewModel GetOverview();
        AdminUsersViewModel GetUsers();
        AdminUserItem AddUser(AddUserInput input);
        bool SetUserStatus(string id, string status);
        AdminUserItem? GetUserById(string id);

        AdminArtisansViewModel GetArtisans();
        bool UpdateArtisanStatus(string id, string status, string? reason = null);

        AdminServicesViewModel GetServices();
        AdminServiceItem SaveService(SaveServiceInput input);
        bool ToggleService(string id, out bool isActive);

        AdminOrdersViewModel GetOrders();
        bool DispatchOrder(string id, string? techName = null);

        AdminPaymentsViewModel GetPayments();
        bool ReleasePayment(string id);

        AdminReviewsViewModel GetReviews();
        bool ToggleReviewVisibility(string id, out bool isHidden);

        AdminComplaintsViewModel GetComplaints();
        bool ResolveComplaint(string id, string outcome, string note);
        bool ArchiveComplaint(string id);

        AdminSettingsViewModel GetSettings();
        AdminSettingsViewModel SaveSettings(AdminSettingsViewModel settings, string adminName);
    }
}
