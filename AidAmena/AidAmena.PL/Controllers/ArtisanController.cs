using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;

namespace AidAmena.PL.Controllers;

public sealed class ArtisanController : Controller
{
    private static readonly IReadOnlyDictionary<string, string> Pages = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["Index"] = "dashboard.html",
        ["Dashboard"] = "dashboard.html",
        ["Available"] = "available.html",
        ["Earnings"] = "earnings.html",
        ["Job"] = "job.html",
        ["Jobs"] = "jobs.html",
        ["Notifications"] = "notifications.html",
        ["Profile"] = "profile.html",
        ["Schedule"] = "schedule.html"
    };

    private readonly IWebHostEnvironment _environment;
    private readonly IAntiforgery _antiforgery;

    public ArtisanController(IWebHostEnvironment environment, IAntiforgery antiforgery)
    {
        _environment = environment;
        _antiforgery = antiforgery;
    }

    public IActionResult Index() => Show(nameof(Index));
    public IActionResult Dashboard() => Show(nameof(Dashboard));
    public IActionResult Available() => Show(nameof(Available));
    public IActionResult Earnings() => Show(nameof(Earnings));
    public IActionResult Job() => Show(nameof(Job));
    public IActionResult Jobs() => Show(nameof(Jobs));
    public IActionResult Notifications() => Show(nameof(Notifications));
    public IActionResult Profile() => Show(nameof(Profile));
    public IActionResult Schedule() => Show(nameof(Schedule));

    private IActionResult Show(string page)
    {
        if (!string.Equals(HttpContext.Session.GetString("Auth.Role"), "Artisan", StringComparison.OrdinalIgnoreCase))
            return RedirectToAction("ArtisanLogin", "Auth");

        var path = Path.Combine(_environment.WebRootPath, "account-pages", "artisan", Pages[page]);
        if (!System.IO.File.Exists(path)) return NotFound();

        var html = System.IO.File.ReadAllText(path);
        var name = HtmlEncoder.Default.Encode(HttpContext.Session.GetString("Auth.UserName") ?? "Artisan");
        html = html.Replace("Mahmoud El-Sayed", name, StringComparison.Ordinal)
                   .Replace("Mahmoud", name, StringComparison.Ordinal)
                   .Replace("محمود", name, StringComparison.Ordinal);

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
