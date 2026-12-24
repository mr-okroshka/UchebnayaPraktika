using System;
using System.Collections.Generic;

namespace Bookstore.Models;

public partial class Zipcode
{
    public int Id { get; set; }

    public string Zipcode1 { get; set; } = null!;

    public virtual ICollection<Point> Points { get; set; } = new List<Point>();
}
