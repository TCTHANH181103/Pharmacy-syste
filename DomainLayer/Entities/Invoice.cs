using System;
using System.Collections.Generic;

namespace DomainLayer.Entities;

public partial class Invoice
{
    public int InvoiceId { get; set; }

    public int? OrderId { get; set; }

    public DateTime? InvoiceDate { get; set; }

    public string? InvoiceNumber { get; set; }

    public string? Notes { get; set; }

    public virtual Order? Order { get; set; }
}
