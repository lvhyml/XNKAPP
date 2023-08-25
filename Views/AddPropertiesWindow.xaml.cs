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
using XNKApp.Models;
using XNKApp.Models.ApiModels;
using XNKApp.UserControls;
using XNKApp.Utils;
using XNKApp.ViewModels;
using XNKApp.ViewModels.Commands;

namespace XNKApp.Views
{
    /// <summary>
    /// Interaction logic for AddPropertiesWindow.xaml
    /// </summary>
    public partial class AddPropertiesWindow : MetroWindow
    {
        public AddProductWindow addProductWindow { get; set; }

        public string material { set; get; }
        public string price_min { set; get; }
        public string price_max { set; get; }
        public string length { set; get; }
        public string width { set; get; }
        public string height { set; get; }
        public string status { set; get; }
        public string dvPrice { set; get; }
        public string dvSize { set; get; }


        public List<DefaultModel> ListMaterial = new List<DefaultModel>();
        public List<DefaultModel> ListSize = new List<DefaultModel>();
        public List<DefaultModel> ListPrice = new List<DefaultModel>();
        public List<DefaultModel> ListStatus = new List<DefaultModel>();


        public AddPropertiesWindow()
        {
            InitializeComponent();
            this.comboBoxSize.SelectedIndex = 0;
            this.comboBoxPrice.SelectedIndex = 0;

        }

        private void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Global.Printblock_Screen_Capture(this);
        }

        private void CloseImageButton_Click(object sender, RoutedEventArgs e)
        {
            addProductWindow.ListMaterial = this.ListMaterial;
            addProductWindow.ListSize = this.ListSize;
            addProductWindow.ListPrice = this.ListPrice;
            addProductWindow.ListStatus = this.ListStatus;
            this.Dispatcher.Invoke(() =>
            {
                addProductWindow.ic_material.ItemsSource = null;
                addProductWindow.ic_material.ItemsSource = addProductWindow.ListMaterial;
                addProductWindow.ic_size.ItemsSource = null;
                addProductWindow.ic_size.ItemsSource = addProductWindow.ListSize;
                addProductWindow.ic_price.ItemsSource = null;
                addProductWindow.ic_price.ItemsSource = addProductWindow.ListPrice;
                addProductWindow.ic_status.ItemsSource = null;
                addProductWindow.ic_status.ItemsSource = addProductWindow.ListStatus;
            }, System.Windows.Threading.DispatcherPriority.Render);
            this.Close();
            //ListMaterial.Clear();
            //ListSize.Clear();
            //ListPrice.Clear();
            //ListStatus.Clear();
            addProductWindow.opacityBackground.Visibility = Visibility.Collapsed;
        }


        private void Add_Material_Click(object sender, RoutedEventArgs e)
        {
            if (material != null && material != "")
            {
                ListMaterial.Add(new DefaultModel(material));
            }
            else ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("CheckInput").ToString());

            this.Dispatcher.Invoke(() =>
            {
                ic_material_add.ItemsSource = null;
                ic_material_add.ItemsSource = ListMaterial;
                this.tb_add_material.Text = null;
            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void Del_Material_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            ListMaterial.Remove(btn.DataContext as DefaultModel);
            this.Dispatcher.Invoke(() =>
            {
                ic_material_add.ItemsSource = null;
                ic_material_add.ItemsSource = ListMaterial;
            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void Add_Size_Click(object sender, RoutedEventArgs e)
        {
            if (length != null && length != "" && width != null && width != "" && height != null && height != "")
            {
                if (Global.CheckTextIsNumber(this.tb_width.Text) && Global.CheckTextIsNumber(this.tb_height.Text) && Global.CheckTextIsNumber(this.tb_length.Text))
                {
                    ListSize.Add(new DefaultModel(length + "x" + width + "x" + height + " " + dvSize));
                }
                else ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("CheckTextIsNumber").ToString());
            }
            else ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("CheckInput").ToString());

            this.Dispatcher.Invoke(() =>
                {
                    ic_size_add.ItemsSource = null;
                    ic_size_add.ItemsSource = ListSize;
                    this.tb_length.Text = null;
                    this.tb_width.Text = null;
                    this.tb_height.Text = null;
                    this.comboBoxSize.SelectedIndex = 0;
                }, System.Windows.Threading.DispatcherPriority.Render);

        }

        private void Del_Size_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            ListSize.Remove(btn.DataContext as DefaultModel);
            this.Dispatcher.Invoke(() =>
            {
                ic_size_add.ItemsSource = null;
                ic_size_add.ItemsSource = ListSize;
            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void Add_Price_Click(object sender, RoutedEventArgs e)
        {

            if (price_min != null && price_min != "" && price_max != null && price_max != "")
            {
                if (Global.CheckTextIsNumber(this.tb_price_max.Text) && Global.CheckTextIsNumber(this.tb_price_min.Text))
                {
                    ListPrice.Add(new DefaultModel(price_min + "-" + price_max + " " + dvPrice));
                }
                else ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("CheckTextIsNumber").ToString());
            }
            else ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("CheckInput").ToString());

            this.Dispatcher.Invoke(() =>
            {
                ic_price_add.ItemsSource = null;
                ic_price_add.ItemsSource = ListPrice;
                this.tb_price_max.Text = null;
                this.tb_price_min.Text = null;
                this.comboBoxPrice.SelectedIndex = 0;
            }, System.Windows.Threading.DispatcherPriority.Render);

        }

        private void Del_Price_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            ListPrice.Remove(btn.DataContext as DefaultModel);
            this.Dispatcher.Invoke(() =>
            {
                ic_price_add.ItemsSource = null;
                ic_price_add.ItemsSource = ListPrice;
            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void Add_Status_Click(object sender, RoutedEventArgs e)
        {
            if (status != null && status != "")
            {
                ListStatus.Add(new DefaultModel(status));
            }
            else ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("CheckInput").ToString());

            this.Dispatcher.Invoke(() =>
            {
                ic_status_add.ItemsSource = null;
                ic_status_add.ItemsSource = ListStatus;
                this.tb_add_status.Text = null;
            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void Del_Status_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            ListStatus.Remove(btn.DataContext as DefaultModel);
            this.Dispatcher.Invoke(() =>
            {
                ic_status_add.ItemsSource = null;
                ic_status_add.ItemsSource = ListStatus;
            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void tb_add_material_TextChanged(object sender, TextChangedEventArgs e)
        {
            material = this.tb_add_material.Text;
        }

        private void tb_price_min_TextChanged(object sender, TextChangedEventArgs e)
        {
            price_min = this.tb_price_min.Text;
        }

        private void tb_price_max_TextChanged(object sender, TextChangedEventArgs e)
        {
            price_max = this.tb_price_max.Text;
        }

        private void tb_length_TextChanged(object sender, TextChangedEventArgs e)
        {
            length = this.tb_length.Text;
        }

        private void tb_width_TextChanged(object sender, TextChangedEventArgs e)
        {
            width = this.tb_width.Text;
        }

        private void tb_height_TextChanged(object sender, TextChangedEventArgs e)
        {
            height = this.tb_height.Text;
        }

        private void tb_add_status_TextChanged(object sender, TextChangedEventArgs e)
        {
            status = this.tb_add_status.Text;
        }

        private void comboBoxPrice_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (comboBoxPrice.SelectedItem != null)
            {
                dvPrice = ((ComboBoxItem)comboBoxPrice.SelectedItem).Content.ToString();
            }
        }

        private void comboBoxSize_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (comboBoxSize.SelectedItem != null)
            {
                dvSize = ((ComboBoxItem)comboBoxSize.SelectedItem).Content.ToString();
            }
        }
    }
}
