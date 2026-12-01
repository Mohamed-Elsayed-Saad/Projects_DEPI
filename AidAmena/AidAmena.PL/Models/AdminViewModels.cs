using System.ComponentModel.DataAnnotations;

namespace AidAmena.PL.Models
{
    public class AdminLoginViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; } = "admin@aidamena.eg";

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; } = true;
        public string? ReturnUrl { get; set; }
    }

    public class AdminUserItem
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;
        public string Handle { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "Customer"; // Customer | Artisan
        public string RoleLabel { get; set; } = string.Empty;
        public string RoleLabelAr { get; set; } = string.Empty;
        public string RoleIcon { get; set; } = "person";
        public string Zone { get; set; } = "Cairo";
        public string ZoneAr { get; set; } = "القاهرة";
        public string JoinDate { get; set; } = string.Empty;
        public string LastActive { get; set; } = string.Empty;
        public string LastActiveAr { get; set; } = string.Empty;
        public int OrdersCount { get; set; }
        public string Status { get; set; } = "Active"; // Active | Suspended | Pending
        public bool IsVerified { get; set; }
        public string? AvatarPath { get; set; }
        public string Initials { get; set; } = string.Empty;
    }

    public class AdminUsersViewModel
    {
        public List<AdminUserItem> Users { get; set; } = new();
        public int TotalUsers => 1242 + Users.Count;
        public int ActiveCustomers => Users.Count(u => u.Role == "Customer" && u.Status == "Active") + 809;
        public int RegisteredArtisans => Users.Count(u => u.Role == "Artisan") + 433;
        public int FlaggedCount => Users.Count(u => u.Status == "Suspended") + 17;
    }

    public class AddUserInput
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string Role { get; set; } = "Customer";
        public string Zone { get; set; } = "Cairo";
    }

    public class AdminArtisanItem
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;
        public string Profession { get; set; } = string.Empty;
        public string ProfessionAr { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string LocationAr { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public string SubmittedAt { get; set; } = string.Empty;
        public string SubmittedAtAr { get; set; } = string.Empty;
        public int ExperienceYears { get; set; }
        public string AvatarPath { get; set; } = string.Empty;
        public string FrontIdPath { get; set; } = string.Empty;
        public string BackIdPath { get; set; } = string.Empty;
        public string Status { get; set; } = "pending"; // pending | approved | rejected
        public string? RejectionReason { get; set; }
    }

    public class AdminArtisansViewModel
    {
        public List<AdminArtisanItem> Artisans { get; set; } = new();
        public int PendingCount => Artisans.Count(a => a.Status == "pending");
        public int ApprovedCount => Artisans.Count(a => a.Status == "approved");
        public int RejectedCount => Artisans.Count(a => a.Status == "rejected");
    }

    public class AdminServiceItem
    {
        public string Id { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string CategoryAr { get; set; } = string.Empty;
        public string FilterKey { get; set; } = "all";
        public string Description { get; set; } = string.Empty;
        public string DescriptionAr { get; set; } = string.Empty;
        public string Icon { get; set; } = "handyman";
        public decimal BasePrice { get; set; }
        public int SubServicesCount { get; set; }
        public List<string> Tags { get; set; } = new();
        public List<string> TagsAr { get; set; } = new();
        public bool IsActive { get; set; } = true;
    }

    public class AdminServicesViewModel
    {
        public List<AdminServiceItem> Services { get; set; } = new();
        public int ActiveCount => Services.Count(s => s.IsActive);
    }

    public class SaveServiceInput
    {
        public string? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Category { get; set; }
        public decimal Price { get; set; }
        public string? Desc { get; set; }
    }

    public class AdminOrderItem
    {
        public string Id { get; set; } = string.Empty;
        public string TimeAgo { get; set; } = string.Empty;
        public string TimeAgoAr { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string TitleAr { get; set; } = string.Empty;
        public string SubTitle { get; set; } = string.Empty;
        public string SubTitleAr { get; set; } = string.Empty;
        public string Icon { get; set; } = "handyman";
        public string IconColor { get; set; } = "";
        public string CustomerName { get; set; } = string.Empty;
        public string TechName { get; set; } = string.Empty;
        public string TechLocation { get; set; } = string.Empty;
        public string TechPhoto { get; set; } = string.Empty;
        public string StatusKey { get; set; } = "progress"; // progress | pending | completed | cancelled
        public string StatusLabel { get; set; } = string.Empty;
        public string StatusLabelAr { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public class AdminOrdersViewModel
    {
        public List<AdminOrderItem> Orders { get; set; } = new();
        public AdminOrderItem? SelectedOrder => Orders.FirstOrDefault();
    }

    public class AdminPaymentItem
    {
        public string Id { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public string ArtisanName { get; set; } = string.Empty;
        public string ArtisanNameAr { get; set; } = string.Empty;
        public string AvatarPath { get; set; } = string.Empty;
        public string Method { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public decimal GrossAmount { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal NetPayout { get; set; }
        public string Status { get; set; } = "settled"; // settled | escrow | pending
        public string StatusLabel { get; set; } = string.Empty;
        public string StatusLabelAr { get; set; } = string.Empty;
    }

    public class AdminPaymentsViewModel
    {
        public List<AdminPaymentItem> Payments { get; set; } = new();
        public decimal TotalVolume => 425800m;
        public decimal PlatformCommission => 63870m;
        public decimal EscrowHeld => Payments.Where(p => p.Status == "escrow").Sum(p => p.GrossAmount);
        public decimal PendingPayouts => Payments.Where(p => p.Status == "pending").Sum(p => p.NetPayout);
    }

    public class AdminReviewItem
    {
        public string Id { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerNameAr { get; set; } = string.Empty;
        public string CustomerAvatar { get; set; } = string.Empty;
        public string ArtisanName { get; set; } = string.Empty;
        public string ArtisanNameAr { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public string ServiceNameAr { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public int Rating { get; set; } = 5;
        public string Comment { get; set; } = string.Empty;
        public string CommentAr { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = string.Empty;
        public bool IsHidden { get; set; }
        public bool IsFlagged { get; set; }
    }

    public class AdminReviewsViewModel
    {
        public List<AdminReviewItem> Reviews { get; set; } = new();
        public int PublishedCount => Reviews.Count(r => !r.IsHidden);
        public int HiddenCount => Reviews.Count(r => r.IsHidden);
        public int FlaggedCount => Reviews.Count(r => r.IsFlagged);
    }

    public class AdminComplaintItem
    {
        public string Id { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public string IssueType { get; set; } = string.Empty;
        public string IssueTypeAr { get; set; } = string.Empty;
        public string Priority { get; set; } = "high"; // high | medium | resolved
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerAvatar { get; set; } = string.Empty;
        public string ArtisanName { get; set; } = string.Empty;
        public string ArtisanAvatar { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string DescriptionAr { get; set; } = string.Empty;
        public decimal DisputedAmount { get; set; }
        public string CreatedAt { get; set; } = string.Empty;
        public string Status { get; set; } = "open"; // open | resolved | archived
        public string? SelectedOutcome { get; set; }
        public string? AdminNote { get; set; }
    }

    public class AdminComplaintsViewModel
    {
        public List<AdminComplaintItem> Complaints { get; set; } = new();
        public int OpenCount => Complaints.Count(c => c.Status == "open");
        public int ResolvedCount => Complaints.Count(c => c.Status == "resolved");
    }

    public class AdminSettingsViewModel
    {
        public int CommissionRate { get; set; } = 15;
        public bool AutoApproveTrusted { get; set; } = true;
        public bool RequireNationalId { get; set; } = true;
        public bool EnableFawry { get; set; } = true;
        public bool EnableInstaPay { get; set; } = true;
        public bool EnableCashOnDelivery { get; set; } = true;
        public bool EscrowProtection { get; set; } = true;
        public bool BannerEnabled { get; set; } = true;
        public string BannerText { get; set; } = "Winter Maintenance Discount: 10% off Plumbing & HVAC across Cairo & Giza!";
        public string AuditTrailId { get; set; } = "#EG-849210";
        public string LastSavedBy { get; set; } = "Admin";
        public DateTime LastSavedAt { get; set; } = DateTime.Now;
    }

    public class AdminOverviewViewModel
    {
        public decimal TotalRevenue { get; set; } = 425800m;
        public decimal PlatformCut { get; set; } = 63870m;
        public int CommissionRate { get; set; } = 15;
        public int ActiveRequests { get; set; } = 148;
        public int PendingArtisans { get; set; }
        public int OpenComplaints { get; set; }
        public List<AdminOrderItem> LatestOrders { get; set; } = new();
        public List<AdminArtisanItem> PendingArtisanList { get; set; } = new();
    }
}
