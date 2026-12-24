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
    /// Логика взаимодействия для OrderSelectionPage.xaml
    /// </summary>
    public partial class OrderSelectionPage : Page
    {
        private List<Order> orders = new();
        private List<OrderViewModel> viewModels = new();
        public OrderSelectionPage()
        {
            InitializeComponent();
            DB.OnCntextUpdate += DB_OnCntextUpdate;
            DB_OnCntextUpdate();
        }

        private void DB_OnCntextUpdate()
        {
            orders = DB.Context.Orders.ToList();
            viewModels = orders.Select(o => new OrderViewModel(o)).ToList();
            lbOrderList.ItemsSource = viewModels;
            btAddOrder.Visibility = MainWindow.Window!.User.CanEdit ? Visibility.Visible:Visibility.Hidden ;
        }

        private void btAddOrder_Click(object sender, RoutedEventArgs e)
        {
            if(!MainWindow.Window!.User.CanEdit)
                return;
            MainWindow.Window!.OpenPage(new Pages.OrederEditPage(null));
        }

        private void lbOrderList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!MainWindow.Window!.User.CanEdit)
                return;

            OrderViewModel? vm = lbOrderList.SelectedItem as OrderViewModel;
            if (vm == null)
                return;
            MainWindow.Window!.OpenPage(new Pages.OrederEditPage(vm.Order));

        }
    }
}
