using ApplicationLayer.DTO;
using ApplicationLayer.Services.Interfaces;
using DomainLayer.Entities;
using Infrastructure.Repositories.Implementations;
using Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApplicationLayer.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IOrderDetailRepository _orderDetailRepo;

        public OrderService(IOrderRepository orderRepo, IOrderDetailRepository orderDetailRepo)
        {
            _orderRepo = orderRepo;
            _orderDetailRepo = orderDetailRepo;
        }

        public async Task<IEnumerable<OrderHistorySummaryDTO>> GetHistoryAsync(int userId, string? search, string sort = "date_desc", string? status = null)
        {
            var query = _orderRepo.GetQueryable()
                .AsNoTracking()
                .Where(o => o.UserId == userId);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(o => o.PaymentStatus == status);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(o => o.OrderId.ToString().Contains(term));
            }

            query = sort switch
            {
                "date_asc" => query.OrderBy(o => o.OrderDate),
                _ => query.OrderByDescending(o => o.OrderDate)
            };

            return await query.Select(o => new OrderHistorySummaryDTO
            {
                OrderId = o.OrderId,
                OrderDate = o.OrderDate ?? DateTime.UtcNow,
                TotalAmount = o.TotalAmount ?? 0m,
                DiscountAmount = o.DiscountAmount ?? 0m,
                PaymentStatus = o.PaymentStatus ?? "PENDING",
                ItemCount = o.OrderDetails.Count
            }).ToListAsync();
        }

        public async Task<OrderHistoryDetailDTO?> GetDetailAsync(int userId, int orderId)
        {
            var order = await _orderRepo.GetQueryable()
                .AsNoTracking()
                .Where(o => o.OrderId == orderId && o.UserId == userId)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderDate,
                    o.TotalAmount,
                    o.DiscountAmount,
                    o.PaymentStatus,
                    o.Notes
                })
                .FirstOrDefaultAsync();

            if (order == null) return null;

            var items = await _orderDetailRepo.GetQueryable()
                .AsNoTracking()
                .Where(d => d.OrderId == orderId)
                .Include(d => d.Product) // to get name + images
                .ThenInclude(p => p!.Images)
                .Select(d => new OrderHistoryDetailItemDTO
                {
                    ProductId = d.ProductId ?? 0,
                    ProductName = d.Product != null ? d.Product.ProductName : string.Empty,
                    Quantity = d.Quantity ?? 0,
                    UnitPrice = d.UnitPrice ?? 0m,
                    MainImageUrl = d.Product != null
                        ? (d.Product.Images
                                .Where(im => im.IsMain == true)
                                .Select(im => im.ImageUrl)
                                .FirstOrDefault()
                           ?? d.Product.Images.Select(im => im.ImageUrl).FirstOrDefault())
                        : null
                })
                .ToListAsync();

            return new OrderHistoryDetailDTO
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate ?? DateTime.UtcNow,
                TotalAmount = order.TotalAmount ?? 0m,
                DiscountAmount = order.DiscountAmount ?? 0m,
                PaymentStatus = order.PaymentStatus ?? "PENDING",
                Notes = order.Notes,
                Details = items
            };
        }

        // ===== Admin/Staff =====
        public async Task<IEnumerable<OrderAdminSummaryDTO>> AdminListAsync(string? status = null, string? q = null, string sort = "date_desc")
        {
            var query = _orderRepo.GetQueryable()
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(o => o.PaymentStatus == status);
            }

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim().ToLower();
                query = query.Where(o =>
                    (o.User != null && (
                        (o.User.FullName != null && o.User.FullName.ToLower().Contains(term)) ||
                        (o.User.Username != null && o.User.Username.ToLower().Contains(term))
                    ))
                    || o.OrderId.ToString().Contains(term));
            }

            // Sorting
            query = sort switch
            {
                "date_asc" => query.OrderBy(o => o.OrderDate),
                "alpha_asc" => query.OrderBy(o => o.User!.FullName),
                "alpha_desc" => query.OrderByDescending(o => o.User!.FullName),
                _ => query.OrderByDescending(o => o.OrderDate)
            };

            var data = await query
                .Select(o => new OrderAdminSummaryDTO
                {
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate ?? DateTime.UtcNow,
                    TotalAmount = o.TotalAmount ?? 0m,
                    DiscountAmount = o.DiscountAmount ?? 0m,
                    PaymentStatus = o.PaymentStatus ?? "PENDING",
                    ItemCount = o.OrderDetails.Count,
                    UserId = o.UserId ?? 0,
                    UserName = o.User != null ? o.User.FullName : null
                })
                .ToListAsync();

            return data;
        }

        public async Task<OrderAdminDetailDTO?> AdminDetailAsync(int orderId)
        {
            var order = await _orderRepo.GetQueryable()
                .AsNoTracking()
                .Where(o => o.OrderId == orderId)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderDate,
                    o.TotalAmount,
                    o.DiscountAmount,
                    o.PaymentStatus,
                    o.Notes,
                    UserId = o.UserId ?? 0,
                    UserName = o.User != null ? o.User.FullName : null,
                    Phone = o.User != null ? o.User.Phone : null,
                    Address = o.User != null ? o.User.Address : null
                })
                .FirstOrDefaultAsync();

            if (order == null) return null;

            var items = await _orderDetailRepo.GetQueryable()
                .AsNoTracking()
                .Where(d => d.OrderId == orderId)
                .Include(d => d.Product) // to get name + images
                .ThenInclude(p => p!.Images)
                .Select(d => new OrderHistoryDetailItemDTO
                {
                    ProductId = d.ProductId ?? 0,
                    ProductName = d.Product != null ? d.Product.ProductName : string.Empty,
                    Quantity = d.Quantity ?? 0,
                    UnitPrice = d.UnitPrice ?? 0m,
                    MainImageUrl = d.Product != null
                        ? (d.Product.Images
                                .Where(im => im.IsMain == true)
                                .Select(im => im.ImageUrl)
                                .FirstOrDefault()
                           ?? d.Product.Images.Select(im => im.ImageUrl).FirstOrDefault())
                        : null
                })
                .ToListAsync();

            return new OrderAdminDetailDTO
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate ?? DateTime.UtcNow,
                TotalAmount = order.TotalAmount ?? 0m,
                DiscountAmount = order.DiscountAmount ?? 0m,
                PaymentStatus = order.PaymentStatus ?? "PENDING",
                Notes = order.Notes,
                UserId = order.UserId,
                UserName = order.UserName,
                Phone = order.Phone,
                Address = order.Address,
                Details = items
            };
        }

        public async Task<bool> UpdateStatusAsync(int orderId, string newStatus)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);
            if (order == null) return false;

            order.PaymentStatus = newStatus;
            await _orderRepo.UpdateAsync(order);
            return true;
        }

        public async Task<SalesReportDTO> GetSalesReportAsync(DateTime fromDate, DateTime toDate)
        {
            var orders = await _orderRepo.GetOrdersWithDetailsAsync(fromDate, toDate);

            var rows = new List<OrderReportRowDTO>();

            decimal totalGross = 0m;
            decimal totalDiscount = 0m;
            decimal totalRevenue = 0m;
            decimal totalCost = 0m;
            decimal totalProfit = 0m;

            foreach (var o in orders)
            {
                // Doanh thu gộp (chưa trừ voucher)
                var gross = o.OrderDetails.Sum(d => (d.UnitPrice ?? 0m) * d.Quantity);

                // Số tiền giảm từ voucher
                var discount = o.DiscountAmount ?? 0m;

                // Doanh thu sau giảm
                var revenue = gross - discount;

                // Giá vốn
                var cost = o.OrderDetails.Sum(d => (d.Product?.CostPrice ?? 0m) * d.Quantity);

                var profit = revenue - cost;

                rows.Add(new OrderReportRowDTO
                {
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate ?? DateTime.MinValue,
                    CustomerName = o.User?.FullName ?? o.User?.Username ?? "",
                    GrossRevenue = (decimal)gross,
                    DiscountAmount = discount,
                    Revenue = (decimal)revenue,
                    Cost = (decimal)cost,
                    Profit = (decimal)profit,
                    VoucherCode = o.Voucher?.VoucherCode,
                    VoucherPercent = o.Voucher?.DiscountPercent
                });

                totalGross += (decimal)gross;
                totalDiscount += discount;
                totalRevenue += (decimal)revenue;
                totalCost += (decimal)cost;
                totalProfit += (decimal)profit;
            }

            return new SalesReportDTO
            {
                FromDate = fromDate,
                ToDate = toDate,
                Orders = rows,
                TotalGross = totalGross,
                TotalDiscount = totalDiscount,
                TotalRevenue = totalRevenue,
                TotalCost = totalCost,
                TotalProfit = totalProfit
            };
        }

    }
}


