using Bookstore.WrapModels;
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
using System.Windows.Shapes;

namespace Bookstore
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }
        private void Login(User user)
        {
            MainWindow window = new MainWindow(user);
            window.Show();
            Close();
        }
        private void btLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string login = tbLogin.Text;
                string password = pbPassword.Password;
                if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(password))
                    throw new Exception("Введите лоин и пароль!");
                User user = new User(tbLogin.Text, pbPassword.Password);
                Login(user);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,"Ошибка",MessageBoxButton.OK,MessageBoxImage.Error);
            }
        }

        private void btLoginGuest_Click(object sender, RoutedEventArgs e)
        {
            Login(new User());
        }
    }
}
