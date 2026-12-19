using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using AidAmena.PL.Filters;
using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.DAL.Database;
using AidAmena.PL.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using System.Text.Encodings.Web;

namespace AidAmena.PL.Controllers;

[SessionRole("Customer")]
public sealed class CustomerController : Controller
{
    private static readonly IReadOnlyDictionary<string, string> Pages = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["Index"] = "home.html",
        ["Home"] = "home.html",
        ["Addresses"] = "addresses.html",
        ["Artisan"] = "artisan.html",
        ["Artisans"] = "artisans.html",
        ["Favorites"] = "favorites.html",
        ["Notifications"] = "notifications.html",
        ["Payment"] = "request-completed.html",
        ["Profile"] = "profile.html",
        ["RequestCompleted"] = "request-completed.html",
        ["RequestNew"] = "request-new.html",
        ["Request"] = "request.html",
        ["Requests"] = "requests.html",
        ["Services"] = "services.html"
    };

    private readonly IWebHostEnvironment _environment;
    private readonly IAntiforgery _antiforgery;
    private readonly IMarketplaceService _marketplace;
    private readonly IFileService _fileService;
    private readonly AidAmenaDbContext _context;
    private readonly StripeCheckoutService _stripe;

    public CustomerController(IWebHostEnvironment environment, IAntiforgery antiforgery, IMarketplaceService marketplace, IFileService fileService, AidAmenaDbContext context, StripeCheckoutService stripe)
    {
        _environment = environment;
        _antiforgery = antiforgery;
        _marketplace = marketplace;
        _fileService = fileService;
        _context = context;
        _stripe = stripe;
    }

    public IActionResult Index() => Show(nameof(Index));
    public IActionResult Home() => Show(nameof(Home));
    public IActionResult Addresses() => Show(nameof(Addresses));
    public IActionResult Artisan() => Show(nameof(Artisan));
    public IActionResult Artisans() => Show(nameof(Artisans));
    public IActionResult Favorites() => Show(nameof(Favorites));
    public IActionResult Notifications() => Show(nameof(Notifications));
    public IActionResult Payment(int? id = null) => Show(nameof(Payment), id);
    public IActionResult Profile() => Show(nameof(Profile));
    public IActionResult RequestCompleted(int? id = null) => Show(nameof(RequestCompleted), id);
    public IActionResult RequestNew() => Show(nameof(RequestNew));
    [ActionName("Request")]
    public IActionResult RequestPage(int? id = null) => Show("Request", id);
    public IActionResult Requests() => Show(nameof(Requests));
    public IActionResult Services() => Show(nameof(Services));

    [HttpPost, ValidateAntiForgeryToken, SessionRole("Customer")]
    public async Task<IActionResult> Favorite(string artisanId)
    {
        var result = await _marketplace.AddFavoriteAsync(CurrentUserId, artisanId);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction("Details", "Artisan", new { id = artisanId });
    }

    [HttpGet("/Customer/Data/addresses")]
    public async Task<IActionResult> AddressData()
    {
        var result = await _marketplace.GetAddressesAsync(CurrentUserId);
        return Json(new { success = result.Success, data = result.Data });
    }

    [HttpPost("/Customer/Data/addresses"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAddress([FromBody] CreateAddressDto model)
    {
        var result = await _marketplace.CreateAddressAsync(CurrentUserId, model);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpPut("/Customer/Data/addresses/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateAddress(int id, [FromBody] CreateAddressDto model)
    {
        var result = await _marketplace.UpdateAddressAsync(CurrentUserId, id, model);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpDelete("/Customer/Data/addresses/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAddress(int id)
    {
        var result = await _marketplace.DeleteAddressAsync(CurrentUserId, id);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpGet("/Customer/Data/request-options")]
    public async Task<IActionResult> RequestFormOptions([FromQuery] string? artisanId)
    {
        var options = await _marketplace.GetRequestFormOptionsAsync(CurrentUserId, artisanId);
        if (!string.IsNullOrWhiteSpace(artisanId) && options.SelectedArtisan is null)
            return NotFound(new { success = false, message = "This artisan is unavailable. Choose another artisan." });
        return Json(options);
    }

    [HttpGet("/Customer/Data/requests")]
    public async Task<IActionResult> RequestData()
    {
        var result = await _marketplace.GetCustomerRequestsAsync(CurrentUserId);
        return Json(new { success = result.Success, data = result.Data });
    }

    [HttpPost("/Customer/Data/requests"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRequest([FromBody] CreateRequestDto model)
    {
        var result = await _marketplace.CreateRequestAsync(CurrentUserId, model);
        return result.Success ? Ok(new { success = true, data = result.Data }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpPost("/Customer/Data/requests/{id:int}/images"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadRequestImage(int id, IFormFile file)
    {
        var uploaded = _fileService.Upload(file, "requests", new[] { ".jpg", ".jpeg", ".png", ".webp" }, 10 * 1024 * 1024);
        if (!uploaded.Item1 || uploaded.Item3 is null) return BadRequest(new { success = false, message = uploaded.Item2 });
        var result = await _marketplace.AddRequestImageAsync(CurrentUserId, id, uploaded.Item3);
        return result.Success ? Ok(new { success = true, url = uploaded.Item3 }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpGet("/Customer/Data/requests/{id:int}")]
    public async Task<IActionResult> RequestData(int id)
    {
        var result = await _marketplace.GetCustomerRequestAsync(CurrentUserId, id);
        return result.Success ? Json(new { success = true, request = result.Data, offers = result.Offers }) : NotFound(new { success = false, message = result.Message });
    }

    [HttpPost("/Customer/Data/requests/{id:int}/payment/checkout"), ValidateAntiForgeryToken]
    public async Task<IActionResult> StartPaymentCheckout(int id, CancellationToken cancellationToken)
    {
        if (!_stripe.IsConfigured)
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { success = false, message = "Stripe checkout is not configured yet. Add the Stripe server key, webhook signing secret, and HTTPS URL (localhost is allowed in Development) in User Secrets." });

        var request = await _context.ServiceRequests.Include(item => item.Payment)
            .Include(item => item.SubCategory)
            .Include(item => item.Customer).ThenInclude(item => item.User)
            .FirstOrDefaultAsync(item => item.Id == id && item.CustomerId == CurrentUserId, cancellationToken);
        if (request is null) return NotFound(new { success = false, message = "Request not found." });
        if (request.Status != "Completed") return BadRequest(new { success = false, message = "Payment is available after the artisan completes the job." });
        if (request.Payment is null || request.Payment.Status == AidAmena.DAL.Enum.PaymentStatus.Success)
            return BadRequest(new { success = false, message = "This request has no unpaid balance." });

        var payment = request.Payment;
        var previousSessionId = payment.MerchantReference;
        if (payment.Status == AidAmena.DAL.Enum.PaymentStatus.Pending && !string.IsNullOrWhiteSpace(payment.MerchantReference))
        {
            var existing = await _stripe.ResumeCheckoutAsync(payment.MerchantReference, cancellationToken);
            if (existing.Success && existing.CheckoutUrl is not null)
                return Ok(new { success = true, checkoutUrl = existing.CheckoutUrl });
            if (!existing.Expired)
                return Conflict(new { success = false, message = existing.Error ?? "The existing Stripe checkout is still being processed." });
            payment.MerchantReference = null;
            payment.ProviderReference = null;
        }

        if (payment.Status == AidAmena.DAL.Enum.PaymentStatus.Failed)
        {
            payment.MerchantReference = null;
            payment.ProviderReference = null;
        }
        payment.Status = AidAmena.DAL.Enum.PaymentStatus.Pending;
        payment.PaymentMethod = AidAmena.DAL.Enum.PaymentMethod.Online;
        await _context.SaveChangesAsync(cancellationToken);
        var checkoutAttempt = string.IsNullOrWhiteSpace(previousSessionId) ? "initial" : previousSessionId;
        var checkout = await _stripe.CreateCheckoutAsync(payment, request, request.Customer.User, checkoutAttempt, cancellationToken);
        if (!checkout.Success || checkout.CheckoutUrl is null)
            return StatusCode(StatusCodes.Status502BadGateway, new { success = false, message = checkout.Error ?? "Could not start checkout." });
        payment.MerchantReference = checkout.SessionId;
        payment.ProviderReference = checkout.PaymentIntentId;
        await _context.SaveChangesAsync(cancellationToken);
        return Ok(new { success = true, checkoutUrl = checkout.CheckoutUrl });
    }

    [HttpPost("/Customer/Data/requests/{id:int}/payment/cash"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SelectCashPayment(int id, CancellationToken cancellationToken)
    {
        var request = await _context.ServiceRequests.Include(item => item.Payment)
            .FirstOrDefaultAsync(item => item.Id == id && item.CustomerId == CurrentUserId, cancellationToken);
        if (request is null) return NotFound(new { success = false, message = "Request not found." });
        if (request.Status != "Completed") return BadRequest(new { success = false, message = "Cash payment can be recorded after the artisan completes the job." });
        if (request.Payment is null || request.Payment.Status != AidAmena.DAL.Enum.PaymentStatus.Pending)
            return BadRequest(new { success = false, message = "There is no pending payment for this request." });
        request.Payment.PaymentMethod = AidAmena.DAL.Enum.PaymentMethod.Cash;
        request.Payment.MerchantReference = null;
        request.Payment.ProviderReference = null;
        await _context.SaveChangesAsync(cancellationToken);
        return Ok(new { success = true, message = "Cash selected. Ask the artisan or support to confirm receipt after payment." });
    }

    [HttpPost("/Customer/Data/offers/{offerId:int}/accept"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AcceptOffer(int offerId)
    {
        var result = await _marketplace.AcceptOfferAsync(CurrentUserId, offerId);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpPost("/Customer/Data/requests/{id:int}/cancel"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelRequest(int id)
    {
        var result = await _marketplace.CancelRequestAsync(CurrentUserId, id);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpPost("/Customer/Data/reviews"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateReview([FromBody] CreateReviewDto model)
    {
        var result = await _marketplace.CreateReviewAsync(CurrentUserId, model);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpPost("/Customer/Data/complaints"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateComplaint([FromBody] CreateComplaintDto model)
    {
        var result = await _marketplace.CreateComplaintAsync(CurrentUserId, model);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpGet("/Customer/Data/notifications")]
    public async Task<IActionResult> NotificationsData()
    {
        var result = await _marketplace.GetNotificationsAsync(CurrentUserId);
        return Json(new { success = result.Success, data = result.Data });
    }

    [HttpGet("/Customer/Data/favorites")]
    public async Task<IActionResult> FavoriteData() => Json(await _marketplace.GetFavoritesAsync(CurrentUserId));

    [HttpPost("/Customer/Data/favorites/{artisanId}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddFavorite(string artisanId)
    {
        var result = await _marketplace.AddFavoriteAsync(CurrentUserId, artisanId);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpDelete("/Customer/Data/favorites/{artisanId}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveFavorite(string artisanId)
    {
        var result = await _marketplace.RemoveFavoriteAsync(CurrentUserId, artisanId);
        return result.Success ? Ok(new { success = true, message = result.Message }) : NotFound(new { success = false, message = result.Message });
    }

    [HttpGet("/Customer/Data/requests/{id:int}/messages")]
    public async Task<IActionResult> ChatMessages(int id)
    {
        var result = await _marketplace.GetChatMessagesAsync(CurrentUserId, id);
        return result.Success ? Json(new { success = true, data = result.Data }) : NotFound(new { success = false, message = result.Message });
    }

    [HttpPost("/Customer/Data/requests/{id:int}/messages"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SendChatMessage(int id, [FromBody] SendChatMessageDto model)
    {
        var result = await _marketplace.SendChatMessageAsync(CurrentUserId, id, model.Message);
        return result.Success ? Ok(new { success = true, data = result.Data }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpGet("/Customer/Data/requests/{id:int}/additional-costs")]
    public async Task<IActionResult> AdditionalCosts(int id)
    {
        var result = await _marketplace.GetAdditionalCostsAsync(CurrentUserId, id);
        return result.Success ? Json(new { success = true, data = result.Data }) : NotFound(new { success = false, message = result.Message });
    }

    [HttpPost("/Customer/Data/additional-costs/{id:int}/decision"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DecideAdditionalCost(int id, [FromBody] AdditionalCostDecisionDto model)
    {
        var result = await _marketplace.DecideAdditionalCostAsync(CurrentUserId, id, model);
        return result.Success ? Ok(new { success = true }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpPost("/Customer/Data/notifications/{id}/read"), ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkNotificationRead(string id)
    {
        var result = await _marketplace.MarkNotificationReadAsync(CurrentUserId, id);
        return result.Success ? Ok(new { success = true }) : NotFound(new { success = false, message = result.Message });
    }

    [HttpPost("/Customer/Data/profile"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto model)
    {
        var result = await _marketplace.UpdateProfileAsync(CurrentUserId, model);
        return result.Success ? Ok(new { success = true, message = result.Message }) : BadRequest(new { success = false, message = result.Message });
    }

    [HttpPost("/Customer/Data/profile-image"), ValidateAntiForgeryToken]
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

    [HttpPost("/Customer/Data/delete-account"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMyAccount()
    {
        var user = await _context.Users.FirstOrDefaultAsync(item => item.Id == CurrentUserId && item.Role == "Customer");
        if (user is null) return NotFound(new { success = false, message = "Account not found." });
        var oldImage = user.ProfileImageUrl;
        user.Name = "Deleted account";
        user.Email = $"deleted-{Guid.NewGuid():N}@invalid.local";
        user.Phone = string.Empty;
        user.PasswordHash = Guid.NewGuid().ToString("N");
        user.ProfileImageUrl = null;
        user.Stauts = "Deleted";
        var customer = await _context.Customers.FirstOrDefaultAsync(item => item.Id == user.Id);
        if (customer is not null) customer.HomeVillageId = null;
        var addresses = await _context.Addresses.Where(item => item.UserId == user.Id).ToListAsync();
        foreach (var address in addresses) { address.Label = "Removed"; address.Street = "Removed"; address.Building = null; address.Apartment = null; address.Latitude = null; address.Longitude = null; }
        await _context.SaveChangesAsync();
        RemoveProfileImage(oldImage);
        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync("ApplicationCookie");
        return Ok(new { success = true, redirectUrl = Url.Action("CustomerLogin", "Auth") });
    }

    [HttpPost("/Customer/Data/ai/find-artisan"), ValidateAntiForgeryToken]
    public async Task<IActionResult> FindArtisanWithAi([FromBody] AssistantChatRequest model, [FromServices] GeminiAssistantService assistant)
    {
        if (model.Messages is null || model.Messages.Count == 0 || model.Messages.Count > 12)
            return BadRequest(new { success = false, message = "Send a short message about the service and area you need." });

        try
        {
            var result = await assistant.FindArtisansAsync(model.Messages, HttpContext.RequestAborted);
            return Ok(new { success = result.Success, message = result.Message, matches = result.Matches });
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

    [HttpPost("/Customer/Data/ai/ask"), ValidateAntiForgeryToken]
    public Task<IActionResult> AskAssistant([FromBody] SectionAssistantRequest model, [FromServices] GeminiAssistantService assistant) =>
        AskAssistantCore(model, assistant);

    private async Task<IActionResult> AskAssistantCore(SectionAssistantRequest model, GeminiAssistantService assistant)
    {
        if (model is null || model.Messages is null || model.Messages.Count == 0 || model.Messages.Count > 12)
            return BadRequest(new { success = false, message = "Send a short question about what you want to find." });
        try
        {
            var result = await assistant.AskAboutSectionAsync("Customer", CurrentUserId, model.Page, model.Messages, HttpContext.RequestAborted);
            return Ok(new { success = true, message = result.Message, links = result.Links });
        }
        catch (InvalidOperationException exception) { return StatusCode(503, new { success = false, message = exception.Message }); }
        catch (HttpRequestException exception) { return StatusCode(502, new { success = false, message = exception.Message }); }
        catch (TaskCanceledException) when (!HttpContext.RequestAborted.IsCancellationRequested)
        { return StatusCode(504, new { success = false, message = "The assistant took too long to reply. Please try again." }); }
    }

    private string CurrentUserId => HttpContext.Session.GetString("Auth.UserId") ?? string.Empty;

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
        if (!string.Equals(HttpContext.Session.GetString("Auth.Role"), "Customer", StringComparison.OrdinalIgnoreCase))
            return RedirectToAction("CustomerLogin", "Auth");

        var path = Path.Combine(_environment.ContentRootPath, "ProtectedPages", "account-pages", "customer", Pages[page]);
        if (!System.IO.File.Exists(path)) return NotFound();

        var html = System.IO.File.ReadAllText(path);
        var name = HtmlEncoder.Default.Encode(HttpContext.Session.GetString("Auth.UserName") ?? "Customer");
        var email = HtmlEncoder.Default.Encode(HttpContext.Session.GetString("Auth.Email") ?? string.Empty);
        var phone = HtmlEncoder.Default.Encode(HttpContext.Session.GetString("Auth.Phone") ?? string.Empty);
        var profileImage = _context.Users.AsNoTracking().Where(item => item.Id == CurrentUserId).Select(item => item.ProfileImageUrl).FirstOrDefault();

        if (Pages[page] == "home.html")
            html = html.Replace("Good evening, Nour", $"Good evening, {name}", StringComparison.Ordinal)
                       .Replace("مساء الخير، نور", $"مساء الخير، {name}", StringComparison.Ordinal);
        if (Pages[page] == "profile.html")
            html = html.Replace("Nour Abdallah", name, StringComparison.Ordinal)
                       .Replace("nour.abdallah@example.com", email, StringComparison.Ordinal)
                       .Replace("0100 123 4567", phone, StringComparison.Ordinal);
        if (!string.IsNullOrWhiteSpace(profileImage))
            html = html.Replace("/account-assets/img/c1.jpg", HtmlEncoder.Default.Encode(profileImage), StringComparison.Ordinal);

        html = InjectMarketplaceRuntime(html, requestId);
        return Content(AddLogoutForm(html), "text/html; charset=utf-8");
    }

    private string InjectMarketplaceRuntime(string html, int? requestId)
    {
        var token = _antiforgery.GetAndStoreTokens(HttpContext).RequestToken ?? string.Empty;
        var meta = $"<meta name=\"assistant-role\" content=\"Customer\"><meta name=\"csrf-token\" content=\"{HtmlEncoder.Default.Encode(token)}\"><meta name=\"request-id\" content=\"{requestId?.ToString() ?? string.Empty}\"><meta name=\"account-user-id\" content=\"{HtmlEncoder.Default.Encode(CurrentUserId)}\">";
        html = html.Replace("</head>", meta + "<link rel=\"stylesheet\" href=\"/account-assets/css/ai-assistant.css?v=8\"></head>", StringComparison.OrdinalIgnoreCase);
        return html.Replace("</body>", "<script src=\"/account-assets/js/marketplace.js?v=22\"></script><script src=\"/account-assets/js/ai-assistant.js?v=9\"></script><script src=\"/account-assets/js/page-motion.js?v=4\"></script></body>", StringComparison.OrdinalIgnoreCase);
    }

    private string AddLogoutForm(string html)
    {
        if (!html.Contains("data-action=\"logout\"", StringComparison.Ordinal)) return html;

        var tokens = _antiforgery.GetAndStoreTokens(HttpContext);
        var requestToken = HtmlEncoder.Default.Encode(tokens.RequestToken ?? string.Empty);
        const string script = "<script>document.addEventListener('click',function(e){const b=e.target.closest('[data-action=\"logout\"]');if(!b)return;e.preventDefault();e.stopImmediatePropagation();document.getElementById('aidamena-logout-form').submit();},true);</script>";
        var logoutForm = $"<form id=\"aidamena-logout-form\" method=\"post\" action=\"/Auth/Logout\" hidden><input type=\"hidden\" name=\"__RequestVerificationToken\" value=\"{requestToken}\"></form>{script}";
        return html.Replace("</body>", logoutForm + "</body>", StringComparison.OrdinalIgnoreCase);
    }
}
