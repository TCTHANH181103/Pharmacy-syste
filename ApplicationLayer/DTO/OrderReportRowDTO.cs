using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTO
{
    public class OrderReportRowDTO
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string? CustomerName { get; set; }

        // Doanh thu trước giảm (tổng UnitPrice * Qty)
        public decimal GrossRevenue { get; set; }

        // Số tiền giảm từ voucher (Order.DiscountAmount)
        public decimal DiscountAmount { get; set; }

        // Doanh thu sau giảm (GrossRevenue - DiscountAmount)
        public decimal Revenue { get; set; }

        public decimal Cost { get; set; }
        public decimal Profit { get; set; }

        // Thông tin voucher
        public string? VoucherCode { get; set; }
        public decimal? VoucherPercent { get; set; }
    }

    public class SalesReportDTO
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public List<OrderReportRowDTO> Orders { get; set; } = new();

        public decimal TotalGross { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalCost { get; set; }
        public decimal TotalProfit { get; set; }
    }
}
