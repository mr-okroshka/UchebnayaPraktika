using System;
using System.Collections.Generic;

namespace Bookstore.Models;

public partial class City
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Streat> Streats { get; set; } = new List<Streat>();
}
