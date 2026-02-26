using ApplicationLayer.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stripe;

namespace PharmacyProject.Controllers
{
    [Route("api/StripeWebhook")]
    public class StripeWebhookController : Controller
    {
        private readonly IConfiguration _config;
        private readonly ICheckoutService _checkoutService;
        private readonly ILogger<StripeWebhookController> _logger;

        public StripeWebhookController(
            IConfiguration config,
            ICheckoutService checkoutService,
            ILogger<StripeWebhookController> logger)
        {
            _config = config;
            _checkoutService = checkoutService;
            _logger = logger;
        }

        [HttpPost]
        [AllowAnonymous]
        [IgnoreAntiforgeryToken] // rất quan trọng: Stripe POST từ ngoài vào, không có CSRF token
        public async Task<IActionResult> Post()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            var webhookSecret = _config["Stripe:WebhookSecret"];

            var stripeEvent = EventUtility.ConstructEvent(
                    json,
                    Request.Headers["Stripe-Signature"],
                    webhookSecret,
                    throwOnApiVersionMismatch: false
                );

            try
            {
                switch (stripeEvent.Type)
                {
                    // Sự kiện xác nhận thanh toán thành công khi dùng Checkout Session
                    case "checkout.session.completed":
                        {
                            var session = stripeEvent.Data.Object as Stripe.Checkout.Session;
                            if (session == null)
                            {
                                _logger.LogWarning("Stripe session is null in checkout.session.completed.");
                                break;
                            }

                            // Bạn đã truyền orderId vào metadata["reference_id"] khi tạo session
                            string orderIdStr = null;
                            if (session.Metadata != null)
                                session.Metadata.TryGetValue("reference_id", out orderIdStr);

                            if (!int.TryParse(orderIdStr, out var orderId))
                            {
                                _logger.LogWarning("Missing or invalid reference_id in Stripe session metadata.");
                                break;
                            }

                            var paymentIntentId = session.PaymentIntentId ?? session.Id;

                            // Đánh dấu đơn đã thanh toán (idempotent)
                            await _checkoutService.MarkPaidAsync(
                                orderId: orderId,
                                paymentMethod: "Stripe",
                                transactionId: paymentIntentId,
                                paidAtUtc: System.DateTime.UtcNow
                            );

                            _logger.LogInformation("Order #{OrderId} marked as PAID via Stripe PI {PI}.", orderId, paymentIntentId);
                            break;
                        }

                    // (Tuỳ chọn) log lỗi khi thanh toán thất bại
                    case "payment_intent.payment_failed":
                        {
                            var pi = stripeEvent.Data.Object as PaymentIntent;
                            _logger.LogWarning("Stripe payment failed. PI={PI}, Reason={Reason}", pi?.Id, pi?.LastPaymentError?.Message);
                            break;
                        }

                    default:
                        // Không bắt buộc xử lý các event khác
                        _logger.LogDebug("Unhandled Stripe event type: {Type}", stripeEvent.Type);
                        break;
                }
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error handling Stripe webhook event {Type}", stripeEvent.Type);
                // Trả 200 để Stripe không spam retry nếu lỗi phía bạn đã tự xử lý; hoặc 500 để Stripe retry
                return StatusCode(500);
            }

            // Stripe yêu cầu 2xx để coi là thành công
            return Ok();
        }
    }
}
