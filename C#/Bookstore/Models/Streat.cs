using System;
using System.Collections.Generic;

namespace Bookstore.Models;

public partial class Streat
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int CityId { get; set; }

    public virtual City City { get; set; } = null!;

    public virtual ICollection<Point> Points { get; set; } = new List<Point>();
}
