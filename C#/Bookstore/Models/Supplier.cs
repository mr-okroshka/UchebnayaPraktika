using System;
using System.Collections.Generic;

namespace Bookstore.Models;

public partial class Supplier
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<SupplierList> SupplierLists { get; set; } = new List<SupplierList>();
}
