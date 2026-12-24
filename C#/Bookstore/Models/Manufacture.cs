using System;
using System.Collections.Generic;

namespace Bookstore.Models;

public partial class Manufacture
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
