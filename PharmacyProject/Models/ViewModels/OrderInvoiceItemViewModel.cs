namespace PharmacyProject.Models.ViewModels
{
    public class OrderInvoiceItemViewModel
    {
        public string ProductName { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal => UnitPrice * Quantity;
    }

    public class OrderInvoiceViewModel
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }

        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";

        public string PaymentMethod { get; set; } = "";
        public string Status { get; set; } = "";   // Pending/Đã thanh toán/...

        public string? VoucherCode { get; set; }
        public decimal VoucherPercent { get; set; }

        public decimal SubTotal { get; set; }       // tổng trước giảm
        public decimal DiscountAmount { get; set; } // tiền giảm
        public decimal GrandTotal { get; set; }     // phải thanh toán sau giảm

        public List<OrderInvoiceItemViewModel> Items { get; set; } = new();
    }
}
