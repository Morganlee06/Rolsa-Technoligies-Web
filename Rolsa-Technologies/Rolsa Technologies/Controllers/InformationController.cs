using Microsoft.AspNetCore.Mvc;

namespace Rolsa_Technologies.Controllers
{
    public class InformationController : Controller
    {
        // GET: Information/GreenEnergy
        public IActionResult GreenEnergy() // Loads the Green Energy page
        {
            return View(); // Returns the Green Energy view
        }

        // GET: Information/ReduceFootprint
        public IActionResult ReduceFootprint() // Loads the Reduce Footprint page
        {
            return View(); // Returns the Reduce Footprint view
        }
    }
}
