using Microsoft.AspNetCore.Mvc;
using AidAmena.PL.Filters;
using AidAmena.DAL.Database;
using AidAmena.DAL.Enum;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.EntityFrameworkCore;
using System.Text.Encodings.Web;
using AidAmena.BLL.Interfaces;
using AidAmena.BLL.DTOs;
using AidAmena.PL.Services;

namespace AidAmena.PL.Controllers
{
    [SessionRole("Admin")]
    public class AdminController : Controller
    {
        private readonly IWebHostEnvironment _environment;
        private readonly AidAmenaDbContext _context;
        private readonly IAntiforgery _antiforgery;
        private readonly IMarketplaceService _marketplace;

        public AdminController(IWebHostEnvironment environment, AidAmenaDbContext context, IAntiforgery antiforgery, IMarketplaceService marketplace)
        {
            _environment = environment;
            _context = context;
            _antiforgery = antiforgery;
            _marketplace = marketplace;
        }

        private static readonly IReadOnlyDictionary<string, string> Pages = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Index"] = "index.html",
            ["Users"] = "users.html",
            ["Artisans"] = "artisans.html",
            ["Services"] = "services.html",
            ["Orders"] = "orders.html",
            ["Payments"] = "payments.html",
            ["Reviews"] = "reviews.html",
            ["Complaints"] = "complaints.html",
            ["Notifications"] = "notifications.html",
            ["Settings"] = "settings.html"
        };

        public IActionResult Index() => Show("Index");
        public IActionResult Users() => Show("Users");
        public IActionResult Artisans() => Show("Artisans");
        public IActionResult Services() => Show("Services");
        public IActionResult Orders() => Show("Orders");
        public IActionResult Payments() => Show("Payments");
        public IActionResult Reviews() => Show("Reviews");
        public IActionResult Complaints() => Show("Complaints");
        public IActionResult Notifications() => Show("Notifications");
        public IActionResult Settings() => Show("Settings");

        [HttpGet("/Admin/Data/overview")]
        public async Task<IActionResult> Overview() => Json(new
        {
            users = await _context.Users.CountAsync(),
            artisansPending = await _context.Artisans.CountAsync(a => a.VerificationStatus == VerificationStatus.UnderReview || a.VerificationStatus == VerificationStatus.Pending),
            requests = await _context.ServiceRequests.CountAsync(),
            activeRequests = await _context.ServiceRequests.CountAsync(r => r.Status == "Open" || r.Status == "Scheduled" || r.Status == "InProgress"),
            openComplaints = await _context.Complaints.CountAsync(c => c.Status == ComplaintStatus.Open),
            paymentsPending = await _context.Payments.CountAsync(p => p.Status == PaymentStatus.Pending),
            revenue = await _context.Payments.Where(p => p.Status == PaymentStatus.Success).SumAsync(p => (decimal?)p.Amount) ?? 0m,
            platformRevenue = await _context.Payments.Where(p => p.Status == PaymentStatus.Success).SumAsync(p => (decimal?)p.PlatformRevenue) ?? 0m
        });

        [HttpGet("/Admin/Data/users")]
        public async Task<IActionResult> UserData() => Json(await _context.Users.AsNoTracking()
            .Where(user => user.Role == "Customer" || user.Role == "Artisan")
            .Where(user => user.Stauts != "Deleted").OrderBy(u => u.Name)
            .Select(u => new { u.Id, u.Name, u.Email, u.Phone, u.Role, status = u.Stauts, u.CreatedAt }).ToListAsync());

        [HttpDelete("/Admin/Data/users/{userId}"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(item => item.Id == userId);
            if (user is null) return NotFound(new { success = false, message = "User not found." });
            if (!string.Equals(user.Role, "Customer", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(user.Role, "Artisan", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { success = false, message = "Only customer and artisan accounts can be deleted here." });

            // Keep transaction and audit records intact, while removing account access and direct identifiers.
            var oldProfileImage = user.ProfileImageUrl;
            user.Name = "Deleted account";
            user.Email = $"deleted-{Guid.NewGuid():N}@invalid.local";
            user.Phone = string.Empty;
            user.ProfileImageUrl = null;
            user.PasswordHash = Guid.NewGuid().ToString("N");
            user.Stauts = "Deleted";

            var addresses = await _context.Addresses.Where(address => address.UserId == userId).ToListAsync();
            foreach (var address in addresses)
            {
                address.Label = "Removed";
                address.Street = "Removed";
                address.Building = null;
                address.Apartment = null;
                address.Latitude = null;
                address.Longitude = null;
            }

            var customer = await _context.Customers.FirstOrDefaultAsync(item => item.Id == userId);
            if (customer is not null) customer.HomeVillageId = null;

            var artisan = await _context.Artisans.FirstOrDefaultAsync(item => item.UserId == userId);
            if (artisan is not null)
            {
                artisan.NationalId = string.Empty;
                artisan.Bio = null;
                artisan.HomeVillageId = null;
                artisan.AvailabilityStatus = AvailabilityStatus.Offline;
                artisan.VerificationStatus = VerificationStatus.Rejected;
            }

            await _context.SaveChangesAsync();
            RemoveProfileImage(oldProfileImage);
            return Ok(new { success = true });
        }

        [HttpPost("/Admin/Data/users/{userId}/status"), ValidateAntiForgeryToken]
        public async Task<IActionResult> SetUserStatus(string userId, [FromBody] UserStatusDto model)
        {
            if (model.Status is not ("Active" or "Suspended")) return BadRequest(new { success = false, message = "Status must be Active or Suspended." });
            var user = await _context.Users.FirstOrDefaultAsync(item => item.Id == userId);
            if (user is null) return NotFound(new { success = false, message = "User not found." });
            user.Stauts = model.Status;
            await _context.SaveChangesAsync();
            return Ok(new { success = true });
        }

        [HttpGet("/Admin/Data/settings")]
        public async Task<IActionResult> PlatformSettings()
        {
            var settings = await _context.PlatformSettings.AsNoTracking().ToDictionaryAsync(item => item.Key, item => item.Value);
            return Json(new AdminPlatformSettingsDto
            {
                CommissionRate = decimal.TryParse(settings.GetValueOrDefault("CommissionRate"), out var rate) ? rate : 0.15m,
                Announcement = settings.GetValueOrDefault("AnnouncementText") ?? string.Empty,
                AnnouncementEnabled = bool.TryParse(settings.GetValueOrDefault("AnnouncementEnabled"), out var enabled) && enabled
            });
        }

        [HttpPost("/Admin/Data/settings"), ValidateAntiForgeryToken]
        public async Task<IActionResult> SavePlatformSettings([FromBody] AdminPlatformSettingsDto model)
        {
            if (model.CommissionRate is < 0 or > 0.5m) return BadRequest(new { success = false, message = "Commission must be from 0% to 50%." });
            if ((model.Announcement ?? string.Empty).Length > 160) return BadRequest(new { success = false, message = "Announcement must be 160 characters or fewer." });
            await SaveSetting("CommissionRate", model.CommissionRate.ToString(System.Globalization.CultureInfo.InvariantCulture));
            await SaveSetting("AnnouncementText", model.Announcement?.Trim() ?? string.Empty);
            await SaveSetting("AnnouncementEnabled", model.AnnouncementEnabled.ToString());
            if (model.AnnouncementEnabled && !string.IsNullOrWhiteSpace(model.Announcement))
            {
                var activeUserIds = await _context.Users.Where(user => user.Stauts == "Active").Select(user => user.Id).ToListAsync();
                _context.Notifications.AddRange(activeUserIds.Select(userId => new AidAmena.DAL.Entities.Notification
                {
                    Id = Guid.NewGuid().ToString(), UserId = userId, Message = model.Announcement.Trim(), CreatedAt = DateTime.UtcNow
                }));
            }
            await _context.SaveChangesAsync();
            return Ok(new { success = true });

            async Task SaveSetting(string key, string value)
            {
                var setting = await _context.PlatformSettings.FirstOrDefaultAsync(item => item.Key == key);
                if (setting is null) _context.PlatformSettings.Add(new AidAmena.DAL.Entities.PlatformSetting { Key = key, Value = value, UpdatedAt = DateTime.UtcNow });
                else { setting.Value = value; setting.UpdatedAt = DateTime.UtcNow; }
            }
        }

        [HttpGet("/Admin/Data/artisans")]
        public async Task<IActionResult> ArtisanData() => Json(await _context.Artisans.AsNoTracking().Include(a => a.User).Include(a => a.Certificates).OrderBy(a => a.User.Name)
            .Select(a => new { a.Id, a.UserId, name = a.User.Name, email = a.User.Email, a.Profession, a.ExperienceYears, a.BasePrice, a.NationalId, a.NationalIdExpiry, verificationStatus = a.VerificationStatus.ToString(), availability = a.AvailabilityStatus.ToString(), documents = a.Certificates.OrderBy(c => c.Id).Select(c => new { c.Id, name = c.CertificateName }) }).ToListAsync());

        [HttpGet("/Admin/Data/artisans/{artisanId}/documents/{documentId:int}")]
        public async Task<IActionResult> ArtisanDocument(string artisanId, int documentId)
        {
            var document = await _context.Certificates.AsNoTracking()
                .Where(item => item.ArtisanId == artisanId && item.Id == documentId)
                .Select(item => item.FileUrl).FirstOrDefaultAsync();
            if (string.IsNullOrWhiteSpace(document) || Path.GetFileName(document) != document)
                return NotFound();
            var path = Path.Combine(_environment.ContentRootPath, ".app-data", "verification-documents", artisanId, document);
            if (!System.IO.File.Exists(path)) return NotFound();
            var contentType = Path.GetExtension(path).ToLowerInvariant() switch
            {
                ".jpg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };
            return PhysicalFile(path, contentType, enableRangeProcessing: true);
        }

        [HttpPost("/Admin/Data/ai/verification-help"), ValidateAntiForgeryToken]
        public async Task<IActionResult> VerificationHelp([FromBody] AdminAssistantRequest model, [FromServices] GeminiAssistantService assistant)
        {
            if (string.IsNullOrWhiteSpace(model.ArtisanId) || string.IsNullOrWhiteSpace(model.Message) || model.Message.Length > 800)
                return BadRequest(new { success = false, message = "Choose an artisan and ask a short question." });
            try
            {
                var result = await assistant.HelpWithVerificationAsync(model.ArtisanId, model.Message, HttpContext.RequestAborted);
                return result.Success
                    ? Ok(new { success = true, message = result.Message })
                    : NotFound(new { success = false, message = result.Message });
            }
            catch (InvalidOperationException exception)
            {
                return StatusCode(503, new { success = false, message = exception.Message });
            }
            catch (HttpRequestException exception)
            {
                return StatusCode(502, new { success = false, message = exception.Message });
            }
            catch (TaskCanceledException) when (!HttpContext.RequestAborted.IsCancellationRequested)
            {
                return StatusCode(504, new { success = false, message = "Gemini took too long to reply. Please try again." });
            }
        }

        [HttpPost("/Admin/Data/ai/ask"), ValidateAntiForgeryToken]
        public async Task<IActionResult> AskAssistant([FromBody] SectionAssistantRequest model, [FromServices] GeminiAssistantService assistant)
        {
            if (model is null || model.Messages is null || model.Messages.Count == 0 || model.Messages.Count > 12)
                return BadRequest(new { success = false, message = "Send a short question about what you want to find." });
            try
            {
                var result = await assistant.AskAboutSectionAsync("Admin", HttpContext.Session.GetString("Auth.UserId") ?? string.Empty,
                    model.Page, model.Messages, HttpContext.RequestAborted);
                return Ok(new { success = true, message = result.Message, links = result.Links });
            }
            catch (InvalidOperationException exception) { return StatusCode(503, new { success = false, message = exception.Message }); }
            catch (HttpRequestException exception) { return StatusCode(502, new { success = false, message = exception.Message }); }
            catch (TaskCanceledException) when (!HttpContext.RequestAborted.IsCancellationRequested)
            { return StatusCode(504, new { success = false, message = "The assistant took too long to reply. Please try again." }); }
        }

        [HttpPost("/Admin/Data/artisans/{id}/verification"), ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyArtisan(string id, [FromBody] ArtisanVerificationDto model)
        {
            if (!Enum.TryParse<VerificationStatus>(model.Status, true, out var status) || status is not (VerificationStatus.Approved or VerificationStatus.Rejected))
                return BadRequest(new { success = false, message = "Status must be Approved or Rejected." });
            var artisan = await _context.Artisans.FirstOrDefaultAsync(a => a.Id == id);
            if (artisan is null) return NotFound(new { success = false });
            artisan.VerificationStatus = status;
            await _context.SaveChangesAsync();
            return Ok(new { success = true });
        }

        [HttpGet("/Admin/Data/requests")]
        public async Task<IActionResult> RequestData() => Json(await _context.ServiceRequests.AsNoTracking().Include(r => r.Customer).ThenInclude(c => c.User)
            .Include(r => r.SubCategory).Include(r => r.Artisan).ThenInclude(a => a.User).OrderByDescending(r => r.CreatedAt)
            .Select(r => new { r.Id, r.Description, r.Status, r.Urgency, r.TotalPrice, r.CreatedAt, service = r.SubCategory.Name, customer = r.Customer.User.Name, artisan = r.Artisan == null ? null : r.Artisan.User.Name }).ToListAsync());

        [HttpGet("/Admin/Data/payments")]
        public async Task<IActionResult> PaymentData() => Json(await _context.Payments.AsNoTracking().OrderByDescending(p => p.CreatedAt)
            .Select(p => new { p.ID, p.Amount, p.PlatformRevenue, p.ArtisanEarnings, status = p.Status.ToString(), method = p.PaymentMethod.ToString(), p.CreatedAt, p.ServiceRequestId }).ToListAsync());

        [HttpPost("/Admin/Data/payments/{id:int}/status"), ValidateAntiForgeryToken]
        public async Task<IActionResult> SetPaymentStatus(int id, [FromBody] PaymentStatusDto model)
        {
            if (!Enum.TryParse<PaymentStatus>(model.Status, true, out var status) || status is not (PaymentStatus.Success or PaymentStatus.Failed))
                return BadRequest(new { success = false, message = "Status must be Success or Failed." });
            var payment = await _context.Payments.Include(item => item.ServiceRequest).ThenInclude(request => request.Artisan)
                .FirstOrDefaultAsync(item => item.ID == id);
            if (payment is null) return NotFound(new { success = false, message = "Payment not found." });
            if (payment.Status != PaymentStatus.Pending) return BadRequest(new { success = false, message = "Only pending payments can be processed." });
            if (payment.PaymentMethod == AidAmena.DAL.Enum.PaymentMethod.Online && status == PaymentStatus.Success)
                return BadRequest(new { success = false, message = "Online payments can only be confirmed by the verified payment-provider notification." });
            payment.Status = status;
            if (status == PaymentStatus.Success && payment.ServiceRequest.Artisan is not null)
            {
                payment.ServiceRequest.Artisan.Balance += payment.ArtisanEarnings;
                _context.Notifications.Add(new AidAmena.DAL.Entities.Notification { Id = Guid.NewGuid().ToString(), UserId = payment.ServiceRequest.Artisan.UserId, Message = $"EGP {payment.ArtisanEarnings} was added to your wallet for request #{payment.ServiceRequestId}.", CreatedAt = DateTime.UtcNow });
            }
            await _context.SaveChangesAsync();
            return Ok(new { success = true });
        }

        [HttpGet("/Admin/Data/payouts")]
        public async Task<IActionResult> PayoutData() => Json(await _context.PayoutRequests.AsNoTracking().Include(item => item.Artisan).ThenInclude(artisan => artisan.User)
            .OrderBy(item => item.Status).ThenByDescending(item => item.CreatedAt)
            .Select(item => new { item.Id, artisan = item.Artisan.User.Name, item.ArtisanId, item.Amount, item.Method, item.AccountDetails, item.Status, item.CreatedAt, item.AdminNote }).ToListAsync());

        [HttpPost("/Admin/Data/payouts/{id:int}/process"), ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessPayout(int id, [FromBody] PayoutDecisionDto model)
        {
            var result = await _marketplace.ProcessPayoutAsync(id, model.Approved, model.Note);
            return result.Success ? Ok(new { success = true }) : BadRequest(new { success = false, message = result.Message });
        }

        [HttpGet("/Admin/Data/reviews")]
        public async Task<IActionResult> ReviewData() => Json(await _context.Reviews.AsNoTracking().Include(r => r.Customer).ThenInclude(c => c.User).Include(r => r.Artisan).ThenInclude(a => a.User)
            .OrderByDescending(r => r.CreatedAt).Select(r => new { r.Id, r.Rating, r.Comment, r.CreatedAt, customer = r.Customer.User.Name, artisan = r.Artisan.User.Name, r.ServiceRequestId }).ToListAsync());

        [HttpGet("/Admin/Data/complaints")]
        public async Task<IActionResult> ComplaintData() => Json(await _context.Complaints.AsNoTracking().Include(c => c.Customer).ThenInclude(c => c.User)
            .OrderByDescending(c => c.CreatedAt).Select(c => new { c.Id, c.Description, c.Resolution, c.AdminNote, status = c.Status.ToString(), issue = c.IssueType.ToString(), customer = c.Customer.User.Name, c.ServiceRequestId, c.CreatedAt }).ToListAsync());

        [HttpPost("/Admin/Data/complaints/{id:int}/resolve"), ValidateAntiForgeryToken]
        public async Task<IActionResult> ResolveComplaint(int id, [FromBody] ComplaintResolutionDto model)
        {
            var complaint = await _context.Complaints.FirstOrDefaultAsync(c => c.Id == id);
            if (complaint is null) return NotFound(new { success = false, message = "Complaint not found." });
            if (string.IsNullOrWhiteSpace(model.Resolution)) return BadRequest(new { success = false, message = "Add a resolution note." });
            complaint.Resolution = model.Resolution.Trim();
            complaint.AdminNote = model.AdminNote?.Trim();
            complaint.Status = ComplaintStatus.Resolved;
            complaint.ResolvedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return Ok(new { success = true });
        }

        private IActionResult Show(string page)
        {
            if (!string.Equals(HttpContext.Session.GetString("Auth.Role"), "Admin", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("CustomerLogin", "Auth");

            var path = Path.Combine(_environment.ContentRootPath, "ProtectedPages", "admin-pages", Pages[page]);
            if (!System.IO.File.Exists(path)) return NotFound();
            var html = System.IO.File.ReadAllText(path);
            var token = HtmlEncoder.Default.Encode(_antiforgery.GetAndStoreTokens(HttpContext).RequestToken ?? string.Empty);
            html = html.Replace("</head>", $"<meta name=\"assistant-role\" content=\"Admin\"><meta name=\"csrf-token\" content=\"{token}\"><link rel=\"stylesheet\" href=\"/account-assets/css/ai-assistant.css?v=8\"></head>", StringComparison.OrdinalIgnoreCase)
                       .Replace("</body>", "<script src=\"/account-assets/js/marketplace.js?v=19\"></script><script src=\"/account-assets/js/ai-assistant.js?v=9\"></script><script src=\"/account-assets/js/page-motion.js?v=4\"></script></body>", StringComparison.OrdinalIgnoreCase);
            var requestToken = HtmlEncoder.Default.Encode(_antiforgery.GetAndStoreTokens(HttpContext).RequestToken ?? string.Empty);
            const string logoutUi = "<form id=\"aidamena-admin-logout-form\" method=\"post\" action=\"/Auth/Logout\" hidden><input type=\"hidden\" name=\"__RequestVerificationToken\" value=\"__CSRF__\"></form><button type=\"button\" class=\"btn btn-ghost btn-sm\" data-admin-logout><span class=\"ms\">logout</span><span data-ar=\"تسجيل الخروج\">Sign out</span></button><script>document.addEventListener('click',function(e){const b=e.target.closest('[data-admin-logout]');if(b)document.getElementById('aidamena-admin-logout-form').submit();});</script>";
            html = html.Replace("</div>\r\n  </header>", logoutUi.Replace("__CSRF__", requestToken, StringComparison.Ordinal) + "</div>\r\n  </header>", StringComparison.OrdinalIgnoreCase)
                       .Replace("</div>\n  </header>", logoutUi.Replace("__CSRF__", requestToken, StringComparison.Ordinal) + "</div>\n  </header>", StringComparison.OrdinalIgnoreCase);
            return Content(html, "text/html; charset=utf-8");
        }

        private void RemoveProfileImage(string? url)
        {
            const string prefix = "/uploads/profiles/";
            if (string.IsNullOrWhiteSpace(url) || !url.StartsWith(prefix, StringComparison.Ordinal)) return;
            var fileName = Path.GetFileName(url);
            if (string.IsNullOrWhiteSpace(fileName)) return;
            var path = Path.Combine(_environment.WebRootPath, "uploads", "profiles", fileName);
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
        }
    }

    public sealed class ArtisanVerificationDto { public string Status { get; set; } = string.Empty; }
    public sealed class UserStatusDto { public string Status { get; set; } = string.Empty; }
    public sealed class PaymentStatusDto { public string Status { get; set; } = string.Empty; }
    public sealed class PayoutDecisionDto { public bool Approved { get; set; } public string? Note { get; set; } }
    public sealed class ComplaintResolutionDto { public string Resolution { get; set; } = string.Empty; public string? AdminNote { get; set; } }
}
