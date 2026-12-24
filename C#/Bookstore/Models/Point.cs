using System;
using System.Collections.Generic;

namespace Bookstore.Models;

public partial class Point
{
    public int Id { get; set; }

    public int? House { get; set; }

    public int ZipcodeId { get; set; }

    public int StreatId { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Streat Streat { get; set; } = null!;

    public virtual Zipcode Zipcode { get; set; } = null!;
}
