using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer.DTO
{
    public class ProductDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SalePrice { get; set; }
        public int Quantity { get; set; }
        [Required(ErrorMessage = "Nhà sản xuất là bắt buộc")]
        public string Manufacturer { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }   // để hiển thị ở Index/Details

        public string? ActiveIngredient { get; set; }
        public string? DosageForm { get; set; }
        public string? Indications { get; set; }
        public string? Contraindications { get; set; }
        public string? ExpiryDate { get; set; }
        [Required(ErrorMessage = "Xuất xứ là bắt buộc")]
        public string CountryOrigin { get; set; } = string.Empty;
        public string? WarrantyPeriod { get; set; }
        public DateTime? CreatedAt { get; set; }

        // Ảnh
        public List<ImageDTO> Images { get; set; } = new();

        // tiện hiển thị: ảnh chính (nếu có)
        public string? MainImageUrl => Images.FirstOrDefault(i => i.IsMain)?.ImageUrl
                                    ?? Images.FirstOrDefault()?.ImageUrl;
    }

    public class ImageDTO
    {
        public int ImageId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsMain { get; set; }
    }

    public class ProductDetailsVM
    {
        public ProductDTO Product { get; set; } = new();
        public List<ProductDTO> Related { get; set; } = new();
    }
}
