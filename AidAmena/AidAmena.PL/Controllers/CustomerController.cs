using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;

namespace AidAmena.PL.Controllers;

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

    public CustomerController(IWebHostEnvironment environment, IAntiforgery antiforgery)
    {
        _environment = environment;
        _antiforgery = antiforgery;
    }

    public IActionResult Index() => Show(nameof(Index));
    public IActionResult Home() => Show(nameof(Home));
    public IActionResult Addresses() => Show(nameof(Addresses));
    public IActionResult Artisan() => Show(nameof(Artisan));
    public IActionResult Artisans() => Show(nameof(Artisans));
    public IActionResult Favorites() => Show(nameof(Favorites));
    public IActionResult Notifications() => Show(nameof(Notifications));
    public IActionResult Profile() => Show(nameof(Profile));
    public IActionResult RequestCompleted() => Show(nameof(RequestCompleted));
    public IActionResult RequestNew() => Show(nameof(RequestNew));
    [ActionName("Request")]
    public IActionResult RequestPage() => Show("Request");
    public IActionResult Requests() => Show(nameof(Requests));
    public IActionResult Services() => Show(nameof(Services));

    private IActionResult Show(string page)
    {
        if (!string.Equals(HttpContext.Session.GetString("Auth.Role"), "Customer", StringComparison.OrdinalIgnoreCase))
            return RedirectToAction("CustomerLogin", "Auth");

        var path = Path.Combine(_environment.WebRootPath, "account-pages", "customer", Pages[page]);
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

        return Content(AddLogoutForm(html), "text/html; charset=utf-8");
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
