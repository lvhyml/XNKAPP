using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
using XNKApp.Control.ViewModels;
using XNKApp.Utils;

namespace XNKApp.Views
{
    /// <summary>
    /// Interaction logic for AddStatusWindow.xaml
    /// </summary>
    public partial class AddStatusWindow : MetroWindow
    {
        List<ProductStatusViewModel> status = new List<ProductStatusViewModel>();
        public PopStatusProductView popStatusProductView { get; set; }
        public ProductStatusViewModel ItemStatusClick { get; set; }
        public AddStatusWindow()
        {
            InitializeComponent();

            status.Add(new ProductStatusViewModel("Hàng mới 100%",false));
            status.Add(new ProductStatusViewModel("Phế liệu gỗ", false));

            this.Dispatcher.Invoke(() =>
            {
                ic_status.ItemsSource = null;
                ic_status.ItemsSource = status;
            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void Item_Status_Click(object sender, RoutedEventArgs e)
        {
            CheckBox btn = (CheckBox)sender;
            ItemStatusClick = btn.DataContext as ProductStatusViewModel;
            ItemStatusClick.IsCheckSelect = btn.IsChecked.Value;
            popStatusProductView.isCheckSelAll = false;
            popStatusProductView.SelectAllStatus.IsChecked = false;
            popStatusProductView.searchTab.ItemProductStatusClick = btn.DataContext as ProductStatusViewModel;
            if (popStatusProductView.searchTab.ListProductStatusViewModels == null) popStatusProductView.searchTab.ListProductStatusViewModels = new List<ProductStatusViewModel>();
            if (ItemStatusClick.IsCheckSelect)
            {
                popStatusProductView.searchTab.ListProductStatusViewModels.Add(popStatusProductView.searchTab.ItemProductStatusClick);
                popStatusProductView.searchTab.ItemProductStatusClick.IsCheckSelect = false;
            }
            else
            {
                popStatusProductView.searchTab.ListProductStatusViewModels.Remove(popStatusProductView.searchTab.ItemProductStatusClick);
            }
            this.Dispatcher.Invoke(() =>
            {
                popStatusProductView.ic_status.ItemsSource = null;
                popStatusProductView.ic_status.ItemsSource = popStatusProductView.searchTab.ListProductStatusViewModels;
                popStatusProductView.searchTab.ic_product_status.ItemsSource = null;
                popStatusProductView.searchTab.ic_product_status.ItemsSource = popStatusProductView.searchTab.ListProductStatusViewModels;
                popStatusProductView.searchTab.btn_find.Visibility = Visibility.Visible;
                popStatusProductView.searchTab.tbl_count_status.Text = "(" + popStatusProductView.searchTab.ListProductStatusViewModels.Count().ToString() + ")";
                popStatusProductView.tbl_count_status.Text = "(" + popStatusProductView.searchTab.ListProductStatusViewModels.Count().ToString() + ")";

            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void CloseImageButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Global.Printblock_Screen_Capture(this);
        }
    }
}
