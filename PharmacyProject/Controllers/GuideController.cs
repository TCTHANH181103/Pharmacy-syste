using Microsoft.AspNetCore.Mvc;

namespace PharmacyProject.Controllers
{
    // Kept for backward-compatibility: redirect to /Policy/PurchaseGuide
    public class GuideController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("PurchaseGuide", "Policy");
        }
    }
}


