using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TimeChatApp.Models;

namespace TimeChatApp.Controllers
{
    // ================== Home Controller ==================
    // Controller responsible for rendering general pages like Home, Privacy, and Error
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        // ================== Constructor ==================
        // Injects the logger service for logging information and errors
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // ================== Index Action ==================
        // Returns the main landing page of the application
        public IActionResult Index()
        {
            return View();
        }

        // ================== Privacy Action ==================
        // Returns the Privacy page view
        public IActionResult Privacy()
        {
            return View();
        }

        // ================== Error Action ==================
        // Returns the Error page view with error details
        // ResponseCache attribute disables caching for error responses
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
