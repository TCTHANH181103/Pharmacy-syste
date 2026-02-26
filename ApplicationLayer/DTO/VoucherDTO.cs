namespace ApplicationLayer.DTO
{
    public class VoucherDTO
    {
        public int VoucherId { get; set; }
        public string VoucherCode { get; set; } = string.Empty;
        public decimal DiscountPercent { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
