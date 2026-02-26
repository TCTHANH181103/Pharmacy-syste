using ApplicationLayer.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PharmacyProject.Controllers
{
    public class FavoriteController : Controller
    {
        private readonly IWishListService _wishService;

        public FavoriteController(IWishListService wishService)
        {
            _wishService = wishService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out var userId))
            {
                TempData["Error"] = "Bạn cần đăng nhập để thực hiện chức năng này!";
                return RedirectToAction("Login", "Auth", new { returnUrl = Url.Action(nameof(Index), "Favorite") });
            }
            var items = await _wishService.GetFavoritesAsync(userId);
            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int productId, string? returnUrl = null)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out var userId))
            {
                return RedirectToAction("Login", "Auth", new { returnUrl = returnUrl ?? Url.Action(nameof(Index), "Favorite") });
            }
            await _wishService.ToggleAsync(userId, productId);
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction(nameof(Index));
        }
    }
}






