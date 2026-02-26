using System;
using System.Collections.Generic;

namespace ApplicationLayer.DTO
{
    public class OrderHistorySummaryDTO
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public string PaymentStatus { get; set; } = "PENDING";
        public int ItemCount { get; set; }
    }

    public class OrderHistoryDetailItemDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal => UnitPrice * Quantity;
        public string? MainImageUrl { get; set; }
    }

    public class OrderHistoryDetailDTO
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public string PaymentStatus { get; set; } = "PENDING";
        public string? Notes { get; set; }
        public List<OrderHistoryDetailItemDTO> Details { get; set; } = new();
    }
}


