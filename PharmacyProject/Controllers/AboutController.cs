using Microsoft.AspNetCore.Mvc;

namespace PharmacyProject.Controllers
{
    public class AboutController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}




