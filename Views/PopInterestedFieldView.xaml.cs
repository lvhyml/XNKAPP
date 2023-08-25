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
    /// Interaction logic for PopInterestedFieldView.xaml
    /// </summary>
    public partial class PopInterestedFieldView : MetroWindow
    {
        public SearchTab searchTab { get; set; }
        public bool isCheckSelAll = false;

        List<DomainViewModel> domains = new List<DomainViewModel>();
        public PopInterestedFieldView()
        {
            InitializeComponent();
        }

        private void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Global.Printblock_Screen_Capture(this);
        }

        private void CloseImageButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            searchTab.opacityBackground.Visibility = Visibility.Collapsed;
        }

        private void Interested_Fiel_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            AddDomainWindow addDomainWindow = new AddDomainWindow();
            addDomainWindow.popInterestedFieldView = this;
            addDomainWindow.Owner = Window.GetWindow(this);
            addDomainWindow.Show();
        }

        private void Image_Interested_Click(object sender, MouseButtonEventArgs e)
        {
            Button btn = (Button)sender;
            searchTab.ItemDomainClick = btn.DataContext as DomainViewModel;
            searchTab.ListDomainViewModels.Remove(searchTab.ItemDomainClick);
            this.Dispatcher.Invoke(() =>
            {
                ic_interested_fiel.ItemsSource = null;
                ic_interested_fiel.ItemsSource = searchTab.ListDomainViewModels;
                searchTab.ic_domain.ItemsSource = null;
                searchTab.ic_domain.ItemsSource = searchTab.ListDomainViewModels;
                searchTab.tbl_count_interested.Text = "(" + searchTab.ListDomainViewModels.Count().ToString() + ")";
                tbl_count_interested.Text = "(" + searchTab.ListDomainViewModels.Count().ToString() + ")";
                searchTab.btn_find.Visibility = Visibility.Visible;
                searchTab.opacityBackground.Visibility = Visibility.Visible;
            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void SelectAllIntersted_Click(object sender, RoutedEventArgs e)
        {
            CheckBox btn = (CheckBox)sender;

            if (btn.IsChecked.Value)
            {
                isCheckSelAll = true;
                foreach (var domain in searchTab.ListDomainViewModels)
                {
                    domain.IsCheckSelect = true;
                    domains.Add(domain);
                }
                this.Dispatcher.Invoke(() =>
                {
                    ic_interested_fiel.ItemsSource = null;
                    ic_interested_fiel.ItemsSource = searchTab.ListDomainViewModels;
                    searchTab.ic_domain.ItemsSource = null;
                    searchTab.ic_domain.ItemsSource = searchTab.ListDomainViewModels;
                }, System.Windows.Threading.DispatcherPriority.Render);
            }
            else
            {
                isCheckSelAll = false;
                foreach (var domain in searchTab.ListDomainViewModels)
                {
                    domain.IsCheckSelect = false;
                    domains.Remove(domain);
                }
                this.Dispatcher.Invoke(() =>
                {
                    ic_interested_fiel.ItemsSource = null;
                    ic_interested_fiel.ItemsSource = searchTab.ListDomainViewModels;
                    searchTab.ic_domain.ItemsSource = null;
                    searchTab.ic_domain.ItemsSource = searchTab.ListDomainViewModels;
                }, System.Windows.Threading.DispatcherPriority.Render);
            }
        }

        private void Image_Delete_All_Click(object sender, MouseButtonEventArgs e)
        {
            if (isCheckSelAll)
            {
                searchTab.ListDomainViewModels.Clear();
                this.Dispatcher.Invoke(() =>
                {
                    ic_interested_fiel.ItemsSource = null;
                    ic_interested_fiel.ItemsSource = searchTab.ListDomainViewModels;
                    searchTab.ic_domain.ItemsSource = null;
                    searchTab.ic_domain.ItemsSource = searchTab.ListDomainViewModels;
                    searchTab.tbl_count_interested.Text = "(" + searchTab.ListDomainViewModels.Count().ToString() + ")";
                    tbl_count_interested.Text = "(" + searchTab.ListDomainViewModels.Count().ToString() + ")";
                    searchTab.btn_find.Visibility = Visibility.Visible;
                    searchTab.opacityBackground.Visibility = Visibility.Visible;
                }, System.Windows.Threading.DispatcherPriority.Render);
            }
            else
            {
                foreach (var item in domains)
                {
                    searchTab.ListDomainViewModels.Remove(item);
                }
                this.Dispatcher.Invoke(() =>
                {
                    ic_interested_fiel.ItemsSource = null;
                    ic_interested_fiel.ItemsSource = searchTab.ListDomainViewModels;
                    searchTab.ic_domain.ItemsSource = null;
                    searchTab.ic_domain.ItemsSource = searchTab.ListDomainViewModels;
                    searchTab.tbl_count_interested.Text = "(" + searchTab.ListDomainViewModels.Count().ToString() + ")";
                    tbl_count_interested.Text = "(" + searchTab.ListDomainViewModels.Count().ToString() + ")";
                    searchTab.btn_find.Visibility = Visibility.Visible;
                    searchTab.opacityBackground.Visibility = Visibility.Visible;
                }, System.Windows.Threading.DispatcherPriority.Render);
            }
        }

        private void Item_Interested_Click(object sender, RoutedEventArgs e)
        {
            CheckBox btn = (CheckBox)sender;

            if (btn.IsChecked.Value)
            {
                isCheckSelAll = true;
                foreach (var domain in searchTab.ListDomainViewModels)
                {
                    domain.IsCheckSelect = true;
                    domains.Add(domain);
                }
                this.Dispatcher.Invoke(() =>
                {
                    ic_interested_fiel.ItemsSource = null;
                    ic_interested_fiel.ItemsSource = searchTab.ListDomainViewModels;
                    searchTab.ic_domain.ItemsSource = null;
                    searchTab.ic_domain.ItemsSource = searchTab.ListDomainViewModels;
                }, System.Windows.Threading.DispatcherPriority.Render);
            }
            else
            {
                isCheckSelAll = false;
                foreach (var domain in searchTab.ListDomainViewModels)
                {
                    domain.IsCheckSelect = false;
                    domains.Remove(domain);
                }
                this.Dispatcher.Invoke(() =>
                {
                    ic_interested_fiel.ItemsSource = null;
                    ic_interested_fiel.ItemsSource = searchTab.ListDomainViewModels;
                    searchTab.ic_domain.ItemsSource = null;
                    searchTab.ic_domain.ItemsSource = searchTab.ListDomainViewModels;
                }, System.Windows.Threading.DispatcherPriority.Render);
            }
        }
    }
}
