using ApplicationLayer.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.Interfaces
{
    public interface ICheckoutService
    {
        Task<OrderDTO> PlaceOrderAsync(
            int userId,
            string fullName,
            string phone,
            string address,
            string? notes,
            string paymentMethod,
            string? voucherCode,
            decimal voucherPercent);

        // NEW
        //Task AttachStripeSessionAsync(int orderId, string sessionId);

        // NEW
        Task MarkPaidAsync(int orderId, string paymentMethod, string? transactionId, DateTime paidAtUtc);

        Task<OrderInvoiceDTO?> GetInvoiceAsync(int orderId);
    }
}
