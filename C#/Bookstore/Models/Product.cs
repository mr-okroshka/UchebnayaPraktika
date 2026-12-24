using System;
using System.Collections.Generic;

namespace Bookstore.Models;

public partial class Product
{
    public string Id { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? Image { get; set; }

    public int UnitId { get; set; }

    public decimal Pice { get; set; }

    public int ManufactureId { get; set; }

    public int CategoryId { get; set; }

    public int Discount { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Manufacture Manufacture { get; set; } = null!;

    public virtual ICollection<OrderList> OrderLists { get; set; } = new List<OrderList>();

    public virtual ICollection<Stock> Stocks { get; set; } = new List<Stock>();

    public virtual ICollection<SupplierList> SupplierLists { get; set; } = new List<SupplierList>();

    public virtual Unit Unit { get; set; } = null!;
}
