using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Bookstore.Models;
using Bookstore.ViewModels;
using Bookstore.WrapModels;

namespace Bookstore.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductSelectionPage.xaml
    /// </summary>
    public partial class ProductSelectionPage : Page
    {

        private List<Product> listBoxProducts = new List<Product>();
        private List<ProductView> viewModels = new List<ProductView>();

        public ProductSelectionPage()
        {
            InitializeComponent();
            DB.OnCntextUpdate += DB_Update;
            btAddNewProduct.Visibility = MainWindow.Window!.User.CanEdit ? Visibility.Visible : Visibility.Hidden;
            dpFilter.Visibility = MainWindow.Window!.User.CanFiltration ? Visibility.Visible : Visibility.Hidden;
            LoadDBData();
        }
        private void LoadDBData()
        {
            lbProducts.ItemsSource = null;
            cbFilter.ItemsSource = null;
            cbSort.ItemsSource = null;

            listBoxProducts = DB.Context.Products.ToList();
            viewModels = listBoxProducts.Select(p => new ProductView(p)).ToList();

            ComboboxFiltrationRule[] productFiltrationRules =
            {
                new ComboboxFiltrationRule("Все диапазоны",y=>y.Where(x=>true).ToList()),
                new ComboboxFiltrationRule("0-12,99%",y=>y.Where(x => x.Discount >= 0 && x.Discount < 13).ToList()),
                new ComboboxFiltrationRule("13-16,99%",y=>y.Where(x => x.Discount >= 13 && x.Discount < 17).ToList()),
                new ComboboxFiltrationRule("17%",y=>y.Where(x => x.Discount >= 17).ToList()),
            };
            ComboboxFiltrationRule[] productSortRules =
            {
                new ComboboxFiltrationRule ("Количество (по возростанию)",x=>x.OrderBy(y=>y.Count).ToList()),
                new ComboboxFiltrationRule ("Количество (по убыванию)",x=>x.OrderByDescending(y=>y.Count).ToList()),
                new ComboboxFiltrationRule ("Цена (по возростанию)",x=>x.OrderBy(y=>y.Price).ToList()),
                new ComboboxFiltrationRule ("Цена (по убыванию)",x=>x.OrderByDescending(y=>y.Price).ToList())
            };

            cbFilter.ItemsSource = productFiltrationRules;
            cbSort.ItemsSource = productSortRules;

            cbFilter.SelectedIndex = 0;
            cbSort.SelectedIndex = 0;
            FilterUpdate();
        }
        private void DB_Update()
        {
            LoadDBData();
        }

        private void FilterUpdate()
        {
            lbProducts.ItemsSource = null;
            
            var viewModelsFiltered = viewModels;
            viewModelsFiltered = viewModelsFiltered.Where(x => String.Join(' ', x.Name, x.Description, x.Category, x.Unit, x.Manufactur, x.Supplier).ToLower().Contains(tbFind.Text.ToLower().Trim())).ToList();

            ComboboxFiltrationRule? productFiltrationRule = cbFilter.SelectedItem as ComboboxFiltrationRule;
            ComboboxFiltrationRule? productSortRule = cbSort.SelectedItem as ComboboxFiltrationRule;

            viewModelsFiltered = productFiltrationRule?.Rule(viewModelsFiltered)?? viewModelsFiltered;
            viewModelsFiltered = productSortRule?.Rule(viewModelsFiltered)?? viewModelsFiltered;
            lbProducts.ItemsSource = viewModelsFiltered;
            lbProducts.UpdateLayout();
        }
        private void tbFind_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterUpdate();
        }

        private void cbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterUpdate();

        }

        private void cbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterUpdate();

        }

        private void btAddNewProduct_Click(object sender, RoutedEventArgs e)
        {
            if (!MainWindow.Window!.User.CanEdit)
                return;
            MainWindow.Window!.OpenPage(new Pages.ProductEditPage(null));
        }

        private void lbProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!MainWindow.Window!.User.CanEdit)
                return;
            ProductView? v = lbProducts.SelectedItem as ProductView;
            if(v == null) return;
            MainWindow.Window!.OpenPage(new Pages.ProductEditPage(v.Product));
        }
    }

    public class ComboboxFiltrationRule
    {
        public ComboboxFiltrationRule(string name, Func<List<ProductView>, List<ProductView>> rule)
        {
            Name = name;
            Rule = rule;
        }

        public string Name { get;private set; }
        public Func<List<ProductView>, List<ProductView>> Rule {  get; private set; }
    }
    }
