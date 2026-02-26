using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTO
{
    public class OrderInvoiceDTO
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }

        public int UserId { get; set; }
        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";

        public string PaymentMethod { get; set; } = "";
        public string Status { get; set; } = "";

        public string? VoucherCode { get; set; }
        public decimal VoucherPercent { get; set; }

        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal GrandTotal { get; set; }

        public List<OrderInvoiceItemDTO> Items { get; set; } = new();
    }

    public class OrderInvoiceItemDTO
    {
        public string ProductName { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }
}
