using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTO
{
    public class CartDTO
    {
        public int CartId { get; set; }
        public int UserId { get; set; }

        public List<CartItemDTO> Items { get; set; } = new();

        public int TotalQuantity => Items.Sum(i => i.Quantity);
        public decimal Total => Items.Sum(i => i.SubTotal);
    }
    public class CartItemDTO
    {
        public int CartItemId { get; set; }
        public int ProductId { get; set; }              // flatten từ int? ProductId
        public string ProductName { get; set; } = "";   // từ navigation Product
        public string? MainImageUrl { get; set; }       // từ navigation Product

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }          // flatten từ decimal? UnitPrice

        public decimal SubTotal => UnitPrice * Quantity;
    }
}
