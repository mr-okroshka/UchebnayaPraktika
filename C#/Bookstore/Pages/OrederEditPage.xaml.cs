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
using Point = Bookstore.Models.Point;

namespace Bookstore.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrederEditPage.xaml
    /// </summary>
    public partial class OrederEditPage : Page
    {
        private Order? order;
        private List<ComboBoxItem<OrderStatus>> orderStatusComboBox = new(); 
        private List<ComboBoxItem<Point>> orderPointComboBox = new();
        public OrederEditPage(Order? order)
        {
            InitializeComponent();

            this.order = order;

            cbOrderStatus.ItemsSource = orderStatusComboBox = DB.Context.OrderStatuses.Select(x => new ComboBoxItem<OrderStatus>(x.Name, x)).ToList();
            cbPoint.ItemsSource = orderPointComboBox = DB.Context.Points.ToList().Select(x => new ComboBoxItem<Point>(new PointViewModel(x).Address, x)).ToList();
            cbOrderStatus.SelectedIndex = 0;
            cbPoint.SelectedIndex = 0;


            if (order == null)
                return;
            tbCode.Text = order.Code.ToString();
            cbOrderStatus.SelectedItem = orderStatusComboBox.Where(x => x.Value.Id == order.StatusId).FirstOrDefault();
            cbPoint.SelectedItem = orderPointComboBox.Where(x => x.Value.Id == order.PointId).FirstOrDefault();
            dpFinishDate.SelectedDate = order.FinishDate?.ToDateTime(TimeOnly.MinValue);
            dpStartDate.SelectedDate = order.OrderDate.ToDateTime(TimeOnly.MinValue);
        }

        private void btSave_Click(object sender, RoutedEventArgs e)
        {
            Order? savedOrder = order;
            bool result = DB.BeginTransaction(() =>
            {
                Order editOrder = order == null ? new Order() { UserId = 1 } : DB.Context.Orders.FirstOrDefault(x => x.Id == order.Id) ?? throw new Exception("Заказ не найден в БД!");
                if (!((int.TryParse(tbCode.Text, out int code) && !DB.Context.Orders.Where(x => x.Code == code).Any())||order?.Code == code))
                    throw new Exception("Код введен не верно либо этот код уже используется!");
                editOrder.Code = code;
                editOrder.StatusId = (cbOrderStatus.SelectedItem as ComboBoxItem<OrderStatus>)?.Value.Id??throw new Exception("Укажите статус!");
                editOrder.PointId = (cbPoint.SelectedItem as ComboBoxItem<Point>)?.Value.Id ?? throw new Exception("Укажите пункт выдачи!");
                if (dpStartDate.SelectedDate == null)
                    throw new Exception("Укажите дату");
                if (dpFinishDate.SelectedDate == null)
                    throw new Exception("Укажите  дату выдачи");
                editOrder.OrderDate = DateOnly.FromDateTime(dpStartDate.SelectedDate.Value);
                editOrder.FinishDate = DateOnly.FromDateTime(dpFinishDate.SelectedDate.Value);

                if(order == null)
                    DB.Context.Orders.Add(editOrder);
                savedOrder = editOrder;
                return true;
            });
            if(result)
            {
                MessageBox.Show("Успех!");
                order = savedOrder;
            }


        }

        private void btRemove_Click(object sender, RoutedEventArgs e)
        {
            bool tResult = DB.BeginTransaction(() =>
            {
                if (order == null || !DB.Context.Orders.Where(x => x.Id == order.Id).Any())
                    return false;
                if (MessageBox.Show("Вы уверены что хотити удалить этот товар?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
                    return false;
                foreach (var removeList in DB.Context.OrderLists.Where(x => x.Orders == order.Id).ToList())
                    DB.Context.OrderLists.Remove(removeList);

                DB.Context.Orders.Remove(order);
                return true;
            });

            if (tResult)
            {
                MainWindow.Window!.ToHomePage();
            }
        }
    }
}
