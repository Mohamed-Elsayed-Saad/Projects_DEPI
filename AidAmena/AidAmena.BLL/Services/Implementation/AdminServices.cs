using AidAmena.BLL.DTOs.Admin;
using AidAmena.BLL.Services.Abstraction;
using AidAmena.DAL.Enum;

namespace AidAmena.BLL.Services.Implementation
{
    public class AdminAuthService : IAdminAuthService
    {
        public bool ValidateAdminCredentials(string email, string password, out string adminName)
        {
            adminName = "Admin";
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return false;

            if (email.Trim().Equals("admin@aidamena.eg", StringComparison.OrdinalIgnoreCase) && password == "Admin@123")
            {
                adminName = "Moaaz Admin";
                return true;
            }

            return false;
        }
    }

    public class AdminOverviewService : IAdminOverviewService
    {
        private readonly AdminDataStore _store;

        public AdminOverviewService(AdminDataStore store)
        {
            _store = store;
        }

        public AdminOverviewDto GetOverview()
        {
            lock (_store.SyncLock)
            {
                const decimal totalRevenue = 425800m;
                return new AdminOverviewDto
                {
                    TotalRevenue = totalRevenue,
                    PlatformCut = Math.Round(totalRevenue * _store.Settings.CommissionRate / 100m, 0),
                    CommissionRate = _store.Settings.CommissionRate,
                    ActiveRequests = 148,
                    PendingArtisans = _store.Artisans.Count(a => a.Status == "pending") + 13,
                    OpenComplaints = _store.Complaints.Count(c => c.Status == "open") + 5,
                    LatestOrders = _store.Orders.Take(4).ToList(),
                    PendingArtisanList = _store.Artisans.Where(a => a.Status == "pending").Take(3).ToList()
                };
            }
        }
    }

    public class AdminUserService : IAdminUserService
    {
        private readonly AdminDataStore _store;

        public AdminUserService(AdminDataStore store)
        {
            _store = store;
        }

        public AdminUsersSummaryDto GetUsers()
        {
            lock (_store.SyncLock)
            {
                var users = _store.Users.ToList();
                return new AdminUsersSummaryDto
                {
                    Users = users,
                    TotalUsers = 1242 + users.Count,
                    ActiveCustomers = users.Count(u => u.Role == "Customer" && u.Status == "Active") + 809,
                    RegisteredArtisans = users.Count(u => u.Role == "Artisan") + 433,
                    FlaggedCount = users.Count(u => u.Status == "Suspended") + 17
                };
            }
        }

        public AdminUserDto AddUser(AddUserDto input)
        {
            if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Phone))
                throw new ArgumentException("Name and phone are required.");

            lock (_store.SyncLock)
            {
                var name = input.Name.Trim();
                var initials = string.Concat(name.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Take(2)
                    .Select(p => char.ToUpperInvariant(p[0])));
                if (string.IsNullOrEmpty(initials)) initials = "AA";

                var isArtisan = string.Equals(input.Role, Role.Artisan.ToString(), StringComparison.OrdinalIgnoreCase);

                var item = new AdminUserDto
                {
                    Id = "USR-" + (_store.Users.Count + 101),
                    Name = name,
                    NameAr = name,
                    Handle = name.ToLowerInvariant().Replace(" ", "."),
                    Phone = input.Phone.Trim(),
                    Email = string.IsNullOrWhiteSpace(input.Email) ? "—" : input.Email.Trim(),
                    Role = isArtisan ? Role.Artisan.ToString() : Role.Customer.ToString(),
                    RoleLabel = isArtisan ? "Artisan" : "Customer",
                    RoleLabelAr = isArtisan ? "حرفي" : "عميل",
                    RoleIcon = isArtisan ? "handyman" : "person",
                    Zone = string.IsNullOrWhiteSpace(input.Zone) ? "Cairo" : input.Zone.Trim(),
                    ZoneAr = string.IsNullOrWhiteSpace(input.Zone) ? "القاهرة" : input.Zone.Trim(),
                    JoinDate = DateTime.Now.ToString("dd MMM yyyy"),
                    LastActive = "Active now",
                    LastActiveAr = "نشط الآن",
                    OrdersCount = 0,
                    Status = "Active",
                    IsVerified = true,
                    Initials = initials
                };
                _store.Users.Insert(0, item);
                return item;
            }
        }

        public bool SetUserStatus(string id, string status)
        {
            lock (_store.SyncLock)
            {
                var user = _store.Users.FirstOrDefault(u => u.Id == id);
                if (user == null) return false;
                user.Status = status;
                user.LastActive = status == "Suspended" ? "Suspended just now" : "Active now";
                user.LastActiveAr = status == "Suspended" ? "موقوف الآن" : "نشط الآن";
                return true;
            }
        }

        public AdminUserDto? GetUserById(string id)
        {
            lock (_store.SyncLock)
            {
                return _store.Users.FirstOrDefault(u => u.Id == id);
            }
        }
    }

    public class AdminArtisanService : IAdminArtisanService
    {
        private readonly AdminDataStore _store;

        public AdminArtisanService(AdminDataStore store)
        {
            _store = store;
        }

        public AdminArtisansSummaryDto GetArtisans()
        {
            lock (_store.SyncLock)
            {
                var artisans = _store.Artisans.ToList();
                return new AdminArtisansSummaryDto
                {
                    Artisans = artisans,
                    PendingCount = artisans.Count(a => a.Status == "pending"),
                    ApprovedCount = artisans.Count(a => a.Status == "approved"),
                    RejectedCount = artisans.Count(a => a.Status == "rejected")
                };
            }
        }

        public bool UpdateArtisanStatus(string id, string status, string? reason = null)
        {
            lock (_store.SyncLock)
            {
                var artisan = _store.Artisans.FirstOrDefault(a => a.Id == id);
                if (artisan == null) return false;

                var normalized = status.Trim().ToLowerInvariant();
                if (normalized != nameof(VerificationStatus.Approved).ToLowerInvariant() &&
                    normalized != nameof(VerificationStatus.Rejected).ToLowerInvariant() &&
                    normalized != nameof(VerificationStatus.Pending).ToLowerInvariant())
                {
                    return false;
                }

                artisan.Status = normalized;
                artisan.RejectionReason = reason;
                return true;
            }
        }
    }

    public class AdminCatalogService : IAdminCatalogService
    {
        private readonly AdminDataStore _store;

        public AdminCatalogService(AdminDataStore store)
        {
            _store = store;
        }

        public AdminServicesSummaryDto GetServices()
        {
            lock (_store.SyncLock)
            {
                var services = _store.Services.ToList();
                return new AdminServicesSummaryDto
                {
                    Services = services,
                    ActiveCount = services.Count(s => s.IsActive)
                };
            }
        }

        public AdminServiceDto SaveService(SaveServiceDto input)
        {
            if (string.IsNullOrWhiteSpace(input.Name))
                throw new ArgumentException("Service name is required.");

            lock (_store.SyncLock)
            {
                if (!string.IsNullOrWhiteSpace(input.Id))
                {
                    var normalizedId = input.Id.StartsWith("svc-", StringComparison.OrdinalIgnoreCase)
                        ? input.Id
                        : "svc-" + input.Id;

                    var existing = _store.Services.FirstOrDefault(s => s.Id == input.Id || s.Id == normalizedId);
                    if (existing != null)
                    {
                        existing.Name = input.Name.Trim();
                        existing.NameAr = input.Name.Trim();
                        existing.BasePrice = Math.Max(0, input.Price);
                        if (!string.IsNullOrWhiteSpace(input.Desc))
                        {
                            existing.Description = input.Desc.Trim();
                            existing.DescriptionAr = input.Desc.Trim();
                        }
                        if (!string.IsNullOrWhiteSpace(input.Category))
                        {
                            existing.Category = input.Category.Trim();
                            existing.CategoryAr = input.Category.Trim();
                            existing.FilterKey = MapCategoryFilterKey(input.Category);
                        }
                        return existing;
                    }
                }

                var category = string.IsNullOrWhiteSpace(input.Category) ? "Sanitary & Wet" : input.Category.Trim();
                var created = new AdminServiceDto
                {
                    Id = "svc-" + DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                    Code = "NEW-" + (_store.Services.Count + 1).ToString("00"),
                    Name = input.Name.Trim(),
                    NameAr = input.Name.Trim(),
                    Category = category,
                    CategoryAr = category,
                    FilterKey = MapCategoryFilterKey(category),
                    Description = string.IsNullOrWhiteSpace(input.Desc) ? "Pending catalog description." : input.Desc.Trim(),
                    DescriptionAr = string.IsNullOrWhiteSpace(input.Desc) ? "الوصف قيد الإضافة." : input.Desc.Trim(),
                    Icon = "handyman",
                    BasePrice = Math.Max(0, input.Price),
                    SubServicesCount = 0,
                    Tags = new List<string> { category },
                    TagsAr = new List<string> { category },
                    IsActive = true
                };
                _store.Services.Add(created);
                return created;
            }
        }

        public bool ToggleService(string id, out bool isActive)
        {
            lock (_store.SyncLock)
            {
                isActive = false;
                var normalizedId = id.StartsWith("svc-", StringComparison.OrdinalIgnoreCase) ? id : "svc-" + id;
                var svc = _store.Services.FirstOrDefault(s => s.Id == id || s.Id == normalizedId);
                if (svc == null) return false;
                svc.IsActive = !svc.IsActive;
                isActive = svc.IsActive;
                return true;
            }
        }

        private static string MapCategoryFilterKey(string category)
        {
            var c = category.ToLowerInvariant();
            if (c.Contains("sanitary") || c.Contains("wet")) return "sanitary";
            if (c.Contains("power") || c.Contains("grid")) return "power";
            if (c.Contains("structural") || c.Contains("wood")) return "structural";
            if (c.Contains("hvac") || c.Contains("climate")) return "hvac";
            if (c.Contains("finish") || c.Contains("paint")) return "finishes";
            if (c.Contains("hygiene") || c.Contains("sanitize")) return "hygiene";
            return "all";
        }
    }

    public class AdminOrderService : IAdminOrderService
    {
        private readonly AdminDataStore _store;

        public AdminOrderService(AdminDataStore store)
        {
            _store = store;
        }

        public AdminOrdersSummaryDto GetOrders()
        {
            lock (_store.SyncLock)
            {
                var orders = _store.Orders.ToList();
                return new AdminOrdersSummaryDto
                {
                    Orders = orders,
                    SelectedOrder = orders.FirstOrDefault()
                };
            }
        }

        public bool DispatchOrder(string id, string? techName = null)
        {
            lock (_store.SyncLock)
            {
                var cleanId = id.TrimStart('#');
                var order = _store.Orders.FirstOrDefault(o => o.Id.TrimStart('#') == cleanId);
                if (order == null) return false;
                order.StatusKey = "progress";
                order.StatusLabel = "In Progress";
                order.StatusLabelAr = "قيد التنفيذ";
                if (!string.IsNullOrWhiteSpace(techName))
                    order.TechName = techName;
                return true;
            }
        }
    }

    public class AdminPaymentService : IAdminPaymentService
    {
        private readonly AdminDataStore _store;

        public AdminPaymentService(AdminDataStore store)
        {
            _store = store;
        }

        public AdminPaymentsSummaryDto GetPayments()
        {
            lock (_store.SyncLock)
            {
                var payments = _store.Payments.ToList();
                const decimal totalVolume = 425800m;
                var rate = _store.Settings.CommissionRate;
                return new AdminPaymentsSummaryDto
                {
                    Payments = payments,
                    TotalVolume = totalVolume,
                    PlatformCommission = Math.Round(totalVolume * rate / 100m, 0),
                    EscrowHeld = payments.Where(p => p.Status == "escrow").Sum(p => p.GrossAmount),
                    PendingPayouts = payments.Where(p => p.Status == "pending").Sum(p => p.NetPayout)
                };
            }
        }

        public bool ReleasePayment(string id)
        {
            lock (_store.SyncLock)
            {
                var cleanId = id.TrimStart('#');
                var p = _store.Payments.FirstOrDefault(x => x.Id.TrimStart('#') == cleanId);
                if (p == null) return false;
                p.Status = "settled";
                p.StatusLabel = "Settled";
                p.StatusLabelAr = "تمت التسوية";
                return true;
            }
        }
    }

    public class AdminReviewService : IAdminReviewService
    {
        private readonly AdminDataStore _store;

        public AdminReviewService(AdminDataStore store)
        {
            _store = store;
        }

        public AdminReviewsSummaryDto GetReviews()
        {
            lock (_store.SyncLock)
            {
                var reviews = _store.Reviews.ToList();
                return new AdminReviewsSummaryDto
                {
                    Reviews = reviews,
                    PublishedCount = reviews.Count(r => !r.IsHidden),
                    HiddenCount = reviews.Count(r => r.IsHidden),
                    FlaggedCount = reviews.Count(r => r.IsFlagged)
                };
            }
        }

        public bool ToggleReviewVisibility(string id, out bool isHidden)
        {
            lock (_store.SyncLock)
            {
                isHidden = false;
                var rev = _store.Reviews.FirstOrDefault(r => r.Id == id);
                if (rev == null) return false;
                rev.IsHidden = !rev.IsHidden;
                isHidden = rev.IsHidden;
                return true;
            }
        }
    }

    public class AdminComplaintService : IAdminComplaintService
    {
        private readonly AdminDataStore _store;

        public AdminComplaintService(AdminDataStore store)
        {
            _store = store;
        }

        public AdminComplaintsSummaryDto GetComplaints()
        {
            lock (_store.SyncLock)
            {
                var complaints = _store.Complaints.ToList();
                return new AdminComplaintsSummaryDto
                {
                    Complaints = complaints,
                    OpenCount = complaints.Count(c => c.Status == "open"),
                    ResolvedCount = complaints.Count(c => c.Status == "resolved")
                };
            }
        }

        public bool ResolveComplaint(string id, string outcome, string note)
        {
            lock (_store.SyncLock)
            {
                var c = _store.Complaints.FirstOrDefault(x => x.Id == id);
                if (c == null) return false;
                c.Status = "resolved";
                c.Priority = "resolved";
                c.SelectedOutcome = outcome;
                c.AdminNote = note;
                return true;
            }
        }

        public bool ArchiveComplaint(string id)
        {
            lock (_store.SyncLock)
            {
                var c = _store.Complaints.FirstOrDefault(x => x.Id == id);
                if (c == null) return false;
                c.Status = "archived";
                return true;
            }
        }
    }

    public class AdminSettingsService : IAdminSettingsService
    {
        private readonly AdminDataStore _store;

        public AdminSettingsService(AdminDataStore store)
        {
            _store = store;
        }

        public AdminSettingsDto GetSettings()
        {
            lock (_store.SyncLock)
            {
                return new AdminSettingsDto
                {
                    CommissionRate = _store.Settings.CommissionRate,
                    AutoApproveTrusted = _store.Settings.AutoApproveTrusted,
                    RequireNationalId = _store.Settings.RequireNationalId,
                    EnableFawry = _store.Settings.EnableFawry,
                    EnableInstaPay = _store.Settings.EnableInstaPay,
                    EnableCashOnDelivery = _store.Settings.EnableCashOnDelivery,
                    EscrowProtection = _store.Settings.EscrowProtection,
                    BannerEnabled = _store.Settings.BannerEnabled,
                    BannerText = _store.Settings.BannerText,
                    AuditTrailId = _store.Settings.AuditTrailId,
                    LastSavedBy = _store.Settings.LastSavedBy,
                    LastSavedAt = _store.Settings.LastSavedAt
                };
            }
        }

        public AdminSettingsDto SaveSettings(AdminSettingsDto settings, string adminName)
        {
            lock (_store.SyncLock)
            {
                _store.Settings.CommissionRate = Math.Clamp(settings.CommissionRate, 0, 50);
                _store.Settings.AutoApproveTrusted = settings.AutoApproveTrusted;
                _store.Settings.RequireNationalId = settings.RequireNationalId;
                _store.Settings.EnableFawry = settings.EnableFawry;
                _store.Settings.EnableInstaPay = settings.EnableInstaPay;
                _store.Settings.EnableCashOnDelivery = settings.EnableCashOnDelivery;
                _store.Settings.EscrowProtection = settings.EscrowProtection;
                _store.Settings.BannerEnabled = settings.BannerEnabled;
                _store.Settings.BannerText = settings.BannerText ?? string.Empty;
                _store.Settings.AuditTrailId = "#EG-" + Random.Shared.Next(100000, 999999);
                _store.Settings.LastSavedBy = adminName;
                _store.Settings.LastSavedAt = DateTime.Now;
                return GetSettings();
            }
        }
    }
}
