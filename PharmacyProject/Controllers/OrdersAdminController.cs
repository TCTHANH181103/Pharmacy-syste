using ApplicationLayer.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace PharmacyProject.Controllers
{
    // Use Admin layout in views
    public class OrdersAdminController : Controller
    {
        private readonly IOrderService _orderService;

        public OrdersAdminController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? status, string? q, string sort = "date_desc")
        {
            var data = await _orderService.AdminListAsync(status, q, sort);
            ViewBag.Status = status;
            ViewBag.Q = q;
            ViewBag.Sort = sort;
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var detail = await _orderService.AdminDetailAsync(id);
            if (detail == null) return RedirectToAction(nameof(Index));
            return View(detail);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                TempData["ErrorMessage"] = "Trạng thái không hợp lệ.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var ok = await _orderService.UpdateStatusAsync(id, status);
            TempData[ok ? "SuccessMessage" : "ErrorMessage"] = ok ? "Cập nhật trạng thái thành công." : "Không thể cập nhật trạng thái.";
            return RedirectToAction(nameof(Index));
        }
    }
}


