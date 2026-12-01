using AidAmena.BLL.DTOs.Admin;
using AidAmena.BLL.Services.Abstraction;
using AidAmena.PL.Models;

namespace AidAmena.PL.Services
{
    public class AdminDashboardService : IAdminDashboardService
    {
        private readonly IAdminAuthService _authService;
        private readonly IAdminOverviewService _overviewService;
        private readonly IAdminUserService _userService;
        private readonly IAdminArtisanService _artisanService;
        private readonly IAdminCatalogService _catalogService;
        private readonly IAdminOrderService _orderService;
        private readonly IAdminPaymentService _paymentService;
        private readonly IAdminReviewService _reviewService;
        private readonly IAdminComplaintService _complaintService;
        private readonly IAdminSettingsService _settingsService;

        public AdminDashboardService(
            IAdminAuthService authService,
            IAdminOverviewService overviewService,
            IAdminUserService userService,
            IAdminArtisanService artisanService,
            IAdminCatalogService catalogService,
            IAdminOrderService orderService,
            IAdminPaymentService paymentService,
            IAdminReviewService reviewService,
            IAdminComplaintService complaintService,
            IAdminSettingsService settingsService)
        {
            _authService = authService;
            _overviewService = overviewService;
            _userService = userService;
            _artisanService = artisanService;
            _catalogService = catalogService;
            _orderService = orderService;
            _paymentService = paymentService;
            _reviewService = reviewService;
            _complaintService = complaintService;
            _settingsService = settingsService;
        }

        public bool ValidateAdminCredentials(string email, string password, out string adminName)
            => _authService.ValidateAdminCredentials(email, password, out adminName);

        public AdminOverviewViewModel GetOverview()
        {
            var dto = _overviewService.GetOverview();
            return new AdminOverviewViewModel
            {
                TotalRevenue = dto.TotalRevenue,
                PlatformCut = dto.PlatformCut,
                CommissionRate = dto.CommissionRate,
                ActiveRequests = dto.ActiveRequests,
                PendingArtisans = dto.PendingArtisans,
                OpenComplaints = dto.OpenComplaints,
                LatestOrders = dto.LatestOrders.Select(MapOrder).ToList(),
                PendingArtisanList = dto.PendingArtisanList.Select(MapArtisan).ToList()
            };
        }

        public AdminUsersViewModel GetUsers()
        {
            var dto = _userService.GetUsers();
            return new AdminUsersViewModel
            {
                Users = dto.Users.Select(MapUser).ToList()
            };
        }

        public AdminUserItem AddUser(AddUserInput input)
        {
            var created = _userService.AddUser(new AddUserDto
            {
                Name = input.Name,
                Phone = input.Phone,
                Email = input.Email,
                Role = input.Role,
                Zone = input.Zone
            });
            return MapUser(created);
        }

        public bool SetUserStatus(string id, string status)
            => _userService.SetUserStatus(id, status);

        public AdminUserItem? GetUserById(string id)
        {
            var dto = _userService.GetUserById(id);
            return dto == null ? null : MapUser(dto);
        }

        public AdminArtisansViewModel GetArtisans()
        {
            var dto = _artisanService.GetArtisans();
            return new AdminArtisansViewModel
            {
                Artisans = dto.Artisans.Select(MapArtisan).ToList()
            };
        }

        public bool UpdateArtisanStatus(string id, string status, string? reason = null)
            => _artisanService.UpdateArtisanStatus(id, status, reason);

        public AdminServicesViewModel GetServices()
        {
            var dto = _catalogService.GetServices();
            return new AdminServicesViewModel
            {
                Services = dto.Services.Select(MapService).ToList()
            };
        }

        public AdminServiceItem SaveService(SaveServiceInput input)
        {
            var saved = _catalogService.SaveService(new SaveServiceDto
            {
                Id = input.Id,
                Name = input.Name,
                Category = input.Category,
                Price = input.Price,
                Desc = input.Desc
            });
            return MapService(saved);
        }

        public bool ToggleService(string id, out bool isActive)
            => _catalogService.ToggleService(id, out isActive);

        public AdminOrdersViewModel GetOrders()
        {
            var dto = _orderService.GetOrders();
            return new AdminOrdersViewModel
            {
                Orders = dto.Orders.Select(MapOrder).ToList()
            };
        }

        public bool DispatchOrder(string id, string? techName = null)
            => _orderService.DispatchOrder(id, techName);

        public AdminPaymentsViewModel GetPayments()
        {
            var dto = _paymentService.GetPayments();
            return new AdminPaymentsViewModel
            {
                Payments = dto.Payments.Select(MapPayment).ToList()
            };
        }

        public bool ReleasePayment(string id)
            => _paymentService.ReleasePayment(id);

        public AdminReviewsViewModel GetReviews()
        {
            var dto = _reviewService.GetReviews();
            return new AdminReviewsViewModel
            {
                Reviews = dto.Reviews.Select(MapReview).ToList()
            };
        }

        public bool ToggleReviewVisibility(string id, out bool isHidden)
            => _reviewService.ToggleReviewVisibility(id, out isHidden);

        public AdminComplaintsViewModel GetComplaints()
        {
            var dto = _complaintService.GetComplaints();
            return new AdminComplaintsViewModel
            {
                Complaints = dto.Complaints.Select(MapComplaint).ToList()
            };
        }

        public bool ResolveComplaint(string id, string outcome, string note)
            => _complaintService.ResolveComplaint(id, outcome, note);

        public bool ArchiveComplaint(string id)
            => _complaintService.ArchiveComplaint(id);

        public AdminSettingsViewModel GetSettings()
            => MapSettings(_settingsService.GetSettings());

        public AdminSettingsViewModel SaveSettings(AdminSettingsViewModel settings, string adminName)
        {
            var saved = _settingsService.SaveSettings(new AdminSettingsDto
            {
                CommissionRate = settings.CommissionRate,
                AutoApproveTrusted = settings.AutoApproveTrusted,
                RequireNationalId = settings.RequireNationalId,
                EnableFawry = settings.EnableFawry,
                EnableInstaPay = settings.EnableInstaPay,
                EnableCashOnDelivery = settings.EnableCashOnDelivery,
                EscrowProtection = settings.EscrowProtection,
                BannerEnabled = settings.BannerEnabled,
                BannerText = settings.BannerText
            }, adminName);
            return MapSettings(saved);
        }

        private static AdminUserItem MapUser(AdminUserDto d) => new()
        {
            Id = d.Id,
            Name = d.Name,
            NameAr = d.NameAr,
            Handle = d.Handle,
            Phone = d.Phone,
            Email = d.Email,
            Role = d.Role,
            RoleLabel = d.RoleLabel,
            RoleLabelAr = d.RoleLabelAr,
            RoleIcon = d.RoleIcon,
            Zone = d.Zone,
            ZoneAr = d.ZoneAr,
            JoinDate = d.JoinDate,
            LastActive = d.LastActive,
            LastActiveAr = d.LastActiveAr,
            OrdersCount = d.OrdersCount,
            Status = d.Status,
            IsVerified = d.IsVerified,
            AvatarPath = d.AvatarPath,
            Initials = d.Initials
        };

        private static AdminArtisanItem MapArtisan(AdminArtisanDto d) => new()
        {
            Id = d.Id,
            Name = d.Name,
            NameAr = d.NameAr,
            Profession = d.Profession,
            ProfessionAr = d.ProfessionAr,
            Location = d.Location,
            LocationAr = d.LocationAr,
            NationalId = d.NationalId,
            SubmittedAt = d.SubmittedAt,
            SubmittedAtAr = d.SubmittedAtAr,
            ExperienceYears = d.ExperienceYears,
            AvatarPath = d.AvatarPath,
            FrontIdPath = d.FrontIdPath,
            BackIdPath = d.BackIdPath,
            Status = d.Status,
            RejectionReason = d.RejectionReason
        };

        private static AdminServiceItem MapService(AdminServiceDto d) => new()
        {
            Id = d.Id,
            Code = d.Code,
            Name = d.Name,
            NameAr = d.NameAr,
            Category = d.Category,
            CategoryAr = d.CategoryAr,
            FilterKey = d.FilterKey,
            Description = d.Description,
            DescriptionAr = d.DescriptionAr,
            Icon = d.Icon,
            BasePrice = d.BasePrice,
            SubServicesCount = d.SubServicesCount,
            Tags = d.Tags,
            TagsAr = d.TagsAr,
            IsActive = d.IsActive
        };

        private static AdminOrderItem MapOrder(AdminOrderDto d) => new()
        {
            Id = d.Id,
            TimeAgo = d.TimeAgo,
            TimeAgoAr = d.TimeAgoAr,
            Title = d.Title,
            TitleAr = d.TitleAr,
            SubTitle = d.SubTitle,
            SubTitleAr = d.SubTitleAr,
            Icon = d.Icon,
            IconColor = d.IconColor,
            CustomerName = d.CustomerName,
            TechName = d.TechName,
            TechLocation = d.TechLocation,
            TechPhoto = d.TechPhoto,
            StatusKey = d.StatusKey,
            StatusLabel = d.StatusLabel,
            StatusLabelAr = d.StatusLabelAr,
            Amount = d.Amount
        };

        private static AdminPaymentItem MapPayment(AdminPaymentDto d) => new()
        {
            Id = d.Id,
            OrderId = d.OrderId,
            ArtisanName = d.ArtisanName,
            ArtisanNameAr = d.ArtisanNameAr,
            AvatarPath = d.AvatarPath,
            Method = d.Method,
            Date = d.Date,
            GrossAmount = d.GrossAmount,
            CommissionAmount = d.CommissionAmount,
            NetPayout = d.NetPayout,
            Status = d.Status,
            StatusLabel = d.StatusLabel,
            StatusLabelAr = d.StatusLabelAr
        };

        private static AdminReviewItem MapReview(AdminReviewDto d) => new()
        {
            Id = d.Id,
            CustomerName = d.CustomerName,
            CustomerNameAr = d.CustomerNameAr,
            CustomerAvatar = d.CustomerAvatar,
            ArtisanName = d.ArtisanName,
            ArtisanNameAr = d.ArtisanNameAr,
            ServiceName = d.ServiceName,
            ServiceNameAr = d.ServiceNameAr,
            OrderId = d.OrderId,
            Rating = d.Rating,
            Comment = d.Comment,
            CommentAr = d.CommentAr,
            CreatedAt = d.CreatedAt,
            IsHidden = d.IsHidden,
            IsFlagged = d.IsFlagged
        };

        private static AdminComplaintItem MapComplaint(AdminComplaintDto d) => new()
        {
            Id = d.Id,
            OrderId = d.OrderId,
            IssueType = d.IssueType,
            IssueTypeAr = d.IssueTypeAr,
            Priority = d.Priority,
            CustomerName = d.CustomerName,
            CustomerAvatar = d.CustomerAvatar,
            ArtisanName = d.ArtisanName,
            ArtisanAvatar = d.ArtisanAvatar,
            Description = d.Description,
            DescriptionAr = d.DescriptionAr,
            DisputedAmount = d.DisputedAmount,
            CreatedAt = d.CreatedAt,
            Status = d.Status,
            SelectedOutcome = d.SelectedOutcome,
            AdminNote = d.AdminNote
        };

        private static AdminSettingsViewModel MapSettings(AdminSettingsDto d) => new()
        {
            CommissionRate = d.CommissionRate,
            AutoApproveTrusted = d.AutoApproveTrusted,
            RequireNationalId = d.RequireNationalId,
            EnableFawry = d.EnableFawry,
            EnableInstaPay = d.EnableInstaPay,
            EnableCashOnDelivery = d.EnableCashOnDelivery,
            EscrowProtection = d.EscrowProtection,
            BannerEnabled = d.BannerEnabled,
            BannerText = d.BannerText,
            AuditTrailId = d.AuditTrailId,
            LastSavedBy = d.LastSavedBy,
            LastSavedAt = d.LastSavedAt
        };
    }
}
