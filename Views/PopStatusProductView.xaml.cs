using MahApps.Metro.Controls;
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
using XNKApp.Control.ViewModels;
using XNKApp.UserControls;
using XNKApp.Utils;

namespace XNKApp.Views
{
    /// <summary>
    /// Interaction logic for PopStatusProductView.xaml
    /// </summary>
    public partial class PopStatusProductView : MetroWindow
    {
        public SearchTab searchTab { get; set; }
        public bool isCheckSelAll = false;

        List<ProductStatusViewModel> productStatus = new List<ProductStatusViewModel>();
        public PopStatusProductView()
        {
            InitializeComponent();
        }

        private void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Global.Printblock_Screen_Capture(this);

        }

        private void Status_Click(object sender, RoutedEventArgs e)
        {
          
        }

        private void CloseImageButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            searchTab.opacityBackground.Visibility = Visibility.Collapsed;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            AddStatusWindow addStatusWindow = new AddStatusWindow();
            addStatusWindow.popStatusProductView = this;
            addStatusWindow.Owner = Window.GetWindow(this);
            addStatusWindow.Show();
        }

        private void Image_Status_Click(object sender, MouseButtonEventArgs e)
        {
            Image btn = (Image)sender;
            searchTab.ItemProductStatusClick = btn.DataContext as ProductStatusViewModel;
            searchTab.ListProductStatusViewModels.Remove(searchTab.ItemProductStatusClick);
            this.Dispatcher.Invoke(() =>
            {
                ic_status.ItemsSource = null;
                ic_status.ItemsSource = searchTab.ListProductStatusViewModels;
                searchTab.ic_product_status.ItemsSource = null;
                searchTab.ic_product_status.ItemsSource = searchTab.ListProductStatusViewModels;
                searchTab.tbl_count_status.Text = "(" + searchTab.ListProductStatusViewModels.Count().ToString() + ")";
                tbl_count_status.Text = "(" + searchTab.ListProductStatusViewModels.Count().ToString() + ")";
                searchTab.btn_find.Visibility = Visibility.Visible;
                searchTab.opacityBackground.Visibility = Visibility.Visible;
            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void Item_Status_Click(object sender, RoutedEventArgs e)
        {
            CheckBox btn = (CheckBox)sender;
            searchTab.ItemProductStatusClick = btn.DataContext as ProductStatusViewModel;
            searchTab.ItemProductStatusClick.IsCheckSelect = btn.IsChecked.Value;
            isCheckSelAll = false;
            SelectAllStatus.IsChecked = false;
            if (searchTab.ItemProductStatusClick.IsCheckSelect)
            {
                productStatus.Add(searchTab.ItemProductStatusClick);
            }
            else
            {
                productStatus.Remove(searchTab.ItemProductStatusClick);
            }

        }

        private void SelectAllStatus_Click(object sender, RoutedEventArgs e)
        {
            CheckBox btn = (CheckBox)sender;

            if (btn.IsChecked.Value)
            {
                isCheckSelAll = true;
                foreach (var status in searchTab.ListProductStatusViewModels)
                {
                    status.IsCheckSelect = true;
                    productStatus.Add(status);
                }
                this.Dispatcher.Invoke(() =>
                {
                    ic_status.ItemsSource = null;
                    ic_status.ItemsSource = searchTab.ListProductStatusViewModels;
                    searchTab.ic_product_status.ItemsSource = null;
                    searchTab.ic_product_status.ItemsSource = searchTab.ListProductStatusViewModels;
                }, System.Windows.Threading.DispatcherPriority.Render);
            }
            else
            {
                isCheckSelAll = false;
                foreach (var status in searchTab.ListProductStatusViewModels)
                {
                    status.IsCheckSelect = false;
                    productStatus.Remove(status);
                }
                this.Dispatcher.Invoke(() =>
                {
                    ic_status.ItemsSource = null;
                    ic_status.ItemsSource = searchTab.ListProductStatusViewModels;
                    searchTab.ic_product_status.ItemsSource = null;
                    searchTab.ic_product_status.ItemsSource = searchTab.ListProductStatusViewModels;
                }, System.Windows.Threading.DispatcherPriority.Render);
            }
        }

        private void Image_Delete_All_Click(object sender, MouseButtonEventArgs e)
        {
            if (isCheckSelAll)
            {
                searchTab.ListProductStatusViewModels.Clear();
                this.Dispatcher.Invoke(() =>
                {
                    ic_status.ItemsSource = null;
                    ic_status.ItemsSource = searchTab.ListProductStatusViewModels;
                    searchTab.ic_product_status.ItemsSource = null;
                    searchTab.ic_product_status.ItemsSource = searchTab.ListProductStatusViewModels;
                    searchTab.tbl_count_status.Text = "(" + searchTab.ListProductStatusViewModels.Count().ToString() + ")";
                    tbl_count_status.Text = "(" + searchTab.ListProductStatusViewModels.Count().ToString() + ")";
                    searchTab.btn_find.Visibility = Visibility.Visible;
                    searchTab.opacityBackground.Visibility = Visibility.Visible;
                }, System.Windows.Threading.DispatcherPriority.Render);
            }
            else
            {
                foreach (var item in productStatus)
                {
                    searchTab.ListProductStatusViewModels.Remove(item);
                }
                this.Dispatcher.Invoke(() =>
                {
                    ic_status.ItemsSource = null;
                    ic_status.ItemsSource = searchTab.ListProductStatusViewModels;
                    searchTab.ic_product_status.ItemsSource = null;
                    searchTab.ic_product_status.ItemsSource = searchTab.ListProductStatusViewModels;
                    searchTab.tbl_count_status.Text = "(" + searchTab.ListProductStatusViewModels.Count().ToString() + ")";
                    tbl_count_status.Text = "(" + searchTab.ListProductStatusViewModels.Count().ToString() + ")";
                    searchTab.btn_find.Visibility = Visibility.Visible;
                    searchTab.opacityBackground.Visibility = Visibility.Visible;
                }, System.Windows.Threading.DispatcherPriority.Render);
            }
        }
    }
}

