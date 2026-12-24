using System;
using System.Collections.Generic;

namespace Bookstore.Models;

public partial class Stock
{
    public int Id { get; set; }

    public string ProductId { get; set; } = null!;

    public int StockCount { get; set; }

    public virtual Product Product { get; set; } = null!;
}
