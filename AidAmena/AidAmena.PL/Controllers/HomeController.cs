using AidAmena.PL.Models;
using AidAmena.PL.Models.ViewModels.Home;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AidAmena.PL.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View(new HomePageViewModel
            {
                CustomerLoginUrl = Url.Action("CustomerLogin", "Auth") ?? "/Auth/CustomerLogin",
                CustomerRegisterUrl = Url.Action("CustomerRegister", "Auth") ?? "/Auth/CustomerRegister",
                ArtisanLoginUrl = Url.Action("ArtisanLogin", "Auth") ?? "/Auth/ArtisanLogin",
                ArtisanRegisterUrl = Url.Action("ArtisanRegister", "Auth") ?? "/Auth/ArtisanRegister"
            });
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
