using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using AidAmena.PL.Filters;
using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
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

    public CustomerController(IWebHostEnvironment environment, IAntiforgery antiforgery, IMarketplaceService marketplace)
    {
        _environment = environment;
        _antiforgery = antiforgery;
        _marketplace = marketplace;
    }

    public IActionResult Index() => Show(nameof(Index));
    public IActionResult Home() => Show(nameof(Home));
    public IActionResult Addresses() => Show(nameof(Addresses));
    public IActionResult Artisan() => Show(nameof(Artisan));
    public IActionResult Artisans() => Show(nameof(Artisans));
    public IActionResult Favorites() => Show(nameof(Favorites));
    public IActionResult Notifications() => Show(nameof(Notifications));
    public IActionResult Profile() => Show(nameof(Profile));
    public IActionResult RequestCompleted(int? id = null) => Show(nameof(RequestCompleted), id);
    public IActionResult RequestNew() => Show(nameof(RequestNew));
    [ActionName("Request")]
    public IActionResult RequestPage(int? id = null) => Show("Request", id);
    public IActionResult Requests() => Show(nameof(Requests));
    public IActionResult Services() => Show(nameof(Services));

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
    public async Task<IActionResult> RequestFormOptions() => Json(await _marketplace.GetRequestFormOptionsAsync(CurrentUserId));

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

    [HttpGet("/Customer/Data/requests/{id:int}")]
    public async Task<IActionResult> RequestData(int id)
    {
        var result = await _marketplace.GetCustomerRequestAsync(CurrentUserId, id);
        return result.Success ? Json(new { success = true, request = result.Data, offers = result.Offers }) : NotFound(new { success = false, message = result.Message });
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

    private string CurrentUserId => HttpContext.Session.GetString("Auth.UserId") ?? string.Empty;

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

        if (Pages[page] == "home.html")
            html = html.Replace("Good evening, Nour", $"Good evening, {name}", StringComparison.Ordinal)
                       .Replace("مساء الخير، نور", $"مساء الخير، {name}", StringComparison.Ordinal);
        if (Pages[page] == "profile.html")
            html = html.Replace("Nour Abdallah", name, StringComparison.Ordinal)
                       .Replace("nour.abdallah@example.com", email, StringComparison.Ordinal)
                       .Replace("0100 123 4567", phone, StringComparison.Ordinal);

        html = InjectMarketplaceRuntime(html, requestId);
        return Content(AddLogoutForm(html), "text/html; charset=utf-8");
    }

    private string InjectMarketplaceRuntime(string html, int? requestId)
    {
        var token = _antiforgery.GetAndStoreTokens(HttpContext).RequestToken ?? string.Empty;
        var meta = $"<meta name=\"csrf-token\" content=\"{HtmlEncoder.Default.Encode(token)}\"><meta name=\"request-id\" content=\"{requestId?.ToString() ?? string.Empty}\">";
        html = html.Replace("</head>", meta + "</head>", StringComparison.OrdinalIgnoreCase);
        return html.Replace("</body>", "<script src=\"/account-assets/js/marketplace.js\"></script></body>", StringComparison.OrdinalIgnoreCase);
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
