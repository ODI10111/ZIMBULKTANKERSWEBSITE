using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ZIMBULKTANKERS.Models;

namespace ZIMBULKTANKERS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult SouthAfrica()
        {
            return View();
        }

        public ActionResult Zimbabwe()
        {
            return View();
        }

        public ActionResult Certifications()
        {
            return View();
        }

        public ActionResult Memberships()
        {
            return View();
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
