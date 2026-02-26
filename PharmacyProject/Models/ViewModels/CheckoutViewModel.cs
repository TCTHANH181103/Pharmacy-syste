using ApplicationLayer.DTO;
using System.ComponentModel.DataAnnotations;

namespace PharmacyProject.Models.ViewModels
{
    public class CheckoutViewModel
    {
        public CartDTO Cart { get; set; } = new();

        // Tính tiền
        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal GrandTotal { get; set; }

        // Voucher hiển thị
        public string? VoucherCode { get; set; }
        public decimal VoucherPercent { get; set; }

        // Form nhận hàng
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Notes { get; set; }

        [Required]
        public string PaymentMethod { get; set; } = "COD"; // COD | Stripe
    }
}
