using ApplicationLayer.DTO;
using ApplicationLayer.Services.Implementations;
using ApplicationLayer.Services.Interfaces;
using CloudinaryDotNet.Core;
using EmailServices.Models;
using EmailServices.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PharmacyProject.Models.ViewModels;
using System.Text;

namespace PharmacyProject.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IVoucherService _voucherService;
        private readonly ICheckoutService _checkoutService;
        private readonly IAccountService _accountService;
       
        private readonly IStripeService _stripeService;
        private readonly IConfiguration _config;
        private readonly IEmailService _emailService;

        public CheckoutController(ICartService cartService, IVoucherService voucherService, ICheckoutService checkoutService,IAccountService accountService, IStripeService stripeService, IConfiguration configuration, IEmailService emailService)
        {
            _cartService = cartService;
            _voucherService = voucherService;
            _checkoutService = checkoutService;
            _accountService = accountService;
            _stripeService = stripeService;
            _config = configuration;
            _emailService = emailService;
        }
        private static List<string> MissingFields(UserDTO? u)
        {
            var miss = new List<string>();
            if (u == null) { miss.Add("hồ sơ"); return miss; }
            if (string.IsNullOrWhiteSpace(u.FullName)) miss.Add("Họ và tên");
            if (string.IsNullOrWhiteSpace(u.Phone)) miss.Add("Số điện thoại");
            if (string.IsNullOrWhiteSpace(u.Address)) miss.Add("Địa chỉ");
            return miss;
        }

        private IActionResult RedirectToProfileForCompletion(List<string> missing)
        {
            TempData["Error"] = "Vui lòng bổ sung thông tin: " + string.Join(", ", missing) + ".";
            // trả về Profile kèm returnUrl để sau khi cập nhật xong quay lại Checkout
            var ret = Url.Action(nameof(Index), "Checkout");
            return RedirectToAction("Index", "Profile", new { returnUrl = ret });
        }

        private int? CurrentUserId()
        {
            var s = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrWhiteSpace(s)) return null;
            return int.TryParse(s, out var id) ? id : null;
        }

        private const string S_VOUCHER_CODE = "VoucherCode";
        private const string S_VOUCHER_PERCENT = "VoucherPercent";

        //private (decimal fee, bool free) CalcShip(decimal sub) => sub >= 300_000m ? (0m, true) : (30_000m, false);

        [HttpGet]
        [Authorize(Policy = "CustomerOnly")]
        public async Task<IActionResult> Index()
        {
            var uid = CurrentUserId();
            if (uid is null) return RedirectToAction("Login", "Auth", new { returnUrl = Url.Action(nameof(Index), "Checkout") });

            // 1) chặn nếu profile thiếu
            var profile = await _accountService.FindUserByIdAsync(uid.Value); // trả về UserDTO (FullName/Phone/Address)
            var missing = MissingFields(profile);
            if (missing.Count > 0) return RedirectToProfileForCompletion(missing);

            var cart = await _cartService.GetCurrentAsync(uid.Value);
            if (cart.Items.Count == 0)
            {
                TempData["Error"] = "Giỏ hàng đang trống.";
                return RedirectToAction("Index", "Cart");
            }

            var sub = cart.Total;

            var code = HttpContext.Session.GetString(S_VOUCHER_CODE);
            decimal percent = 0m;

            var pInt = HttpContext.Session.GetInt32(S_VOUCHER_PERCENT);
            if (pInt.HasValue) percent = pInt.Value;

            if (!string.IsNullOrWhiteSpace(code))
            {
                var v = await _voucherService.ValidateByCodeAsync(code);
                if (v != null) percent = v.DiscountPercent; else { code = null; percent = 0m; }
            }

            var discount = Math.Max(0, Math.Round(sub * percent / 100m, 0, MidpointRounding.AwayFromZero));
            var grand = Math.Max(0, sub - discount);

            var vm = new CheckoutViewModel
            {
                Cart = cart,
                SubTotal = sub,
                DiscountAmount = discount,
                GrandTotal = grand,
                VoucherCode = code,
                VoucherPercent = percent,

                FullName = profile.FullName!,
                Phone = profile.Phone!,
                Address = profile.Address!,
                Notes = string.Empty,
                PaymentMethod = "COD"
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CustomerOnly")]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel form)
        {
            var uid = CurrentUserId();
            if (uid is null) return RedirectToAction("Login", "Auth", new { returnUrl = Url.Action(nameof(Index), "Checkout") });

            // CHẶN LẦN NỮA Ở POST (tránh bypass)
            var profile = await _accountService.FindUserByIdAsync(uid.Value);
            var missing = MissingFields(profile);
            if (missing.Count > 0) return RedirectToProfileForCompletion(missing);

            // Lấy voucher hiện tại từ session & re-validate
            var code = HttpContext.Session.GetString(S_VOUCHER_CODE);
            decimal percent = 0m;
            var pInt = HttpContext.Session.GetInt32(S_VOUCHER_PERCENT);
            if (pInt.HasValue) percent = pInt.Value;

            if (!string.IsNullOrWhiteSpace(code))
            {
                var v = await _voucherService.ValidateByCodeAsync(code);
                if (v != null) percent = v.DiscountPercent; else { code = null; percent = 0m; }
            }

            if (!ModelState.IsValid)
            {
                // rebuild tóm tắt để quay lại view
                var cart = await _cartService.GetCurrentAsync(uid.Value);
                var discount = Math.Max(0, Math.Round(cart.Total * percent / 100m, 0, MidpointRounding.AwayFromZero));
                form.Cart = cart;
                form.SubTotal = cart.Total;
                form.DiscountAmount = discount;
                form.GrandTotal = Math.Max(0, cart.Total - discount);
                form.VoucherCode = code;
                form.VoucherPercent = percent;
                return View("Index", form);
            }

            try
            {
                // 1) Tạo đơn PENDING trong hệ thống
                var created = await _checkoutService.PlaceOrderAsync(
                    userId: uid.Value,
                    fullName: form.FullName,
                    phone: form.Phone,
                    address: form.Address,
                    notes: form.Notes,
                    paymentMethod: form.PaymentMethod,
                    voucherCode: code,
                    voucherPercent: percent
                );

                // clear voucher trong session
                HttpContext.Session.Remove(S_VOUCHER_CODE);
                HttpContext.Session.Remove(S_VOUCHER_PERCENT);

                if (form.PaymentMethod == "COD")
                {
                    TempData["Success"] = $"Đặt hàng thành công. Mã đơn: #{created.OrderId}.";
                    return RedirectToAction(nameof(Success), new { id = created.OrderId });
                }

                // 2) Nếu Stripe: tạo phiên Checkout và chuyển hướng
                // Tính tổng phải thanh toán (ưu tiên dùng giá trị lưu trong order)
                // Giả định: created.TotalAmount là tổng trước giảm, created.DiscountAmount là tiền giảm
                decimal grandTotal = Math.Max(0, created.TotalAmount - created.DiscountAmount);

                // Domain hiện tại (prod dùng domain thật; dev nên dùng ngrok)
                var domain = _config["App:PublicBaseUrl"];
                var successUrl = $"{domain}/Checkout/StripeReturn?orderId={created.OrderId}";
                var cancelUrl = $"{domain}/checkout";

                // Lưu ý: truyền "referenceId" là chính orderId cho dễ xử lý ở webhook
                var (link, err) = await _stripeService.GetUrlPaymentOrderAsync(
                    totalAmount: grandTotal,
                    referenceId: created.OrderId.ToString(),  // <= để webhook lấy ra orderId dễ dàng
                    urlUpdate: successUrl                      // service của bạn đang dùng 1 url cho cả success/cancel
                );

                if (!string.IsNullOrEmpty(err) || link == null)
                {
                    TempData["Error"] = "Không tạo được phiên thanh toán Stripe: " + err;
                    return RedirectToAction(nameof(Index));
                }

                // Điều hướng đến Stripe Checkout
                return Redirect(link.link);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Không thể tạo đơn: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        [Authorize(Policy = "CustomerOnly")]
        public async Task<IActionResult> Success(int id)
        {
            var uid = CurrentUserId();
            if (uid is null)
            {
                return RedirectToAction("Login", "Auth");
            }
         
           
            // Lấy hóa đơn từ service
            var invoice = await _checkoutService.GetInvoiceAsync(id);
            if (invoice == null || invoice.UserId != uid.Value)
            {
                return NotFound();
            }
         
            // lấy email khách từ user để gửi mail cho khách
            var user = await _accountService.FindUserByIdAsync(invoice.UserId);
            if (user != null && !string.IsNullOrWhiteSpace(user.Email))
            {
                var message = BuildOrderEmailMessage(invoice, user.Email);
                _emailService.SendEmail(message);
            }
            
            var vm = new OrderInvoiceViewModel
            {
                OrderId = invoice.OrderId,
                OrderDate = invoice.OrderDate,
                FullName = invoice.FullName,
                Phone = invoice.Phone,
                Address = invoice.Address,
                PaymentMethod = invoice.PaymentMethod,
                Status = invoice.Status,
                VoucherCode = invoice.VoucherCode,
                VoucherPercent = invoice.VoucherPercent,
                SubTotal = invoice.SubTotal,
                DiscountAmount = invoice.DiscountAmount,
                GrandTotal = invoice.GrandTotal,
                Items = invoice.Items.Select(i => new OrderInvoiceItemViewModel
                {
                    ProductName = i.ProductName,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity
                }).ToList()
            };

            return View(vm); // dùng view Success.cshtml mới
        }

        [HttpGet]
        [Authorize(Policy = "CustomerOnly")]
        public IActionResult StripeReturn(int orderId, string? session_id)
        {
            // Khuyến nghị: hiển thị "Đang xử lý" và chờ webhook xác nhận
            TempData["Success"] = $"Đơn #{orderId} đã tạo. Nếu bạn vừa thanh toán Stripe, hệ thống sẽ tự động xác nhận trong giây lát.";
            return RedirectToAction(nameof(Success), new { id = orderId });
        }

        private Message BuildOrderEmailMessage(OrderInvoiceDTO invoice, string customerEmail)
        {
            var subject = $"Xác nhận đơn hàng #{invoice.OrderId}";

            var sb = new StringBuilder();
            sb.AppendLine($"Xin chào {invoice.FullName},");
            sb.AppendLine();
            sb.AppendLine("Cảm ơn bạn đã đặt hàng tại G6 Pharmacy.");
            sb.AppendLine();
            sb.AppendLine($"Thông tin đơn hàng #{invoice.OrderId}:");
            sb.AppendLine($"- Ngày đặt: {invoice.OrderDate:dd/MM/yyyy HH:mm}");
            sb.AppendLine($"- Hình thức thanh toán: {invoice.PaymentMethod}");
            sb.AppendLine($"- Tổng tiền hàng: {invoice.SubTotal:N0} đ");
            sb.AppendLine($"- Giảm giá: {invoice.DiscountAmount:N0} đ");
            sb.AppendLine($"- Thanh toán: {invoice.GrandTotal:N0} đ");
            sb.AppendLine();
            sb.AppendLine("Chi tiết sản phẩm:");

            foreach (var item in invoice.Items)
            {
                sb.AppendLine($"- {item.ProductName} x{item.Quantity} – {item.UnitPrice:N0} đ");
            }

            sb.AppendLine();
            sb.AppendLine("Chúng tôi sẽ liên hệ với bạn để xác nhận và giao hàng trong thời gian sớm nhất.");
            sb.AppendLine();
            sb.AppendLine("Trân trọng,");
            sb.AppendLine("G6 Pharmacy");

            // tuỳ class Message của bạn, thường sẽ có ctor nhận IEnumerable<string>
            return new Message(
                new[] { customerEmail },
                subject,
                sb.ToString());
        }
    }
}
