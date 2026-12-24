using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bookstore.Models;
using Bookstore.WrapModels;

namespace Bookstore.ViewModels
{
    internal class OrderViewModel
    {
        private Order order;

        public OrderViewModel(Order order)
        {
            this.order = order;
            Status = DB.Context.OrderStatuses.Where(x=>x.Id == order.StatusId).FirstOrDefault()?.Name??"";
            Point? point = DB.Context.Points.Where(x => x.Id == order.PointId).FirstOrDefault();

            if (point != null)
            {
               Address = new PointViewModel(point).Address;
            }
        }

        public Order Order => order;
        public string Address { get; }
        public int Code => order.Code;
        public string Status { get; }
        public DateOnly StartDate => order.OrderDate;
        public DateOnly? FinishDate => order.FinishDate;

    }
}
