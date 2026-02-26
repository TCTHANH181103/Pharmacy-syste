using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Implementations
{
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(PharmacyStoreDbContext context) : base(context)
        {
        }

        public async Task<List<Order>> GetOrdersWithDetailsAsync(DateTime fromDate, DateTime toDate)
        {
            // để toDate là hết ngày (23:59:59)
            var to = toDate.Date.AddDays(1);

            return await _dbSet
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .Include(o => o.Voucher)
                .Where(o => o.OrderDate >= fromDate.Date && o.OrderDate < to)
                // chỉ tính đơn đã thanh toán – chỉnh lại theo enum/kiểu của bạn
                .Where(o => o.PaymentStatus == "Paid")
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }
    }
}
