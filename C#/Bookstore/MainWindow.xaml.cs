using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Bookstore.ViewModels;
using Bookstore.WrapModels;

namespace Bookstore
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static MainWindow? Window;

        private User user;
        public User User { get => user; } 
        public string PageName { get => (mainFrame.Content as Page)?.Title ?? string.Empty; }

        public MainWindow(User user)
        {
            InitializeComponent();
            Window = this;
            this.user = user;
            AddPage("Список товаров", () => new Pages.ProductSelectionPage());
            if(user.CanViewOrders)
                AddPage("Список заказов", () => new Pages.OrderSelectionPage());

            ToHomePage();

            DataContext = this;
        }
        public void OpenPage(Page page)
        {
            if(mainFrame.Content?.GetType() != page?.GetType() ) 
                mainFrame.Navigate(page);
        }
        private void AddPage(string title, PageOpenDelegate pageCreate)
        {
            PageView view = new PageView(title);
            view.PageCreation += pageCreate;
            lbPages.Items.Add(view);
        }
        private void btGoForward_Click(object sender, RoutedEventArgs e)
        {
            if(mainFrame.CanGoForward)
                mainFrame.GoForward();
        }

        private void btGoBack_Click(object sender, RoutedEventArgs e)
        {
            if(mainFrame.CanGoBack)
                mainFrame.GoBack();
        }

        private void lbPages_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            PageView? pageView = lbPages.SelectedItem as PageView;

            if (pageView == null)
                return;
            pageView.Selected();
            lbPages.SelectedItem = null;
        }

        private void mainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            btGoBack.IsEnabled = mainFrame.CanGoBack;
            btGoForward.IsEnabled = mainFrame.CanGoForward;
        }
        public void ToHomePage()
        {
            if(mainFrame.HasContent)
                mainFrame.RemoveBackEntry();
            OpenPage(new Pages.ProductSelectionPage());
        }
    }
}