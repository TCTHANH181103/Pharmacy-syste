using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ApplicationLayer.Services.Interfaces;
using Infrastructure.Repositories.Interfaces;
using PharmacyProject.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace PharmacyProject.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IProductService _productService;
        private readonly IAccountRepository _accountRepo;
        private readonly IOrderRepository _orderRepo;

        public DashboardController(
            IProductService productService,
            IAccountRepository accountRepo,
            IOrderRepository orderRepo)
        {
            _productService = productService;
            _accountRepo = accountRepo;
            _orderRepo = orderRepo;
        }

        [Authorize(Policy = "AdminOrStaff")]
        public async Task<IActionResult> Index()
        {
            var vm = new DashboardViewModel();

            // Products count
            var products = await _productService.GetAllProductsAsync();
            vm.ProductsCount = products?.Count ?? 0;

            // Users count
            var users = await _accountRepo.GetAllAsync();
            vm.UsersCount = users?.Count() ?? 0;

            // Orders: count & revenue & recent
            var ordersQuery = _orderRepo.GetQueryable();

            vm.OrdersCount = await ordersQuery.CountAsync();

            // revenue: sum(TotalAmount - DiscountAmount) for paid/complete orders
            var paidStatuses = new[] { "PAID", "COMPLETED" };
            vm.Revenue = await ordersQuery
                .Where(o => o.PaymentStatus != null && paidStatuses.Contains(o.PaymentStatus.ToUpper()))
                .SumAsync(o => (o.TotalAmount ?? 0m) - (o.DiscountAmount ?? 0m));

            // recent 5 orders with customer name
            var recent = await ordersQuery
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .Select(o => new DashboardViewModel.RecentOrderVM
                {
                    OrderId = o.OrderId,
                    Customer = o.User != null ? (o.User.FullName ?? o.User.Username ?? "Khách") : "Khách",
                    OrderDate = o.OrderDate ?? System.DateTime.UtcNow,
                    Total = (o.TotalAmount ?? 0m) - (o.DiscountAmount ?? 0m),
                    Status = o.PaymentStatus ?? "PENDING"
                })
                .ToListAsync();

            vm.RecentOrders = recent;

            return View(vm);
        }
    }
}
