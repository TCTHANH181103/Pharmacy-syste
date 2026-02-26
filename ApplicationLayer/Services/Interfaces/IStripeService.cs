using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ApplicationLayer.Services.Implementations.StripeService;

namespace ApplicationLayer.Services.Interfaces
{
    public interface IStripeService
    {
        Task<(LinkStripe, string)> GetUrlPaymentOrderAsync(decimal totalAmount, string referenceId, string urlUpdate);
    }
}
