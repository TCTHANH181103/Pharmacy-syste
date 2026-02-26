using ApplicationLayer.DTO;
using ApplicationLayer.Services.Interfaces;
using AutoMapper;
using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.Implementations
{
    public class CheckoutService : ICheckoutService
    {
        private readonly ICartRepository _cartRepo;
        private readonly ICartItemRepository _cartItemRepo;
        private readonly IProductRepository _productRepo;
        private readonly IOrderRepository _orderRepo;
        private readonly IOrderDetailRepository _orderDetailRepo;
        private readonly IVoucherRepository _voucherRepo; // để lấy VoucherId theo code
        private readonly IPaymentRepository _paymentRepo;
        private readonly IMapper _mapper;

        public CheckoutService(
            ICartRepository cartRepo,
            ICartItemRepository cartItemRepo,
            IProductRepository productRepo,
            IOrderRepository orderRepo,
            IOrderDetailRepository orderDetailRepo,
            IVoucherRepository voucherRepo,
            IPaymentRepository paymentRepo,
            IMapper mapper)
        {
            _cartRepo = cartRepo;
            _cartItemRepo = cartItemRepo;
            _productRepo = productRepo;
            _orderRepo = orderRepo;
            _orderDetailRepo = orderDetailRepo;
            _voucherRepo = voucherRepo;
            _paymentRepo = paymentRepo;
            _mapper = mapper;
        }

        public async Task<OrderDTO> PlaceOrderAsync(
            int userId,
            string fullName,
            string phone,
            string address,
            string? notes,
            string paymentMethod,
            string? voucherCode,
            decimal voucherPercent)
        {
            // 1) Lấy giỏ + kiểm tra
            var cart = await _cartRepo.GetByUserAsync(userId, includeItems: true)
                       ?? throw new InvalidOperationException("Giỏ hàng trống.");

            if (cart.CartItems == null || cart.CartItems.Count == 0)
                throw new InvalidOperationException("Giỏ hàng trống.");

            // 2) Tính tiền
            var subTotal = cart.CartItems.Sum(i => (i.UnitPrice ?? 0m) * i.Quantity);

            // Nếu có mã, tìm VoucherId (nếu không thấy vẫn cho giảm theo percent đã xác thực ở controller)
            int? voucherId = null;
            if (!string.IsNullOrWhiteSpace(voucherCode))
            {
                var v = await _voucherRepo.GetByConditionAsync(x => x.VoucherCode == voucherCode);
                voucherId = v?.VoucherId;
                voucherPercent = v?.DiscountPercent ?? voucherPercent;
            }

            var discount = Math.Max(0, Math.Round(subTotal * voucherPercent / 100m, 0, MidpointRounding.AwayFromZero));
            var grand = Math.Max(0, subTotal - discount);

            // 3) Kiểm tra tồn kho
            var pids = cart.CartItems.Select(i => i.ProductId ?? 0).ToList();
            var stocks = await _productRepo.GetQueryable()
                                .Where(p => pids.Contains(p.ProductId))
                                .Select(p => new { p.ProductId, p.Quantity })
                                .ToDictionaryAsync(x => x.ProductId, x => x.Quantity);

            foreach (var it in cart.CartItems)
            {
                var pid = it.ProductId ?? 0;
                var need = it.Quantity;
                if (!stocks.TryGetValue(pid, out var have) || have < need)
                    throw new InvalidOperationException($"Sản phẩm {it.Product.ProductName} không đủ hàng.");
            }

            // 4) Tạo Order
            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = subTotal,
                PaymentStatus = "PENDING",
                VoucherId = voucherId,
                DiscountAmount = discount,
                Notes = notes
            };
            order = await _orderRepo.AddAsync(order); // commit để có OrderId (hoặc AddAsyncNoSave + Save cuối cùng tùy repo)

            // 5) Tạo OrderDetails + trừ kho
            foreach (var it in cart.CartItems)
            {
                var od = new OrderDetail
                {
                    OrderId = order.OrderId,
                    ProductId = it.ProductId,
                    Quantity = it.Quantity,
                    UnitPrice = it.UnitPrice
                };
                await _orderDetailRepo.AddAsyncNoSave(od);

                // trừ kho
                var pid = it.ProductId ?? 0;
                var qty = it.Quantity;
                await _productRepo.ChangeStockAsync(pid, -qty); // tự cài trong repo
            }
            await _orderDetailRepo.SaveChangesAsync();

            // 6) Xoá giỏ
            _cartItemRepo.RemoveRangeNoSave(cart.CartItems);  
            await _cartItemRepo.SaveChangesAsync();

            // 7) Trả DTO
            var dto = _mapper.Map<OrderDTO>(order);
            // remap details vì mình thêm NoTracking khác
            dto.Details = cart.CartItems.Select(ci => new OrderDetailDTO
            {
                OrderId = order.OrderId,
                ProductId = ci.ProductId ?? 0,
                Quantity = ci.Quantity,
                UnitPrice = ci.UnitPrice ?? 0m
            }).ToList();

            return dto;
        }


        /// <summary>
        /// Gắn Stripe Checkout Session (cs_xxx) vào bản ghi Payment của đơn.
        /// Vì entity Payment không có field riêng cho SessionId, ta lưu tạm vào TransactionId cho mục đích đối soát.
        /// </summary>
        public async Task AttachStripeSessionAsync(int orderId, string sessionId)
        {
            // Đảm bảo Order tồn tại
            var order = await _orderRepo.GetByIdAsync(orderId)
                       ?? throw new InvalidOperationException($"Order #{orderId} not found.");

            // Lấy payment Stripe gần nhất nếu có
            var latestStripe = (await _paymentRepo.GetManyAsync(p => p.OrderId == orderId && p.PaymentMethod == "Stripe"))
                               .OrderByDescending(p => p.PaymentId)
                               .FirstOrDefault();

            if (latestStripe == null)
            {
                var payment = new Payment
                {
                    OrderId = orderId,
                    PaymentMethod = "Stripe",
                    TransactionId = sessionId,  // cs_xxx
                    PaymentDate = null          // chưa thanh toán
                };
                await _paymentRepo.AddAsyncNoSave(payment);
                await _paymentRepo.SaveChangesAsync();
            }
            else
            {
                // Nếu trước đó chưa có gì hoặc vẫn đang lưu cs_xxx → cập nhật
                if (string.IsNullOrWhiteSpace(latestStripe.TransactionId) ||
                    latestStripe.TransactionId.StartsWith("cs_", StringComparison.OrdinalIgnoreCase))
                {
                    latestStripe.TransactionId = sessionId; // cs_xxx
                    latestStripe.PaymentDate = null;
                    await _paymentRepo.UpdateAsync(latestStripe);
                    await _paymentRepo.SaveChangesAsync();
                }
                // Nếu đã có pi_xxx thì giữ nguyên (không đè)
            }
        }

        /// <summary>
        /// Đánh dấu đơn đã thanh toán thành công; cập nhật/ghi bản ghi Payment tương ứng.
        /// Idempotent theo (orderId, transactionId).
        /// </summary>
        public async Task MarkPaidAsync(int orderId, string paymentMethod, string? transactionId, DateTime paidAtUtc)
        {
            // Đảm bảo Order tồn tại
            var order = await _orderRepo.GetByIdAsync(orderId)
                       ?? throw new InvalidOperationException($"Order #{orderId} not found.");

            // Nếu đã PAID và tìm thấy payment trùng transactionId → coi như xử lý rồi (idempotent)
            if (string.Equals(order.PaymentStatus, "PAID", StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(transactionId))
            {
                var existed = await _paymentRepo.GetByConditionAsync(p =>
                    p.OrderId == orderId &&
                    p.PaymentMethod == paymentMethod &&
                    p.TransactionId == transactionId);

                if (existed != null) return;
            }

            // Lấy payment Stripe gần nhất (có thể là bản attach cs_xxx trước đó)
            var latestStripe = (await _paymentRepo.GetManyAsync(p =>
                    p.OrderId == orderId && p.PaymentMethod == paymentMethod))
                    .OrderByDescending(p => p.PaymentId)
                    .FirstOrDefault();

            if (latestStripe == null)
            {
                // Webhook đến trước attach → tạo mới
                latestStripe = new Payment
                {
                    OrderId = orderId,
                    PaymentMethod = paymentMethod,
                    TransactionId = transactionId,  // pi_xxx
                    PaymentDate = paidAtUtc
                };
                await _paymentRepo.AddAsyncNoSave(latestStripe);
            }
            else
            {
                // Nâng từ cs_xxx lên pi_xxx (nếu có), set ngày thanh toán
                if (!string.IsNullOrWhiteSpace(transactionId))
                    latestStripe.TransactionId = transactionId; // pi_xxx

                latestStripe.PaymentDate = paidAtUtc;
                await _paymentRepo.UpdateAsync(latestStripe);
            }

            // Cập nhật Order → PAID
            order.PaymentStatus = "PAID";
            await _orderRepo.UpdateAsync(order);

            // Lưu thay đổi
            await _paymentRepo.SaveChangesAsync();
            // Nếu repo của bạn không dùng chung DbContext, gọi _orderRepo.SaveChangesAsync() nữa.
        }

        public async Task<OrderInvoiceDTO?> GetInvoiceAsync(int orderId)
        {
            // 1. Lấy Order + User + OrderDetails + Product
            var order = await _orderRepo.GetQueryable()
                .Where(o => o.OrderId == orderId)
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync();

            if (order == null)
                return null;

            // 2. Lấy voucher (nếu có)
            string? voucherCode = null;
            decimal voucherPercent = 0m;

            if (order.VoucherId.HasValue)
            {
                var voucher = await _voucherRepo.GetByIdAsync(order.VoucherId.Value);
                if (voucher != null)
                {
                    voucherCode = voucher.VoucherCode;
                    voucherPercent = (decimal)voucher.DiscountPercent;
                }
            }

            // 3. Lấy payment mới nhất để biết phương thức thanh toán
            var payments = await _paymentRepo.GetManyAsync(p => p.OrderId == orderId);
            var payment = payments
                .OrderByDescending(p => p.PaymentId)
                .FirstOrDefault();

            var paymentMethod = payment?.PaymentMethod ?? "COD";

            // 4. Map sang DTO
            var dto = new OrderInvoiceDTO
            {
                OrderId = order.OrderId,
                OrderDate = (DateTime)order.OrderDate,
                UserId = (int)order.UserId,

                FullName = order.User?.FullName ?? order.User?.Username ?? string.Empty,
                Phone = order.User?.Phone ?? string.Empty,
                Address = order.User?.Address ?? string.Empty,

                PaymentMethod = paymentMethod,
                Status = order.PaymentStatus,

                VoucherCode = voucherCode,
                VoucherPercent = voucherPercent,

                SubTotal = (decimal)order.TotalAmount,
                DiscountAmount = (decimal)order.DiscountAmount,          // nếu DiscountAmount là decimal? thì ok,
                                                                // nếu là decimal? hãy đổi thành: order.DiscountAmount ?? 0m
                Items = order.OrderDetails.Select(d => new OrderInvoiceItemDTO
                {
                    ProductName = d.Product?.ProductName ?? $"SP #{d.ProductId}",
                    UnitPrice = d.UnitPrice ?? 0m,
                    Quantity = (int)d.Quantity
                }).ToList()
            };

            dto.GrandTotal = Math.Max(0, dto.SubTotal - dto.DiscountAmount);

            return dto;
        }

    }
}
