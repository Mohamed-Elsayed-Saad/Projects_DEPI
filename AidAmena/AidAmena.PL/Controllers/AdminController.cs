using Microsoft.AspNetCore.Mvc;
using AidAmena.PL.Filters;
using AidAmena.DAL.Database;
using AidAmena.DAL.Enum;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.EntityFrameworkCore;
using System.Text.Encodings.Web;

namespace AidAmena.PL.Controllers
{
    [SessionRole("Admin")]
    public class AdminController : Controller
    {
        private readonly IWebHostEnvironment _environment;
        private readonly AidAmenaDbContext _context;
        private readonly IAntiforgery _antiforgery;

        public AdminController(IWebHostEnvironment environment, AidAmenaDbContext context, IAntiforgery antiforgery)
        {
            _environment = environment;
            _context = context;
            _antiforgery = antiforgery;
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
        public async Task<IActionResult> UserData() => Json(await _context.Users.AsNoTracking().OrderBy(u => u.Name)
            .Select(u => new { u.Id, u.Name, u.Email, u.Phone, u.Role, status = u.Stauts, u.CreatedAt }).ToListAsync());

        [HttpGet("/Admin/Data/artisans")]
        public async Task<IActionResult> ArtisanData() => Json(await _context.Artisans.AsNoTracking().Include(a => a.User).OrderBy(a => a.User.Name)
            .Select(a => new { a.Id, a.UserId, name = a.User.Name, email = a.User.Email, a.Profession, a.ExperienceYears, verificationStatus = a.VerificationStatus.ToString(), availability = a.AvailabilityStatus.ToString() }).ToListAsync());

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
            html = html.Replace("</head>", $"<meta name=\"csrf-token\" content=\"{token}\"></head>", StringComparison.OrdinalIgnoreCase)
                       .Replace("</body>", "<script src=\"/account-assets/js/marketplace.js\"></script></body>", StringComparison.OrdinalIgnoreCase);
            return Content(html, "text/html; charset=utf-8");
        }
    }

    public sealed class ArtisanVerificationDto { public string Status { get; set; } = string.Empty; }
    public sealed class ComplaintResolutionDto { public string Resolution { get; set; } = string.Empty; public string? AdminNote { get; set; } }
}
