using System;
using System.Collections.Generic;

namespace Bookstore.Models;

public partial class OrderList
{
    public int Id { get; set; }

    public int Orders { get; set; }

    public string Product { get; set; } = null!;

    public int Count { get; set; }

    public virtual Order OrdersNavigation { get; set; } = null!;

    public virtual Product ProductNavigation { get; set; } = null!;
}
