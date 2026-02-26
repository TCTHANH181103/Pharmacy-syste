using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTO
{
    public class OrderDTO
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }     // tổng trước khi trừ giảm
        public string PaymentStatus { get; set; } = "PENDING";
        public int? VoucherId { get; set; }
        public decimal DiscountAmount { get; set; }
        public string? Notes { get; set; }

        public List<OrderDetailDTO> Details { get; set; } = new();
    }

    public class OrderDetailDTO
    {
        public int OrderDetailId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        // convenient
        public decimal SubTotal => UnitPrice * Quantity;
    }
}
