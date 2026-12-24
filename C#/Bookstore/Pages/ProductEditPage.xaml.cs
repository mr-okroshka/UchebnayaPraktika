using Bookstore.Models;
using Bookstore.ViewModels;
using Bookstore.WrapModels;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace Bookstore.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductEditPage.xaml
    /// </summary>
    public partial class ProductEditPage : Page
    {
        private Product? product;
        private List<CheckBoxSupplierItem> suppliersChecked = new List<CheckBoxSupplierItem>();
        private string? newImagePath = null;
        public ProductEditPage(Product? product)
        {
            InitializeComponent();
            suppliersChecked = WrapModels.DB.Context.Suppliers.Select(x => new CheckBoxSupplierItem(x.Name, x)).ToList();
            lbSuppliers.ItemsSource = suppliersChecked;

            var categories = WrapModels.DB.Context.Categories.Select(x => new ComboBoxItem<Category>(x.Name ?? string.Empty, x)).ToList();
            var manufactures = WrapModels.DB.Context.Manufactures.Select(x => new ComboBoxItem<Manufacture>(x.Name ?? string.Empty, x)).ToList();
            var units = WrapModels.DB.Context.Units.Select(x => new ComboBoxItem<Unit>(x.Name ?? string.Empty, x)).ToList();

            cbCategory.ItemsSource = categories;
            cbManufacture.ItemsSource = manufactures;
            cbUnit.ItemsSource = units;
            tbId.IsReadOnly = false;
            if (product == null)
                return;
            this.product = product;
            var productView = new ProductView(product);

            tbId.Text = product.Id;
            tbId.IsReadOnly = true;
            tbName.Text = product.Name;
            tbDescription.Text = product.Description;
            tbDiscount.Text = tbDiscount.ToString();
            tbCount.Text = productView.Count.ToString();
            tbPrice.Text = product.Pice.ToString();
            igProduct.Source = productView.Image;
            igProduct.UpdateLayout();

            foreach (var cb in suppliersChecked)
            {
                cb.IsChecked = WrapModels.DB.Context.SupplierLists.Where(x => x.ProductId == product.Id && x.SupplierId == cb.Supplier.Id).Any();
            }
           

            cbCategory.SelectedItem = categories.Where(x=>x.Value.Id == product.CategoryId).FirstOrDefault();
            cbManufacture.SelectedItem = manufactures.Where(x=>x.Value.Id == product.ManufactureId).FirstOrDefault();
            cbUnit.SelectedItem = units.Where(x=>x.Value.Id == product.UnitId).FirstOrDefault();
        }

        public class CheckBoxSupplierItem
        {
            public CheckBoxSupplierItem(string name, Supplier supplier)
            {
                Name = name;
                Supplier = supplier;
            }

            public string Name { get; private set; }
            public bool IsChecked { get; set; } = false;
            public Supplier Supplier { get; private set; }
        }
        private string SaveImage(string path,Product product)
        {
            if (path == null || !File.Exists(path))
                return string.Empty;
            if (!string.IsNullOrWhiteSpace(product.Image))
                File.Delete(Path.Combine(AppContext.BaseDirectory, "images", product.Image));

            string fileName = $"{product.Id}{Path.GetExtension(path)}";
            File.Copy(path, Path.Combine(AppContext.BaseDirectory,"images",fileName), true);
            return fileName;
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string? lPath = newImagePath;
            try
            {
                OpenFileDialog selectImageDialog = new OpenFileDialog();

                if(selectImageDialog.ShowDialog()==true)
                {
                    string p = selectImageDialog.FileName;
                    BitmapImage image = new BitmapImage();
                    image.BeginInit();
                    image.UriSource = new Uri(p,UriKind.Absolute);
                    image.EndInit();
                    if (image.Height > 300 || image.Width > 200)
                        throw new Exception("Разрешение изображения не может быть больше 300x200 пикселей!");
                    igProduct.Source = image;
                    newImagePath = p;
                }
            }
            catch (Exception ex)
            {
                newImagePath = lPath;
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btSave_Click(object sender, RoutedEventArgs e)
        {
            Product? cProduct = product;
            bool transacion = DB.BeginTransaction(()=>
            {
                bool addToDB = false;
                if (cProduct == null)
                {
                    cProduct = new Product();
                    if(!new Regex("^\\S{6}$").IsMatch(tbId.Text))
                    {
                        throw new Exception("Неверный артикул");
                    }
                    cProduct.Id = tbId.Text;
                    addToDB = true;
                }
                cProduct.Name = tbName.Text;
                cProduct.Description = tbDescription.Text;

                cProduct.CategoryId = (cbCategory.SelectedItem as ComboBoxItem<Category>)!.Value.Id;
                cProduct.ManufactureId = (cbManufacture.SelectedItem as ComboBoxItem<Manufacture>)!.Value.Id;
                cProduct.UnitId = (cbUnit.SelectedItem as ComboBoxItem<Unit>)!.Value.Id;

                if (decimal.TryParse(tbPrice.Text, out decimal price) && price > 0)
                    cProduct.Pice = price;
                else
                    throw new Exception("Введитек цену!");

                if (int.TryParse(tbDiscount.Text, out int discount) && discount >= 0 && discount <= 100)
                    cProduct.Discount = discount;
                else
                    throw new Exception("Введитек скидку!");

                if (int.TryParse(tbCount.Text, out int count) && count >= 0)
                {
                    Stock? stock = DB.Context.Stocks.Where(x=>x.ProductId == cProduct.Id).FirstOrDefault();
                    if(stock == null)
                    {
                        stock = new Stock() { ProductId = cProduct.Id };
                        DB.Context.Stocks.Add(stock);
                    }
                    stock.StockCount = count;
                }
                else
                    throw new Exception("Введитек количество!");
                foreach (var supplier in DB.Context.SupplierLists.Where(x=>x.ProductId==cProduct.Id).ToList())
                {
                    DB.Context.SupplierLists.Remove(supplier);
                }
                foreach (var supplier in suppliersChecked)
                {
                    if (supplier.IsChecked)
                        DB.Context.SupplierLists.Add(new SupplierList() { ProductId = cProduct.Id, SupplierId = supplier.Supplier.Id });
                }
                if (newImagePath != null)
                {
                    cProduct.Image = SaveImage(newImagePath, cProduct);
                }

                if(addToDB)
                    DB.Context.Products.Add(cProduct);
                
                return true;
            });
            if(transacion)
            {
                product = cProduct;
                MessageBox.Show("Товар сохранен","Успех");
            }    
        }
        private void btDelete_Click(object sender, RoutedEventArgs e)
        {
            bool tResult = DB.BeginTransaction(() =>
            {
                if (product == null || !DB.Context.Products.Where(x=>x.Id == product.Id).Any())
                    return false;

                if(DB.Context.OrderLists.Where(x=>x.Product == product.Id).Any())
                {
                    throw new Exception("Для этого твара есть заказы");
                }
                if (MessageBox.Show("Вы уверены что хотити удалить этот товар?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
                    return false;
                foreach (var removeStock in DB.Context.Stocks.Where(x=>x.ProductId == product.Id).ToList())
                    DB.Context.Stocks.Remove(removeStock);
                foreach (var removeSuppliesList in DB.Context.SupplierLists.Where(x => x.ProductId == product.Id).ToList())
                    DB.Context.SupplierLists.Remove(removeSuppliesList);
                DB.Context.Products.Remove(product);
                return true;
            });

            if(tResult)
            {
                MainWindow.Window!.ToHomePage();
            }
        }
    }
}
