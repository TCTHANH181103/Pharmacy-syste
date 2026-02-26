using ApplicationLayer.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Stripe;
using Stripe.Checkout;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace ApplicationLayer.Services.Implementations
{
    public class StripeService : IStripeService
    {
        private readonly string secret;

        public StripeService(IConfiguration configuration)
        {
            secret = configuration["Stripe:Secret"];
            StripeConfiguration.ApiKey = secret;
        }


        public async Task<(LinkStripe, string)> GetUrlPaymentOrderAsync(decimal totalAmount, string referenceId, string urlUpdate)
        {
            try
            {
                // Tạo priceId cho 1 đơn hàng
                long total = (long)(totalAmount);
                var optionsGetPriceId = new PriceCreateOptions
                {
                    UnitAmount = total, // Giá sản phẩm (đơn vị là cents)
                    Currency = "VND", // Đơn vị tiền tệ
                    ProductData = new PriceProductDataOptions
                    {
                        Name = referenceId,
                    },
                };

                var priceService = new PriceService();
                Price price = await priceService.CreateAsync(optionsGetPriceId);
                string priceId = price.Id;

                var sep = urlUpdate.Contains("?") ? "&" : "?";
                // Tạo session cho đơn hàng
                var _options = new SessionCreateOptions
                {
                    PaymentMethodTypes = new List<string>
                    {
                    "card"
                    },
                    LineItems = new List<SessionLineItemOptions>
                    {
                        new SessionLineItemOptions
                        {
                            Price = priceId,
                            Quantity = 1
                        }
                    },
                    Mode = "payment",
                    Metadata = new Dictionary<string, string> // Lưu referenceId vào metadata để truy cập lại trong webhook
                    {
                        { "reference_id", referenceId }
                    },
                    SuccessUrl = $"{urlUpdate}{sep}session_id={{CHECKOUT_SESSION_ID}}",
                    CancelUrl = $"{urlUpdate}{sep}cancel=1"
                };

                var sessionService = new SessionService();
                Session session = await sessionService.CreateAsync(_options);

                // Tạo đối tượng LinkStripe để trả về
                var link = new LinkStripe
                {
                    session_id = session.Id,
                    link = session.Url
                };

                return (link, "");
            }
            catch (Exception ex)
            {
                return (null, "Create order failed: " + ex.Message);
            }
        }

        public class LinkStripe
        {
            public string link { get; set; }
            public string session_id { get; set; }
        }
    }
}
