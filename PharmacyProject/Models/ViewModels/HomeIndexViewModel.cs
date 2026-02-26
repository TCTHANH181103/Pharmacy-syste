using System.Collections.Generic;
using ApplicationLayer.DTO;

namespace PharmacyProject.Models.ViewModels
{
    public class HomeIndexViewModel
    {
        public List<ProductDTO> NewestProducts { get; set; } = new();
        public List<ProductDTO> BestSellingProducts { get; set; } = new();
        public IEnumerable<ProductDTO> MedicalDeviceProducts { get; set; } = new List<ProductDTO>();

        public IEnumerable<BannerDTO> HeroBanners { get; set; } = new List<BannerDTO>();
        public IEnumerable<BannerDTO> FeatureBanners { get; set; } = new List<BannerDTO>();
        public BannerDTO? TopBanner { get; set; }
        public BannerDTO? HotBottomBanner { get; set; }
    }
}
