using System;
using System.Collections.Generic;

namespace Bookstore.Models;

public partial class SupplierList
{
    public int Id { get; set; }

    public string ProductId { get; set; } = null!;

    public int SupplierId { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual Supplier Supplier { get; set; } = null!;
}
