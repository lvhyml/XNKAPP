using ControlzEx.Standard;
using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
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
using XNKApp.Utils;
using XNKApp.ViewModels.Commands;

namespace XNKApp.Views
{
    /// <summary>
    /// Interaction logic for AddTechnicalStandardWindow.xaml
    /// </summary>
    public partial class AddTechnicalStandardWindow : MetroWindow
    {
        public AddProductWindow addProductWindow { get; set; }
        public List<DefaultModel> ListUserTech = new List<DefaultModel>();
        List<TechnicalViewModel> tecnicals = new List<TechnicalViewModel>();
        public TechnicalViewModel ItemTechClick { get; set; }
        public List<TechnicalViewModel> ListTechnicalViewModels = new List<TechnicalViewModel>();
        public string user_tech { set; get; }

        public AddTechnicalStandardWindow()
        {
            InitializeComponent();
            tecnicals.Add(new TechnicalViewModel("ISO 14001", false));
            tecnicals.Add(new TechnicalViewModel("SA 8000", false));
            tecnicals.Add(new TechnicalViewModel("Global G.A.P", false));
            tecnicals.Add(new TechnicalViewModel("ASEAN G.A.P", false));
            tecnicals.Add(new TechnicalViewModel("SALM - Malaysia", false));
            tecnicals.Add(new TechnicalViewModel("Q-GAP (ThaiGAP)", false));
            tecnicals.Add(new TechnicalViewModel("JGAP (Japan)", false));
            tecnicals.Add(new TechnicalViewModel("IFS", false));
            tecnicals.Add(new TechnicalViewModel("ISO 22000", false));
            tecnicals.Add(new TechnicalViewModel("HALAL", false));

            this.Dispatcher.Invoke(() =>
            {
                ic_tech.ItemsSource = null;
                ic_tech.ItemsSource = tecnicals;
            }, System.Windows.Threading.DispatcherPriority.Render);

        }

        private void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Global.Printblock_Screen_Capture(this);
        }

        private void Item_Technical_Click(object sender, RoutedEventArgs e)
        {
            CheckBox btn = (CheckBox)sender;
            ItemTechClick = btn.DataContext as TechnicalViewModel;
            ItemTechClick.IsCheckSelect = btn.IsChecked.Value;
            if (ItemTechClick.IsCheckSelect)
            {
                ListUserTech.Add(new DefaultModel(ItemTechClick.Name));
                //ListTechnicalViewModels.Add(ItemTechClick);
                //ItemTechClick.IsCheckSelect = false;
            }
            else
            {
                // ListTechnicalViewModels.Remove(ItemTechClick);
                ListUserTech.Remove(new DefaultModel(ItemTechClick.Name));
            }
            this.Dispatcher.Invoke(() =>
            {
                ic_tech_user_add.ItemsSource = null;
                ic_tech_user_add.ItemsSource = ListUserTech;
            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void Add_Technical_Click(object sender, RoutedEventArgs e)
        {
            if (user_tech != null && user_tech != "")
            {
                ListUserTech.Add(new DefaultModel(user_tech));
            }
            else ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("CheckInput").ToString());

            this.Dispatcher.Invoke(() =>
            {
                ic_tech_user_add.ItemsSource = null;
                ic_tech_user_add.ItemsSource = ListUserTech;
                this.tb_add_new_tech.Text = null;
            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void tb_add_new_tech_TextChanged(object sender, TextChangedEventArgs e)
        {
            user_tech = this.tb_add_new_tech.Text;

        }

        private void Del_User_Add_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            foreach (TechnicalViewModel technical in tecnicals)
            {
                if (technical.Name == (btn.DataContext as DefaultModel).Name)
                {
                    technical.IsCheckSelect = false;
                    break;
                }
            }
            ListUserTech.Remove(btn.DataContext as DefaultModel);
            this.Dispatcher.Invoke(() =>
            {
                ic_tech_user_add.ItemsSource = null;
                ic_tech_user_add.ItemsSource = ListUserTech;
                ic_tech.ItemsSource = null;
                ic_tech.ItemsSource = tecnicals;
            }, System.Windows.Threading.DispatcherPriority.Render);


        }

        private void CloseImageButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            addProductWindow.ListTech = this.ListUserTech;
            this.Dispatcher.Invoke(() =>
            {
                addProductWindow.ic_tech_product.ItemsSource = null;
                addProductWindow.ic_tech_product.ItemsSource = addProductWindow.ListTech;
            }, System.Windows.Threading.DispatcherPriority.Render);
            addProductWindow.opacityBackground.Visibility = Visibility.Collapsed;
        }
    }
}
