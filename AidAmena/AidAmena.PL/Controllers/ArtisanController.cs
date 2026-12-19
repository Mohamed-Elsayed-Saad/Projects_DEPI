using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.BLL.ViewModels.ArtisanViewmodel;
using AidAmena.PL.Filters;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;
using AidAmena.DAL.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using AidAmena.PL.Services;

namespace AidAmena.PL.Controllers;

public sealed class ArtisanController : Controller
{
    private static readonly IReadOnlyDictionary<string, string> ProtectedPages = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["Dashboard"] = "dashboard.html",
        ["Available"] = "available.html",
        ["Earnings"] = "earnings.html",
        ["Job"] = "job.html",
        ["Jobs"] = "jobs.html",
        ["Notifications"] = "notifications.html",
        ["Profile"] = "profile.html",
        ["Schedule"] = "schedule.html"
    };

    private readonly IArtisanService _artisanService;
    private readonly IMarketplaceService _marketplace;
    private readonly IFileService _fileService;
    private readonly IWebHostEnvironment _environment;
    private readonly IAntiforgery _antiforgery;
    private readonly AidAmenaDbContext _context;

    public ArtisanController(
        IArtisanService artisanService,
        IMarketplaceService marketplace,
        IFileService fileService,
        IWebHostEnvironment environment,
        IAntiforgery antiforgery,
        AidAmenaDbContext context)
    {
        _artisanService = artisanService;
        _marketplace = marketplace;
        _fileService = fileService;
        _environment = environment;
        _antiforgery = antiforgery;
        _context = context;
    }

    private string? CurrentUserId => HttpContext.Session.GetString("Auth.UserId");

    // Public directory and profile pages.
    public IActionResult Index(ArtisanFilterVM filter)
    {
        // /Artisan is the public artisan directory. For a signed-in artisan,
        // the home destination is their dashboard instead of the directory.
        if (string.Equals(HttpContext.Session.GetString("Auth.Role"), "Artisan", StringComparison.OrdinalIgnoreCase))
            return RedirectToAction(nameof(Dashboard));

        var (success, message, result) = _artisanService.GetList(filter);
        if (!success || result is null)
        {
            TempData["Error"] = message ?? "Could not load artisans.";
            return View(new PagedResult<ArtisanListItemVM>());
        }

        ViewBag.Filter = filter;
        return View(result);
    }

    public IActionResult Details(string id)
    {
        var (success, _, artisan) = _artisanService.GetDetails(id);
        return !success || artisan is null ? NotFound() : View(artisan);
    }

    [HttpGet("/Customer/Data/artisans"), SessionRole("Customer")]
    public IActionResult CustomerDirectory(ArtisanFilterVM filter)
    {
        var (success, message, result) = _artisanService.GetList(filter);
        if (!success || result is null) return StatusCode(500, new { success = false, message = message ?? "Could not load artisans." });
        return Json(new { success = true, items = result.Items, result.TotalCount, result.Page, result.PageSize });
    }

    [HttpPost("/Artisan/Data/profile-image"), ValidateAntiForgeryToken, SessionRole("Artisan")]
    public async Task<IActionResult> UploadProfileImage(IFormFile file)
    {
        if (file is null || !file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { success = false, message = "Choose an image file." });
        var uploaded = _fileService.Upload(file, "profiles", new[] { ".jpg", ".jpeg", ".png", ".webp" }, 5 * 1024 * 1024);
        if (!uploaded.Item1 || uploaded.Item3 is null) return BadRequest(new { success = false, message = uploaded.Item2 });
        var user = await _context.Users.FirstOrDefaultAsync(item => item.Id == CurrentUserId);
        if (user is null) return NotFound(new { success = false, message = "Account not found." });
        var oldImage = user.ProfileImageUrl;
        user.ProfileImageUrl = uploaded.Item3;
        await _context.SaveChangesAsync();
        RemoveProfileImage(oldImage);
        return Ok(new { success = true, url = uploaded.Item3 });
    }

    [HttpPost("/Artisan/Data/delete-account"), ValidateAntiForgeryToken, SessionRole("Artisan")]
    public async Task<IActionResult> DeleteMyAccount()
    {
        var user = await _context.Users.FirstOrDefaultAsync(item => item.Id == CurrentUserId && item.Role == "Artisan");
        if (user is null) return NotFound(new { success = false, message = "Account not found." });
        var oldImage = user.ProfileImageUrl;
        user.Name = "Deleted account";
        user.Email = $"deleted-{Guid.NewGuid():N}@invalid.local";
        user.Phone = string.Empty;
        user.PasswordHash = Guid.NewGuid().ToString("N");
        user.ProfileImageUrl = null;
        user.Stauts = "Deleted";
        var artisan = await _context.Artisans.FirstOrDefaultAsync(item => item.UserId == user.Id);
        if (artisan is not null)
        {
            artisan.NationalId = string.Empty;
            artisan.Bio = null;
            artisan.HomeVillageId = null;
            artisan.AvailabilityStatus = AidAmena.DAL.Enum.AvailabilityStatus.Offline;
            artisan.VerificationStatus = AidAmena.DAL.Enum.VerificationStatus.Rejected;
        }
        var addresses = await _context.Addresses.Where(item => item.UserId == user.Id).ToListAsync();
        foreach (var address in addresses) { address.Label = "Removed"; address.Street = "Removed"; address.Building = null; address.Apartment = null; address.Latitude = null; address.Longitude = null; }
        await _context.SaveChangesAsync();
        RemoveProfileImage(oldImage);
        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync("ApplicationCookie");
        return Ok(new { success = true, redirectUrl = Url.Action("ArtisanLogin", "Auth") });
    }

    [SessionRole("Artisan")]
    public IActionResult MyProfile()
    {
        var (success, _, profile) = _artisanService.GetMyProfile(CurrentUserId!);
        return !success || profile is null ? NotFound() : View(profile);
    }

    [SessionRole("Artisan")]
    public IActionResult Edit()
    {
        var (success, _, model) = _artisanService.GetForEdit(CurrentUserId!);
        return !success || model is null ? NotFound() : View(model);
    }

    [HttpPost, ValidateAntiForgeryToken, SessionRole("Artisan")]
    public IActionResult Edit(ArtisanEditVM model)
    {
        if (!ModelState.IsValid) return View(model);
        var (success, message) = _artisanService.Edit(CurrentUserId!, model);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, message ?? "Could not update the profile.");
            return View(model);
        }
        TempData["Success"] = "Profile updated successfully.";
        return RedirectToAction(nameof(MyProfile));
    }

    [SessionRole("Artisan")]
    public IActionResult ManageSpecializations()
    {
        var (success, _, model) = _artisanService.GetManageSpecializations(CurrentUserId!);
        return !success || model is null ? NotFound() : View(model);
    }

    [HttpPost, ValidateAntiForgeryToken, SessionRole("Artisan")]
    public IActionResult ManageSpecializations(ManageSpecializationsVM model)
    {
        var (success, message) = _artisanService.SaveSpecializations(CurrentUserId!, model.SelectedSubCategoryIds);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, message ?? "Could not save specializations.");
            var (_, _, fresh) = _artisanService.GetManageSpecializations(CurrentUserId!);
            if (fresh is not null)
            {
                fresh.SelectedSubCategoryIds = model.SelectedSubCategoryIds;
                return View(fresh);
            }
            return View(model);
        }
        TempData["Success"] = "Specializations updated successfully.";
        return RedirectToAction(nameof(MyProfile));
    }

    [SessionRole("Artisan")]
    public IActionResult ManageServiceAreas()
    {
        var (success, _, model) = _artisanService.GetManageServiceAreas(CurrentUserId!);
        return !success || model is null ? NotFound() : View(model);
    }

    [HttpPost, ValidateAntiForgeryToken, SessionRole("Artisan")]
    public IActionResult ManageServiceAreas(ManageServiceAreasVM model)
    {
        var (success, message) = _artisanService.SaveServiceAreas(CurrentUserId!, model.SelectedCityIds);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, message ?? "Could not save service areas.");
            var (_, _, fresh) = _artisanService.GetManageServiceAreas(CurrentUserId!);
            if (fresh is not null)
            {
                fresh.SelectedCityIds = model.SelectedCityIds;
                return View(fresh);
            }
            return View(model);
        }
        TempData["Success"] = "Service areas updated successfully.";
        return RedirectToAction(nameof(MyProfile));
    }

    // Existing account pages are static HTML served only after role checking.
    [SessionRole("Artisan")] public IActionResult Dashboard() => Show(nameof(Dashboard));
    [SessionRole("Artisan")] public IActionResult Available() => Show(nameof(Available));
    [SessionRole("Artisan")] public IActionResult Earnings() => Show(nameof(Earnings));
    [SessionRole("Artisan")] public IActionResult Job(int? id = null) => Show(nameof(Job), id);
    [SessionRole("Artisan")] public IActionResult Jobs() => Show(nameof(Jobs));
    [SessionRole("Artisan")] public IActionResult Notifications() => Show(nameof(Notifications));
    [SessionRole("Artisan")] public IActionResult Profile() => Show(nameof(Profile));
    [SessionRole("Artisan")] public IActionResult Schedule() => Show(nameof(Schedule));

    [HttpGet("/Artisan/Data/requests"), SessionRole("Artisan")]
    public async Task<IActionResult> AvailableRequests()
    {
        var result = await _marketplace.GetAvailableRequestsAsync(CurrentUserId!);
        return Json(new { success = result.Success, message = result.Message, data = result.Data });
    }

    [HttpGet("/Artisan/Data/jobs"), SessionRole("Artisan")]
    public async Task<IActionResult> JobsData()
    {
        var result = await _marketplace.GetArtisanJobsAsync(CurrentUserId!);
        return Json(new { success = result.Success, message = result.Message, data = result.Data });
    }

    [HttpGet("/Artisan/Data/jobs/{id:int}"), SessionRole("Artisan")]
    public async Task<IActionResult> JobData(int id)
    {
        var result = await _marketplace.GetArtisanJobAsync(CurrentUserId!, id);
        return result.Success
            ? Json(new { success = true, data = result.Data })
            : NotFound(new { success = false, message = result.Message });
    }

    [HttpPost("/Artisan/Data/offers"), ValidateAntiForgeryToken, SessionRole("Artisan")]
    public async Task<IActionResult> CreateOffer([FromBody] CreateOfferDto model)
    {
        var result = await _marketplace.CreateOfferAsync(CurrentUserId!, model);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpPost("/Artisan/Data/jobs/{id:int}/decline"), ValidateAntiForgeryToken, SessionRole("Artisan")]
    public async Task<IActionResult> DeclineAssignedRequest(int id)
    {
        var result = await _marketplace.DeclineAssignedRequestAsync(CurrentUserId!, id);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpPost("/Artisan/Data/jobs/{id:int}/status"), ValidateAntiForgeryToken, SessionRole("Artisan")]
    public async Task<IActionResult> UpdateJobStatus(int id, [FromBody] JobStatusDto model)
    {
        var result = await _marketplace.UpdateJobStatusAsync(CurrentUserId!, id, model.Status);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpPost("/Artisan/Data/jobs/{id:int}/location"), ValidateAntiForgeryToken, SessionRole("Artisan")]
    public async Task<IActionResult> UpdateJobLocation(int id, [FromBody] ArtisanLocationDto model)
    {
        var result = await _marketplace.UpdateArtisanLocationAsync(CurrentUserId!, id, model.Latitude, model.Longitude);
        return result.Success ? Ok(new { success = true }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpGet("/Artisan/Data/earnings"), SessionRole("Artisan")]
    public async Task<IActionResult> EarningsData()
    {
        var result = await _marketplace.GetArtisanEarningsAsync(CurrentUserId!);
        return result.Success ? Json(result.Data) : NotFound(new { success = false, message = result.Message });
    }

    [HttpPost("/Artisan/Data/payouts"), ValidateAntiForgeryToken, SessionRole("Artisan")]
    public async Task<IActionResult> RequestPayout([FromBody] RequestPayoutDto model)
    {
        var result = await _marketplace.RequestPayoutAsync(CurrentUserId!, model);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpPost("/Artisan/Data/availability"), ValidateAntiForgeryToken, SessionRole("Artisan")]
    public async Task<IActionResult> SetAvailability([FromBody] AvailabilityDto model)
    {
        var result = await _marketplace.SetAvailabilityAsync(CurrentUserId!, model.IsAvailable);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpPost("/Artisan/Data/profile"), ValidateAntiForgeryToken, SessionRole("Artisan")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto model)
    {
        var result = await _marketplace.UpdateProfileAsync(CurrentUserId!, model);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpGet("/Artisan/Data/profile-location"), SessionRole("Artisan")]
    public async Task<IActionResult> ProfileLocationData()
    {
        var artisan = await _context.Artisans.AsNoTracking()
            .Where(item => item.UserId == CurrentUserId)
            .Select(item => new
            {
                Profession = item.Profession,
                Bio = item.Bio,
                ExperienceYears = item.ExperienceYears,
                BasePrice = item.BasePrice,
                AvgRating = item.AvgRating,
                CompletedJobs = item.CompletedJobs,
                Home = item.HomeVillage == null ? null : new
                {
                    VillageId = item.HomeVillage.Id,
                    Village = item.HomeVillage.Name,
                    VillageAr = item.HomeVillage.NameAr,
                    City = item.HomeVillage.City!.Name,
                    CityAr = item.HomeVillage.City.NameAr,
                    Governorate = item.HomeVillage.City.Governorate!.Name,
                    GovernorateAr = item.HomeVillage.City.Governorate.NameAr
                },
                ServiceCities = item.ServedCities.OrderBy(city => city.Name).Select(city => new { city.Name, city.NameAr }).ToList(),
                Portfolio = item.PortfolioItems.OrderByDescending(portfolio => portfolio.CreatedAt)
                    .Select(portfolio => new { portfolio.Id, portfolio.Title, portfolio.ImageUrl }).ToList()
            }).FirstOrDefaultAsync();
        return artisan is null ? NotFound(new { success = false, message = "Artisan profile not found." }) : Json(artisan);
    }

    [HttpPost("/Artisan/Data/portfolio"), ValidateAntiForgeryToken, SessionRole("Artisan")]
    public async Task<IActionResult> AddPortfolioImage(IFormFile file)
    {
        if (file is null) return BadRequest(new { success = false, message = "Choose a work photo." });
        var artisanId = await _context.Artisans.Where(item => item.UserId == CurrentUserId).Select(item => item.Id).FirstOrDefaultAsync();
        if (artisanId is null) return NotFound(new { success = false, message = "Artisan profile not found." });
        if (await _context.PortfolioItems.CountAsync(item => item.ArtisanId == artisanId) >= 6)
            return BadRequest(new { success = false, message = "Your portfolio can contain up to six photos." });
        var uploaded = _fileService.Upload(file, "portfolio", new[] { ".jpg", ".jpeg", ".png", ".webp" }, 5 * 1024 * 1024);
        if (!uploaded.Item1 || uploaded.Item3 is null) return BadRequest(new { success = false, message = uploaded.Item2 });
        var title = Path.GetFileNameWithoutExtension(file.FileName)?.Trim();
        var item = new AidAmena.DAL.Entities.PortfolioItem
        {
            Title = string.IsNullOrWhiteSpace(title) ? "Portfolio work" : title[..Math.Min(title.Length, 200)],
            ImageUrl = uploaded.Item3,
            ArtisanId = artisanId,
            CreatedAt = DateTime.UtcNow
        };
        _context.PortfolioItems.Add(item);
        await _context.SaveChangesAsync();
        return Ok(new { success = true, data = new { item.Id, item.Title, item.ImageUrl } });
    }

    [HttpDelete("/Artisan/Data/portfolio/{id:int}"), ValidateAntiForgeryToken, SessionRole("Artisan")]
    public async Task<IActionResult> DeletePortfolioImage(int id)
    {
        var artisanId = await _context.Artisans.Where(item => item.UserId == CurrentUserId).Select(item => item.Id).FirstOrDefaultAsync();
        var item = await _context.PortfolioItems.FirstOrDefaultAsync(portfolio => portfolio.Id == id && portfolio.ArtisanId == artisanId);
        if (item is null) return NotFound(new { success = false, message = "Portfolio photo not found." });
        var imageUrl = item.ImageUrl;
        _context.PortfolioItems.Remove(item);
        await _context.SaveChangesAsync();
        RemovePortfolioImage(imageUrl);
        return Ok(new { success = true });
    }

    private void RemovePortfolioImage(string? url)
    {
        const string prefix = "/uploads/portfolio/";
        if (string.IsNullOrWhiteSpace(url) || !url.StartsWith(prefix, StringComparison.Ordinal)) return;
        var fileName = Path.GetFileName(url);
        if (string.IsNullOrWhiteSpace(fileName)) return;
        var path = Path.Combine(_environment.WebRootPath, "uploads", "portfolio", fileName);
        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
    }

    [HttpGet("/Artisan/Data/notifications"), SessionRole("Artisan")]
    public async Task<IActionResult> NotificationData()
    {
        var result = await _marketplace.GetNotificationsAsync(CurrentUserId!);
        return Json(new { success = result.Success, data = result.Data });
    }

    [HttpPost("/Artisan/Data/ai/ask"), ValidateAntiForgeryToken, SessionRole("Artisan")]
    public async Task<IActionResult> AskAssistant([FromBody] SectionAssistantRequest model, [FromServices] GeminiAssistantService assistant)
    {
        if (model is null || model.Messages is null || model.Messages.Count == 0 || model.Messages.Count > 12)
            return BadRequest(new { success = false, message = "Send a short question about what you want to find." });
        try
        {
            var result = await assistant.AskAboutSectionAsync("Artisan", CurrentUserId ?? string.Empty,
                model.Page, model.Messages, HttpContext.RequestAborted);
            return Ok(new { success = true, message = result.Message, links = result.Links });
        }
        catch (InvalidOperationException exception) { return StatusCode(503, new { success = false, message = exception.Message }); }
        catch (HttpRequestException exception) { return StatusCode(502, new { success = false, message = exception.Message }); }
        catch (TaskCanceledException) when (!HttpContext.RequestAborted.IsCancellationRequested)
        { return StatusCode(504, new { success = false, message = "The assistant took too long to reply. Please try again." }); }
    }

    [HttpPost("/Artisan/Data/notifications/{id}/read"), ValidateAntiForgeryToken, SessionRole("Artisan")]
    public async Task<IActionResult> MarkNotificationRead(string id)
    {
        var result = await _marketplace.MarkNotificationReadAsync(CurrentUserId!, id);
        return result.Success ? Ok(new { success = true }) : NotFound(new { success = false, message = result.Message });
    }

    [HttpGet("/Artisan/Data/jobs/{id:int}/messages"), SessionRole("Artisan")]
    public async Task<IActionResult> ChatMessages(int id)
    {
        var result = await _marketplace.GetChatMessagesAsync(CurrentUserId!, id);
        return result.Success ? Json(new { success = true, data = result.Data }) : NotFound(new { success = false, message = result.Message });
    }

    [HttpPost("/Artisan/Data/jobs/{id:int}/messages"), ValidateAntiForgeryToken, SessionRole("Artisan")]
    public async Task<IActionResult> SendChatMessage(int id, [FromBody] SendChatMessageDto model)
    {
        var result = await _marketplace.SendChatMessageAsync(CurrentUserId!, id, model.Message);
        return result.Success ? Ok(new { success = true, data = result.Data }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpGet("/Artisan/Data/jobs/{id:int}/additional-costs"), SessionRole("Artisan")]
    public async Task<IActionResult> AdditionalCosts(int id)
    {
        var result = await _marketplace.GetAdditionalCostsAsync(CurrentUserId!, id);
        return result.Success ? Json(new { success = true, data = result.Data }) : NotFound(new { success = false, message = result.Message });
    }

    [HttpPost("/Artisan/Data/jobs/{id:int}/additional-costs"), ValidateAntiForgeryToken, SessionRole("Artisan")]
    public async Task<IActionResult> RequestAdditionalCost(int id, [FromBody] CreateAdditionalCostDto model)
    {
        var result = await _marketplace.RequestAdditionalCostAsync(CurrentUserId!, id, model);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpPost("/Artisan/Data/jobs/{id:int}/photos/{stage}"), ValidateAntiForgeryToken, SessionRole("Artisan")]
    public async Task<IActionResult> UploadJobPhoto(int id, string stage, IFormFile file)
    {
        var uploaded = _fileService.Upload(file, "jobs", new[] { ".jpg", ".jpeg", ".png", ".webp" }, 10 * 1024 * 1024);
        if (!uploaded.Item1 || uploaded.Item3 is null) return BadRequest(new { success = false, message = uploaded.Item2 });
        var result = await _marketplace.AddArtisanJobPhotoAsync(CurrentUserId!, id, stage, uploaded.Item3);
        return result.Success ? Ok(new { success = true, url = uploaded.Item3 }) : BadRequest(new { success = false, message = result.Message });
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

    private IActionResult Show(string page, int? requestId = null)
    {
        var path = Path.Combine(_environment.ContentRootPath, "ProtectedPages", "account-pages", "artisan", ProtectedPages[page]);
        if (!System.IO.File.Exists(path)) return NotFound();

        var name = HtmlEncoder.Default.Encode(HttpContext.Session.GetString("Auth.UserName") ?? "Artisan");
        var email = HtmlEncoder.Default.Encode(HttpContext.Session.GetString("Auth.Email") ?? string.Empty);
        var phone = HtmlEncoder.Default.Encode(HttpContext.Session.GetString("Auth.Phone") ?? string.Empty);
        var profileImage = _context.Users.AsNoTracking().Where(item => item.Id == CurrentUserId).Select(item => item.ProfileImageUrl).FirstOrDefault();
        var artisanBio = page.Equals(nameof(Profile), StringComparison.OrdinalIgnoreCase)
            ? _context.Artisans.AsNoTracking().Where(item => item.UserId == CurrentUserId).Select(item => item.Bio).FirstOrDefault()
            : null;
        var html = System.IO.File.ReadAllText(path)
            .Replace("Mahmoud El-Sayed", name, StringComparison.Ordinal)
            .Replace("Mahmoud", name, StringComparison.Ordinal)
            .Replace("محمود", name, StringComparison.Ordinal);
        if (!string.IsNullOrWhiteSpace(artisanBio))
            html = html.Replace("Professional plumber with 12 years across Greater Cairo. Specialized in pipe leaks, water heaters and renewing water networks in older apartments.", HtmlEncoder.Default.Encode(artisanBio), StringComparison.Ordinal);
        if (!string.IsNullOrWhiteSpace(profileImage))
            html = html.Replace("/account-assets/img/a2.jpg", HtmlEncoder.Default.Encode(profileImage), StringComparison.Ordinal);
        var requestToken = HtmlEncoder.Default.Encode(_antiforgery.GetAndStoreTokens(HttpContext).RequestToken ?? string.Empty);
        html = html.Replace("</head>", $"<meta name=\"csrf-token\" content=\"{requestToken}\"><meta name=\"request-id\" content=\"{requestId?.ToString() ?? string.Empty}\"><meta name=\"account-user-id\" content=\"{HtmlEncoder.Default.Encode(CurrentUserId ?? string.Empty)}\"><meta name=\"account-name\" content=\"{name}\"><meta name=\"account-email\" content=\"{email}\"><meta name=\"account-phone\" content=\"{phone}\"></head>", StringComparison.OrdinalIgnoreCase)
            .Replace("</head>", "<meta name=\"assistant-role\" content=\"Artisan\"><link rel=\"stylesheet\" href=\"/account-assets/css/ai-assistant.css?v=8\"></head>", StringComparison.OrdinalIgnoreCase)
            .Replace("</body>", "<script src=\"/account-assets/js/marketplace.js?v=19\"></script><script src=\"/account-assets/js/ai-assistant.js?v=9\"></script><script src=\"/account-assets/js/page-motion.js?v=4\"></script></body>", StringComparison.OrdinalIgnoreCase);

        if (html.Contains("data-action=\"logout\"", StringComparison.Ordinal))
        {
            const string script = "<script>document.addEventListener('click',function(e){const b=e.target.closest('[data-action=\"logout\"]');if(!b)return;e.preventDefault();e.stopImmediatePropagation();document.getElementById('aidamena-logout-form').submit();},true);</script>";
            html = html.Replace("</body>", $"<form id=\"aidamena-logout-form\" method=\"post\" action=\"/Auth/Logout\" hidden><input type=\"hidden\" name=\"__RequestVerificationToken\" value=\"{requestToken}\"></form>{script}</body>", StringComparison.OrdinalIgnoreCase);
        }
        return Content(html, "text/html; charset=utf-8");
    }
}
