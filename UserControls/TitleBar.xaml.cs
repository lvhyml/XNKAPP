using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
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
using XNKApp.Utils;
using XNKApp.ViewModels;
using XNKApp.ViewModels.Commands;
using XNKApp.Views;

namespace XNKApp.UserControls
{
    /// <summary>
    /// Interaction logic for TitleBar.xaml
    /// </summary>
    /// 
    public enum TypeTab
    {
        Search = 0,
        Cost = 1,
        Service = 2,
        Product = 3,
        Profile = 4,
        Admin = 5,
    }

    public partial class TitleBar : UserControl
    {
        public bool IsFullScreen { get; set; }
        public MainWindow MainWindow { get; set; }
        public TitleBarModel TitleBarModel { get; set; }
        public TypeTab CurrentTab { get; set; }


        public TitleBar()
        {
            InitializeComponent();
            DataContext = TitleBarModel = new TitleBarModel();
            TitleBarModel.MainViewWindow = MainWindow;
            TitleBarModel.TitleBar = this;

            TitleBarModel.Username = Global.InfoUsernameModel.username;
            if (Global.InfoUsernameModel.type.Equals("exporter"))
            {
                tbl_type_user.Text = "For Exporter";
            }
            else
            {
                tbl_type_user.Text = "For Importer";
            }
            if (Global.InfoUsernameModel.owner.Equals("1"))
            {
                main_Administration.Visibility = Visibility.Visible;
                CurrentTab = TypeTab.Search;
                activeTab(main_Search);
                inactiveTab(main_Price);
                inactiveTab(main_Administration);
                inactiveTab(main_Service);
                inactiveTab(main_ProductMe);
            }
            else
            {
                CurrentTab = TypeTab.Search;
                activeTab(main_Search);
                inactiveTab(main_Price);
                inactiveTab(main_Service);
                inactiveTab(main_ProductMe);
                //main_Search.IsEnabled = false;
                //main_Price.IsEnabled = false;
                //main_Service.IsEnabled = false;
                //main_ProductMe.IsEnabled = false;
            }
        }

        public void RefreshTree()
        {
            // Clear dữ liệu Camera đã cache
            this.Dispatcher.Invoke(() =>
            {
                if (Global.InfoUsernameModel.active.Equals("1"))
                {
                    TitleBarModel.MainViewWindow.SearchTab.BusyIndicator.IsActive = true;
                    TitleBarModel.MainViewWindow.SearchTab.search_not_actived.Visibility = Visibility.Collapsed;
                    TitleBarModel.MainViewWindow.SearchTab.search_actived.Visibility = Visibility.Visible;
                    TitleBarModel.MainViewWindow.SearchTab.txt_Search.Text = "";
                    TitleBarModel.MainViewWindow.SearchTab.ic_country.ItemsSource = null;
                    TitleBarModel.MainViewWindow.SearchTab.ic_size.ItemsSource = null;
                    TitleBarModel.MainViewWindow.SearchTab.ic_price.ItemsSource = null;
                    TitleBarModel.MainViewWindow.SearchTab.ic_product_status.ItemsSource = null;
                    TitleBarModel.MainViewWindow.SearchTab.lv_item_product.ItemsSource = null;
                    TitleBarModel.MainViewWindow.SearchTab.domains.Clear();
                    TitleBarModel.MainViewWindow.SearchTab.mcChart.Visibility = Visibility.Collapsed;
                    TitleBarModel.MainViewWindow.SearchTab.lv_info_company.Visibility = Visibility.Collapsed;
                    TitleBarModel.MainViewWindow.SearchTab.tbl_count_country.Text = "";
                    TitleBarModel.MainViewWindow.SearchTab.tbl_count_interested.Text = "";
                    TitleBarModel.MainViewWindow.SearchTab.tbl_count_status.Text = "";
                    TitleBarModel.MainViewWindow.SearchTab.workerLoadSearch.RunWorkerAsync();
                }
                else
                {
                    TitleBarModel.MainViewWindow.SearchTab.search_actived.Visibility = Visibility.Collapsed;
                    TitleBarModel.MainViewWindow.SearchTab.search_not_actived.Visibility = Visibility.Visible;
                }
            }, System.Windows.Threading.DispatcherPriority.Render);
            
        }

        private void main_Search_Click(object sender, RoutedEventArgs e)
        {
            if (Global.InfoUsernameModel.active.Equals("1"))
            {
                if (Global.InfoUsernameModel.owner.Equals("1"))
                {
                    main_Search.IsEnabled = true;
                    activeTab(main_Search);
                    inactiveTab(main_Price);
                    inactiveTab(main_Administration);
                    inactiveTab(main_Service);
                    inactiveTab(main_ProductMe);
                    CurrentTab = TypeTab.Search;
                    MainWindow.SearchTab.Visibility = Visibility.Visible;
                    MainWindow.CostCalculatingTab.Visibility = Visibility.Collapsed;
                    MainWindow.ServiceTab.Visibility = Visibility.Collapsed;
                    MainWindow.ProductTab.Visibility = Visibility.Collapsed;
                    MainWindow.AdministrationTab.Visibility = Visibility.Collapsed;
                    MainWindow.PersonProfileTab.Visibility = Visibility.Collapsed;
                    MainWindow.CompanyProfileTab.Visibility = Visibility.Collapsed;
                    //RefreshTree();
                }
                else
                {
                    main_Search.IsEnabled = true;
                    activeTab(main_Search);
                    inactiveTab(main_Price);
                    inactiveTab(main_Service);
                    inactiveTab(main_ProductMe);
                    CurrentTab = TypeTab.Search;
                    MainWindow.SearchTab.Visibility = Visibility.Visible;
                    MainWindow.CostCalculatingTab.Visibility = Visibility.Collapsed;
                    MainWindow.ServiceTab.Visibility = Visibility.Collapsed;
                    MainWindow.ProductTab.Visibility = Visibility.Collapsed;
                    MainWindow.AdministrationTab.Visibility = Visibility.Collapsed;
                    MainWindow.PersonProfileTab.Visibility = Visibility.Collapsed;
                    MainWindow.CompanyProfileTab.Visibility = Visibility.Collapsed;
                    //RefreshTree();
                }
            }
            else
            {
                activeTab(main_Search);
                CurrentTab = TypeTab.Search;
                MainWindow.SearchTab.Visibility = Visibility.Visible;
                MainWindow.CostCalculatingTab.Visibility = Visibility.Collapsed;
                MainWindow.ServiceTab.Visibility = Visibility.Collapsed;
                MainWindow.ProductTab.Visibility = Visibility.Collapsed;
                MainWindow.PersonProfileTab.Visibility = Visibility.Collapsed;
                MainWindow.CompanyProfileTab.Visibility = Visibility.Collapsed;
            }

        }

        private void main_Price_Click(object sender, RoutedEventArgs e)
        {
            if (Global.InfoUsernameModel.active.Equals("1"))
            {
                if (Global.InfoUsernameModel.owner.Equals("1"))
                {
                    inactiveTab(main_Administration);
                    main_Price.IsEnabled = true;
                    activeTab(main_Price);
                    inactiveTab(main_Search);
                    inactiveTab(main_Service);
                    inactiveTab(main_ProductMe);
                    CurrentTab = TypeTab.Cost;
                    MainWindow.SearchTab.Visibility = Visibility.Collapsed;
                    MainWindow.CostCalculatingTab.Visibility = Visibility.Visible;
                    MainWindow.ServiceTab.Visibility = Visibility.Collapsed;
                    MainWindow.ProductTab.Visibility = Visibility.Collapsed;
                    MainWindow.AdministrationTab.Visibility = Visibility.Collapsed;
                    MainWindow.CompanyProfileTab.Visibility = Visibility.Collapsed;
                    MainWindow.PersonProfileTab.Visibility = Visibility.Collapsed;
                }
                else
                {
                    main_Price.IsEnabled = true;
                    activeTab(main_Price);
                    inactiveTab(main_Search);
                    inactiveTab(main_Service);
                    inactiveTab(main_ProductMe);
                    CurrentTab = TypeTab.Cost;
                    MainWindow.SearchTab.Visibility = Visibility.Collapsed;
                    MainWindow.CostCalculatingTab.Visibility = Visibility.Visible;
                    MainWindow.ServiceTab.Visibility = Visibility.Collapsed;
                    MainWindow.ProductTab.Visibility = Visibility.Collapsed;
                    MainWindow.CompanyProfileTab.Visibility = Visibility.Collapsed;
                    MainWindow.PersonProfileTab.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void main_Service_Click(object sender, RoutedEventArgs e)
        {
            if (Global.InfoUsernameModel.active.Equals("1"))
            {
                if (Global.InfoUsernameModel.owner.Equals("1"))
                {
                    inactiveTab(main_Administration);
                    main_Service.IsEnabled = true;
                    activeTab(main_Service);
                    inactiveTab(main_Price);
                    inactiveTab(main_Search);
                    inactiveTab(main_ProductMe);
                    CurrentTab = TypeTab.Service;
                    MainWindow.SearchTab.Visibility = Visibility.Collapsed;
                    MainWindow.CostCalculatingTab.Visibility = Visibility.Collapsed;
                    MainWindow.ServiceTab.Visibility = Visibility.Visible;
                    MainWindow.ProductTab.Visibility = Visibility.Collapsed;
                    MainWindow.AdministrationTab.Visibility = Visibility.Collapsed;
                    MainWindow.CompanyProfileTab.Visibility = Visibility.Collapsed;
                    MainWindow.PersonProfileTab.Visibility = Visibility.Collapsed;
                }
                else
                {
                    main_Service.IsEnabled = true;
                    activeTab(main_Service);
                    inactiveTab(main_Price);
                    inactiveTab(main_Search);
                    inactiveTab(main_ProductMe);
                    CurrentTab = TypeTab.Service;
                    MainWindow.SearchTab.Visibility = Visibility.Collapsed;
                    MainWindow.CostCalculatingTab.Visibility = Visibility.Collapsed;
                    MainWindow.ServiceTab.Visibility = Visibility.Visible;
                    MainWindow.ProductTab.Visibility = Visibility.Collapsed;
                    MainWindow.CompanyProfileTab.Visibility = Visibility.Collapsed;
                    MainWindow.PersonProfileTab.Visibility = Visibility.Collapsed;
                }

            }
        }

        private void main_ProductMe_Click(object sender, RoutedEventArgs e)
        {
            if (Global.InfoUsernameModel.active.Equals("1"))
            {
                if (Global.InfoUsernameModel.owner.Equals("1"))
                {
                    inactiveTab(main_Administration);
                    main_ProductMe.IsEnabled = true;
                    activeTab(main_ProductMe);
                    inactiveTab(main_Price);
                    inactiveTab(main_Service);
                    inactiveTab(main_Search);
                    MainWindow.AdministrationTab.Visibility = Visibility.Collapsed;
                    CurrentTab = TypeTab.Product;
                    MainWindow.SearchTab.Visibility = Visibility.Collapsed;
                    MainWindow.CostCalculatingTab.Visibility = Visibility.Collapsed;
                    MainWindow.ServiceTab.Visibility = Visibility.Collapsed;
                    MainWindow.ProductTab.Visibility = Visibility.Visible;
                    MainWindow.CompanyProfileTab.Visibility = Visibility.Collapsed;
                    MainWindow.PersonProfileTab.Visibility = Visibility.Collapsed;
                    TitleBarModel.MainViewWindow.ProductTab.workerLoadSearch.RunWorkerAsync();

                }
                else
                {
                    main_ProductMe.IsEnabled = true;
                    activeTab(main_ProductMe);
                    inactiveTab(main_Price);
                    inactiveTab(main_Service);
                    inactiveTab(main_Search);
                    CurrentTab = TypeTab.Product;
                    MainWindow.SearchTab.Visibility = Visibility.Collapsed;
                    MainWindow.CostCalculatingTab.Visibility = Visibility.Collapsed;
                    MainWindow.ServiceTab.Visibility = Visibility.Collapsed;
                    MainWindow.ProductTab.Visibility = Visibility.Visible;
                    MainWindow.CompanyProfileTab.Visibility = Visibility.Collapsed;
                    MainWindow.PersonProfileTab.Visibility = Visibility.Collapsed;
                    TitleBarModel.MainViewWindow.ProductTab.workerLoadSearch.RunWorkerAsync();

                }
            }
        }

        private void ShowContextmenu(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            ContextMenu contextMenu = btn.ContextMenu;
            contextMenu.PlacementTarget = btn;
            contextMenu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
            contextMenu.IsOpen = true;
            if (CurrentTab == TypeTab.Search)
            {
                activeTab(main_Search);
                inactiveTab(main_Price);
                inactiveTab(main_Service);
                inactiveTab(main_ProductMe);
            }
            if (CurrentTab == TypeTab.Cost)
            {
                activeTab(main_Price);
                inactiveTab(main_Search);
                inactiveTab(main_Service);
                inactiveTab(main_ProductMe);
            }
            if (CurrentTab == TypeTab.Service)
            {
                activeTab(main_Service);
                inactiveTab(main_Price);
                inactiveTab(main_Search);
                inactiveTab(main_ProductMe);
            }
            if (CurrentTab == TypeTab.Product)
            {
                activeTab(main_ProductMe);
                inactiveTab(main_Price);
                inactiveTab(main_Service);
                inactiveTab(main_Search);
            }
        }

        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.WindowState = WindowState.Minimized;
        }

        private void btnRestore_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.WindowState = WindowState.Normal;
            btnRestore.Visibility = Visibility.Collapsed;
            btnMaximize.Visibility = Visibility.Visible;
        }

        private void btnMaximize_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.WindowState = WindowState.Maximized;
            btnMaximize.Visibility = Visibility.Collapsed;
            btnRestore.Visibility = Visibility.Visible;
        }

        private void btnCloseApp_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Hide();
        }

        private void cvHeader_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        public void activeTab(Button button)
        {
            button.Background = (Brush)new BrushConverter().ConvertFrom("#1293F6");
            button.Foreground = (Brush)new BrushConverter().ConvertFrom("#FFFFFF");
        }

        public void inactiveTab(Button button)
        {
            button.Background = (Brush)new BrushConverter().ConvertFrom("#FEFAFA");
            button.Foreground = (Brush)new BrushConverter().ConvertFrom("#76828B");
        }

        private void main_Administration_Click(object sender, RoutedEventArgs e)
        {
            main_Administration.IsEnabled = true;
            activeTab(main_Administration);
            inactiveTab(main_Service);
            inactiveTab(main_Price);
            inactiveTab(main_Search);
            inactiveTab(main_ProductMe);
            CurrentTab = TypeTab.Admin;
            MainWindow.SearchTab.Visibility = Visibility.Collapsed;
            MainWindow.CostCalculatingTab.Visibility = Visibility.Collapsed;
            MainWindow.ServiceTab.Visibility = Visibility.Collapsed;
            MainWindow.AdministrationTab.Visibility = Visibility.Visible;
            MainWindow.ProductTab.Visibility = Visibility.Collapsed;
            MainWindow.CompanyProfileTab.Visibility = Visibility.Collapsed;
            MainWindow.PersonProfileTab.Visibility = Visibility.Collapsed;
            TitleBarModel.MainViewWindow.AdministrationTab.workerLoadSearch.RunWorkerAsync();

        }
    }
}
