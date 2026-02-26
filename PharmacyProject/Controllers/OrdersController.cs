using ApplicationLayer.Services.Interfaces;
using CloudinaryDotNet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PharmacyProject.Controllers
{
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        private bool TryGetCurrentUserId(out int userId)
        {
            userId = 0;
            var idString = HttpContext.Session.GetString("UserId");
            return !string.IsNullOrEmpty(idString) && int.TryParse(idString, out userId);
        }

        [HttpGet]
        public async Task<IActionResult> History(string? search, string sort = "date_desc", string? status = null)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                TempData["Error"] = "Bạn cần đăng nhập để thực hiện chức năng này.";
                return RedirectToAction("Login", "Auth");
            }

            var orders = await _orderService.GetHistoryAsync(userId, search, sort, status);
            ViewBag.search = search;
            ViewBag.Sort = sort;
            ViewBag.Status = status;
            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return RedirectToAction("Login", "Auth");
            }

            var detail = await _orderService.GetDetailAsync(userId, id);
            if (detail == null)
            {
                return RedirectToAction(nameof(History));
            }
            return View(detail);
        }
    }
}


