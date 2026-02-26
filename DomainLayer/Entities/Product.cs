using System;
using System.Collections.Generic;

namespace DomainLayer.Entities;

public partial class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string? Description { get; set; }

    public decimal CostPrice { get; set; }

    public decimal SalePrice { get; set; }

    public int Quantity { get; set; }

    public string? Manufacturer { get; set; }

    public int? CategoryId { get; set; }

    public string? ActiveIngredient { get; set; }

    public string? DosageForm { get; set; }

    public string? Indications { get; set; }

    public string? Contraindications { get; set; }

    public string? ExpiryDate { get; set; }

    public string? CountryOrigin { get; set; }

    public int? WarrantyPeriod { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual Category? Category { get; set; }

    public virtual ICollection<Image> Images { get; set; } = new List<Image>();

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual ICollection<WishList> WishLists { get; set; } = new List<WishList>();
}
