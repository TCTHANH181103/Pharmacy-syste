using ApplicationLayer.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyProject.Models.Helper;
using System.Security.Claims;

namespace PharmacyProject.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IVoucherService _voucherService;

        private const string S_VOUCHER_CODE = "VoucherCode";
        private const string S_VOUCHER_PERCENT = "VoucherPercent";

        public CartController(ICartService cartService, IVoucherService voucherService)
        {
            _cartService = cartService;
            _voucherService = voucherService;
        }
        // ===== Helper: lấy UserId từ Session =====
        private int? CurrentUserId()
        {
            var s = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrWhiteSpace(s)) return null;
            return int.TryParse(s, out var id) ? id : null;
        }
        private IActionResult RequireLoginRedirect(string? returnUrl = null)
        {
            TempData["Error"] = "Bạn cần đăng nhập để thực hiện chức năng này!";
            // Điều hướng về trang đăng nhập, có thể kèm returnUrl tuỳ bạn
            return RedirectToAction("Login", "Auth", new { returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId, int quantity = 1, string? returnUrl = null)
        {
            var uid = CurrentUserId();
            if (uid is null) return RequireLoginRedirect(returnUrl);

            await _cartService.AddItemAsync(uid.Value, productId, quantity);
            TempData["Success"] = "Đã thêm sản phẩm vào giỏ hàng.";

            if (!string.IsNullOrWhiteSpace(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var uid = CurrentUserId();
            if (uid is null)
            {
                TempData["Error"] = "Bạn cần đăng nhập để thực hiện chức năng này.";
                return RequireLoginRedirect(Url.Action(nameof(Index), "Cart"));
            }
            var cart = await _cartService.GetCurrentAsync(uid.Value);

            // lấy voucher đang áp dụng từ session
            var code = HttpContext.Session.GetString(S_VOUCHER_CODE);
            var percent = HttpContext.Session.GetDecimal(S_VOUCHER_PERCENT) ?? 0m;

            var discount = Math.Max(0, Math.Round(cart.Total * percent / 100m, 0));
            var final = Math.Max(0, cart.Total - discount);

            ViewBag.AppliedCode = code;
            ViewBag.AppliedPercent = percent;
            ViewBag.DiscountAmount = discount;
            ViewBag.FinalAmount = final;

            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Remove(int productId)
        {
            var uid = CurrentUserId();
            if (uid is null) return RequireLoginRedirect(Url.Action(nameof(Index), "Cart"));

            await _cartService.RemoveItemAsync(uid.Value, productId);
            TempData["Success"] = "Đã xoá sản phẩm khỏi giỏ.";
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Clear()
        {
            var uid = CurrentUserId();
            if (uid is null) return RequireLoginRedirect(Url.Action(nameof(Index), "Cart"));

            await _cartService.ClearAsync(uid.Value);
            TempData["Success"] = "Đã xoá toàn bộ giỏ hàng.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeQty(int productId, string op)
        {
            var uid = CurrentUserId();
            if (uid is null) return RequireLoginRedirect(Url.Action(nameof(Index), "Cart"));

            await _cartService.ChangeQtyAsync(uid.Value, productId, op);
            return RedirectToAction(nameof(Index));
        }

        // POST /Cart/ApplyVoucher
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyVoucher(string code)
        {
            var uid = CurrentUserId();
            if (uid is null) return RequireLoginRedirect(Url.Action(nameof(Index), "Cart"));

            var v = await _voucherService.ValidateByCodeAsync(code?.Trim() ?? "");
            if (v == null)
            {
                TempData["Error"] = "Mã giảm giá không hợp lệ hoặc đã hết hạn.";
                // xóa trạng thái cũ (nếu có)
                HttpContext.Session.Remove(S_VOUCHER_CODE);
                HttpContext.Session.Remove(S_VOUCHER_PERCENT);
            }
            else
            {
                HttpContext.Session.SetString(S_VOUCHER_CODE, v.VoucherCode);
                HttpContext.Session.SetDecimal(S_VOUCHER_PERCENT, v.DiscountPercent);
                TempData["Success"] = $"Áp dụng mã {v.VoucherCode} (-{v.DiscountPercent}%).";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST /Cart/RemoveVoucher
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveVoucher()
        {
            HttpContext.Session.Remove(S_VOUCHER_CODE);
            HttpContext.Session.Remove(S_VOUCHER_PERCENT);
            TempData["Success"] = "Đã huỷ áp dụng mã giảm giá.";
            return RedirectToAction(nameof(Index));
        }
    }
}
