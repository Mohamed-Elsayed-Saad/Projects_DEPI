namespace AidAmena.BLL.DTOs.Admin
{
    public class AdminUserDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;
        public string Handle { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "Customer";
        public string RoleLabel { get; set; } = string.Empty;
        public string RoleLabelAr { get; set; } = string.Empty;
        public string RoleIcon { get; set; } = "person";
        public string Zone { get; set; } = "Cairo";
        public string ZoneAr { get; set; } = "القاهرة";
        public string JoinDate { get; set; } = string.Empty;
        public string LastActive { get; set; } = string.Empty;
        public string LastActiveAr { get; set; } = string.Empty;
        public int OrdersCount { get; set; }
        public string Status { get; set; } = "Active";
        public bool IsVerified { get; set; }
        public string? AvatarPath { get; set; }
        public string Initials { get; set; } = string.Empty;
    }

    public class AdminUsersSummaryDto
    {
        public List<AdminUserDto> Users { get; set; } = new();
        public int TotalUsers { get; set; }
        public int ActiveCustomers { get; set; }
        public int RegisteredArtisans { get; set; }
        public int FlaggedCount { get; set; }
    }

    public class AddUserDto
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string Role { get; set; } = "Customer";
        public string Zone { get; set; } = "Cairo";
    }

    public class AdminArtisanDto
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
        public string Status { get; set; } = "pending";
        public string? RejectionReason { get; set; }
    }

    public class AdminArtisansSummaryDto
    {
        public List<AdminArtisanDto> Artisans { get; set; } = new();
        public int PendingCount { get; set; }
        public int ApprovedCount { get; set; }
        public int RejectedCount { get; set; }
    }

    public class AdminServiceDto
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

    public class AdminServicesSummaryDto
    {
        public List<AdminServiceDto> Services { get; set; } = new();
        public int ActiveCount { get; set; }
    }

    public class SaveServiceDto
    {
        public string? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Category { get; set; }
        public decimal Price { get; set; }
        public string? Desc { get; set; }
    }

    public class AdminOrderDto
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
        public string StatusKey { get; set; } = "progress";
        public string StatusLabel { get; set; } = string.Empty;
        public string StatusLabelAr { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public class AdminOrdersSummaryDto
    {
        public List<AdminOrderDto> Orders { get; set; } = new();
        public AdminOrderDto? SelectedOrder { get; set; }
    }

    public class AdminPaymentDto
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
        public string Status { get; set; } = "settled";
        public string StatusLabel { get; set; } = string.Empty;
        public string StatusLabelAr { get; set; } = string.Empty;
    }

    public class AdminPaymentsSummaryDto
    {
        public List<AdminPaymentDto> Payments { get; set; } = new();
        public decimal TotalVolume { get; set; }
        public decimal PlatformCommission { get; set; }
        public decimal EscrowHeld { get; set; }
        public decimal PendingPayouts { get; set; }
    }

    public class AdminReviewDto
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

    public class AdminReviewsSummaryDto
    {
        public List<AdminReviewDto> Reviews { get; set; } = new();
        public int PublishedCount { get; set; }
        public int HiddenCount { get; set; }
        public int FlaggedCount { get; set; }
    }

    public class AdminComplaintDto
    {
        public string Id { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public string IssueType { get; set; } = string.Empty;
        public string IssueTypeAr { get; set; } = string.Empty;
        public string Priority { get; set; } = "high";
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerAvatar { get; set; } = string.Empty;
        public string ArtisanName { get; set; } = string.Empty;
        public string ArtisanAvatar { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string DescriptionAr { get; set; } = string.Empty;
        public decimal DisputedAmount { get; set; }
        public string CreatedAt { get; set; } = string.Empty;
        public string Status { get; set; } = "open";
        public string? SelectedOutcome { get; set; }
        public string? AdminNote { get; set; }
    }

    public class AdminComplaintsSummaryDto
    {
        public List<AdminComplaintDto> Complaints { get; set; } = new();
        public int OpenCount { get; set; }
        public int ResolvedCount { get; set; }
    }

    public class AdminSettingsDto
    {
        public int CommissionRate { get; set; } = 15;
        public bool AutoApproveTrusted { get; set; } = true;
        public bool RequireNationalId { get; set; } = true;
        public bool EnableFawry { get; set; } = true;
        public bool EnableInstaPay { get; set; } = true;
        public bool EnableCashOnDelivery { get; set; } = true;
        public bool EscrowProtection { get; set; } = true;
        public bool BannerEnabled { get; set; } = true;
        public string BannerText { get; set; } = "Welcome to Aid Amena! Enjoy 10% off your first home maintenance booking with promo code: AMENA10";
        public string AuditTrailId { get; set; } = "#EG-993821";
        public string LastSavedBy { get; set; } = "Admin";
        public DateTime LastSavedAt { get; set; } = DateTime.Now;
    }

    public class AdminOverviewDto
    {
        public decimal TotalRevenue { get; set; }
        public decimal PlatformCut { get; set; }
        public int CommissionRate { get; set; }
        public int ActiveRequests { get; set; }
        public int PendingArtisans { get; set; }
        public int OpenComplaints { get; set; }
        public List<AdminOrderDto> LatestOrders { get; set; } = new();
        public List<AdminArtisanDto> PendingArtisanList { get; set; } = new();
    }
}
