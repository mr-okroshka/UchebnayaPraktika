using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Bookstore.Models;
using Bookstore.WrapModels;

namespace Bookstore.ViewModels
{
    public class PointViewModel
    {
        private Point point;

        public PointViewModel(Point point)
        {
            this.point = point;
            Address = "-";
            Streat? streat = DB.Context.Streats.Where(x => x.Id == point.StreatId).FirstOrDefault();
            if (streat == null) return;
            City? city = DB.Context.Cities.Where(x => x.Id == streat.CityId).FirstOrDefault();
            if (city == null) return;
            string house = point.House.ToString()??"-";

            Address = $"{city.Name} {streat.Name} {house}";

        }

        public string Address { get; }
    }
}
