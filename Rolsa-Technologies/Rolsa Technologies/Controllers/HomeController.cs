using System.Diagnostics; // Used for getting the current activity ID
using Microsoft.AspNetCore.Mvc; // Provides controller features
using Rolsa_Technologies.Models; // Imports the models from the project

namespace Rolsa_Technologies.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger; // Logger for recording messages

        public HomeController(ILogger<HomeController> logger) // Constructor to set the logger
        {
            _logger = logger;
        }

        public IActionResult Index() // Loads the homepage
        {
            return View(); // Returns the Index view
        }

        public IActionResult Privacy() // Loads the privacy policy page
        {
            return View(); // Returns the Privacy view
        }

        public IActionResult Accessibilty() // Loads the accessibility page
        {
            return View(); // Returns the Accessibility view
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)] // Stops browser caching
        public IActionResult Error() // Loads the error page if something goes wrong
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }); // Shows the error with request ID
        }
    }
}
