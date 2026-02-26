using System;
using System.Collections.Generic;

namespace ApplicationLayer.DTO
{
    public class OrderAdminSummaryDTO
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public string PaymentStatus { get; set; } = "PENDING";
        public int ItemCount { get; set; }

        public int UserId { get; set; }
        public string? UserName { get; set; }
    }

    public class OrderAdminDetailDTO
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public string PaymentStatus { get; set; } = "PENDING";
        public string? Notes { get; set; }

        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }

        public List<OrderHistoryDetailItemDTO> Details { get; set; } = new();
    }
}







