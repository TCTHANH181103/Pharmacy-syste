using ApplicationLayer.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyProject.Models;
using PharmacyProject.Models.ViewModels;
using System.Diagnostics;

namespace PharmacyProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProductService _productService;
        private readonly IBannerService _bannerService;
        public HomeController(ILogger<HomeController> logger, IProductService productService, IBannerService bannerService)
        {
            _logger = logger;
            _productService = productService;
            _bannerService = bannerService;
        }
        public async Task<IActionResult> Index()
        {
            // Lấy 24 sản phẩm mới nhất và 20 sản phẩm bán chạy nhất
            var newest = (await _productService.GetNewestProductsAsync(24)).ToList();
            var best = (await _productService.GetBestSellingProductsAsync(20)).ToList();
            var banners = (await _bannerService.GetAllAsync())
                   .Where(b => b.IsActive)
                   .ToList();

            var topBanner = banners
                .FirstOrDefault(b => b.Position != null &&
                                     b.Position.StartsWith("top", StringComparison.OrdinalIgnoreCase));

            var hero = banners
                .Where(b => b.Position != null &&
                            b.Position.StartsWith("hero", StringComparison.OrdinalIgnoreCase))
                .OrderBy(b => b.Position);

            var feature = banners
                .Where(b => b.Position != null &&
                            b.Position.StartsWith("feature", StringComparison.OrdinalIgnoreCase))
                .OrderBy(b => b.Position);

            var hotBottom = banners.FirstOrDefault(b => b.Position != null &&
                     b.Position.StartsWith("grid:1", StringComparison.OrdinalIgnoreCase));

            // Lấy 20 sản phẩm hàng đầu trong danh mục "Thiết bị y tế" (giả sử CategoryId = 5)
            var medicalDevices = await _productService.GetTopByCategoryAsync(5, 20);

            var vm = new HomeIndexViewModel
            {
                NewestProducts = newest,
                BestSellingProducts = best,
                MedicalDeviceProducts = medicalDevices,
                TopBanner = topBanner,
                HeroBanners = hero,
                FeatureBanners = feature,
                HotBottomBanner = hotBottom
            };

            return View(vm);
        }
    }
}
