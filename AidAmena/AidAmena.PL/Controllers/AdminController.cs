using Microsoft.AspNetCore.Mvc;

namespace AidAmena.PL.Controllers
{
    public class AdminController : Controller
    {
        private readonly IWebHostEnvironment _environment;

        public AdminController(IWebHostEnvironment environment) => _environment = environment;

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

        private IActionResult Show(string page)
        {
            if (!string.Equals(HttpContext.Session.GetString("Auth.Role"), "Admin", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("CustomerLogin", "Auth");

            var path = Path.Combine(_environment.WebRootPath, "admin-pages", Pages[page]);
            if (!System.IO.File.Exists(path)) return NotFound();
            return Content(System.IO.File.ReadAllText(path), "text/html; charset=utf-8");
        }
    }
}
