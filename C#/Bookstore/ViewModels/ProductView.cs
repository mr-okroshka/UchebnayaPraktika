using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Bookstore.Models;
using Bookstore.WrapModels;

namespace Bookstore.ViewModels
{
    public class ProductView
    {
        private Product product;
        public ProductView(Product product)
        {
            this.product = product;
            Image = new BitmapImage();
            Image.BeginInit();
            string path = Path.Combine(AppContext.BaseDirectory,"images",product?.Image??"");

            if (product?.Image == null||path == null || !File.Exists(path))
                Image.UriSource = new Uri("/Resources/picture.png", UriKind.Relative);
            else
                Image.UriSource = new Uri(path, UriKind.Absolute);
            Image.EndInit();


            Category = DB.Context.Categories.Where(x=>x.Id==product!.CategoryId).FirstOrDefault()?.Name??string.Empty;
            Name = product?.Name??string.Empty;
            Description = product?.Description ?? string.Empty;
            Manufactur = DB.Context.Manufactures.Where(x => x.Id == product!.ManufactureId).FirstOrDefault()?.Name ?? string.Empty;
            string[] suplies = DB.Context.SupplierLists.Where(x => x.ProductId == product!.Id).Join(DB.Context.Suppliers,x=>x.SupplierId,y=>y.Id,(x,y)=>y.Name).ToArray();
            Supplier = String.Join(", ", suplies);
            Price = product?.Pice??0;
            Unit = DB.Context.Units.Where(x=>x.Id == product!.UnitId).FirstOrDefault()?.Name??string.Empty;
            Count = DB.Context.Stocks.Where(x=>x.ProductId == product!.Id).FirstOrDefault()?.StockCount??0;
            Discount = product?.Discount ?? 0;
            BackgroundBrush = Discount>25? new SolidColorBrush(Color.FromRgb(0x23, 0xE1, 0xEF)) : Brushes.Transparent;
            BackgroundBrush = Count > 0 ? BackgroundBrush : Brushes.Gray;
        }

        public Product Product=> product;
        public BitmapImage Image { get; }
        public Brush BackgroundBrush { get;}

        public string Category { get; }
        public string Name { get; }
        public string Description { get; }
        public string Manufactur { get; }
        public string Supplier { get; }
        public decimal Price { get; }
        public string Unit { get; }
        public int Count { get; }
        public int Discount {  get; }
        public decimal DiscountPrice => Price - (Price * Discount / 100m);
        public bool HasDiscount => Discount > 0;
        public decimal FinalPrice => HasDiscount ? DiscountPrice : Price;
    }
}
