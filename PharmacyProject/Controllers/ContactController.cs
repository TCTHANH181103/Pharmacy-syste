using Microsoft.AspNetCore.Mvc;
using PharmacyProject.Models.ViewModels;

namespace PharmacyProject.Controllers
{
    public class ContactController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new ContactViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(ContactViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            TempData["ContactSuccess"] = "Cảm ơn bạn! Chúng tôi đã nhận được liên hệ và sẽ phản hồi sớm.";
            ModelState.Clear();
            return View(new ContactViewModel());
        }
    }
}




