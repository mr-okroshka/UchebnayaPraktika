using System;
using System.Collections.Generic;

namespace Bookstore.Models;

public partial class Order
{
    public int Id { get; set; }

    public DateOnly OrderDate { get; set; }

    public DateOnly? FinishDate { get; set; }

    public int PointId { get; set; }

    public int UserId { get; set; }

    public int Code { get; set; }

    public int StatusId { get; set; }

    public virtual ICollection<OrderList> OrderLists { get; set; } = new List<OrderList>();

    public virtual Point Point { get; set; } = null!;

    public virtual OrderStatus Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
