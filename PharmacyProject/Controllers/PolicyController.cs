using Microsoft.AspNetCore.Mvc;

namespace PharmacyProject.Controllers
{
    public class PolicyController : Controller
    {
        [HttpGet]
        public IActionResult PurchaseGuide()
        {
            return View(); // uses Views/Policy/PurchaseGuide.cshtml
        }

        [HttpGet]
        public IActionResult Shipping()
        {
            return View(); // uses Views/Policy/Shipping.cshtml
        }

        [HttpGet]
        public IActionResult Payment()
        {
            return View(); // uses Views/Policy/Payment.cshtml
        }

        [HttpGet]
        public IActionResult Warranty()
        {
            return View(); // uses Views/Policy/Warranty.cshtml
        }

        [HttpGet]
        public IActionResult Privacy()
        {
            return View(); // uses Views/Policy/Privacy.cshtml
        }
    }
}


