using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.Data;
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
    /// Interaction logic for PopCountryView.xaml
    /// </summary>
    public partial class PopCountryView : MetroWindow
    {
        public SearchTab searchTab { get; set; }
        public bool isCheckSelAll = false;

        public List<CountryViewModel> countries = new List<CountryViewModel>();

        public PopCountryView()
        {
            InitializeComponent();
        }

        private void CloseImageButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            searchTab.opacityBackground.Visibility = Visibility.Collapsed;
        }

        private void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Global.Printblock_Screen_Capture(this);
        }

      
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            AddCountryWindow addCountryWindow = new AddCountryWindow();
            addCountryWindow.popCountryView = this;
            addCountryWindow.Owner = Window.GetWindow(this);
            addCountryWindow.Show();
        }

        private void Image_Country_Click(object sender, MouseButtonEventArgs e)
        {
            Image btn = (Image)sender;
            searchTab.ItemCountryClick = btn.DataContext as CountryViewModel;
            searchTab.ListCountryViewModels.Remove(searchTab.ItemCountryClick);
            this.Dispatcher.Invoke(() =>
            {
                ic_country.ItemsSource = null;
                ic_country.ItemsSource = searchTab.ListCountryViewModels;
                searchTab.ic_country.ItemsSource = null;
                searchTab.ic_country.ItemsSource = searchTab.ListCountryViewModels;
                searchTab.tbl_count_country.Text = "(" + searchTab.ListCountryViewModels.Count().ToString() + ")";
                tbl_count_country.Text = "(" + searchTab.ListCountryViewModels.Count().ToString() + ")";
                searchTab.btn_find.Visibility = Visibility.Visible;
                searchTab.opacityBackground.Visibility = Visibility.Visible;
            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void Image_Delete_All_Click(object sender, MouseButtonEventArgs e)
        {
            if (isCheckSelAll)
            {
                searchTab.ListCountryViewModels.Clear();
                this.Dispatcher.Invoke(() =>
                {
                    ic_country.ItemsSource = null;
                    ic_country.ItemsSource = searchTab.ListCountryViewModels;
                    searchTab.ic_country.ItemsSource = null;
                    searchTab.ic_country.ItemsSource = searchTab.ListCountryViewModels;
                    searchTab.tbl_count_country.Text = "(" + searchTab.ListCountryViewModels.Count().ToString() + ")";
                    tbl_count_country.Text = "(" + searchTab.ListCountryViewModels.Count().ToString() + ")";
                    searchTab.btn_find.Visibility = Visibility.Visible;
                    searchTab.opacityBackground.Visibility = Visibility.Visible;
                }, System.Windows.Threading.DispatcherPriority.Render);
            }
            else
            {
                foreach(var item in countries)
                {
                    searchTab.ListCountryViewModels.Remove(item);
                }
                this.Dispatcher.Invoke(() =>
                {
                    ic_country.ItemsSource = null;
                    ic_country.ItemsSource = searchTab.ListCountryViewModels;
                    searchTab.ic_country.ItemsSource = null;
                    searchTab.ic_country.ItemsSource = searchTab.ListCountryViewModels;
                    searchTab.tbl_count_country.Text = "(" + searchTab.ListCountryViewModels.Count().ToString() + ")";
                    tbl_count_country.Text = "(" + searchTab.ListCountryViewModels.Count().ToString() + ")";
                    searchTab.btn_find.Visibility = Visibility.Visible;
                    searchTab.opacityBackground.Visibility = Visibility.Visible;
                }, System.Windows.Threading.DispatcherPriority.Render);
            }
        }

        private void SelectAllCountry_Click(object sender, RoutedEventArgs e)
        {
            CheckBox btn = (CheckBox)sender;

            if (btn.IsChecked.Value)
            {
                isCheckSelAll = true;
                foreach (var country in searchTab.ListCountryViewModels)
                {
                    country.IsCheckSelect = true;
                    countries.Add(country);
                }
                this.Dispatcher.Invoke(() =>
                {
                    ic_country.ItemsSource = null;
                    ic_country.ItemsSource = searchTab.ListCountryViewModels;
                    searchTab.ic_country.ItemsSource = null;
                    searchTab.ic_country.ItemsSource = searchTab.ListCountryViewModels;
                }, System.Windows.Threading.DispatcherPriority.Render);
            }
            else
            {
                isCheckSelAll = false;
                foreach (var country in searchTab.ListCountryViewModels)
                {
                    country.IsCheckSelect = false;
                    countries.Remove(country);
                }
                this.Dispatcher.Invoke(() =>
                {
                    ic_country.ItemsSource = null;
                    ic_country.ItemsSource = searchTab.ListCountryViewModels;
                    searchTab.ic_country.ItemsSource = null;
                    searchTab.ic_country.ItemsSource = searchTab.ListCountryViewModels;
                }, System.Windows.Threading.DispatcherPriority.Render);
            }
        }

        private void Item_Country_Click(object sender, RoutedEventArgs e)
        {
            CheckBox btn = (CheckBox)sender;
            searchTab.ItemCountryClick = btn.DataContext as CountryViewModel;
            searchTab.ItemCountryClick.IsCheckSelect = btn.IsChecked.Value;
            isCheckSelAll = false;
            SelectAllCountry.IsChecked = false;
            if (searchTab.ItemCountryClick.IsCheckSelect)
            {
                countries.Add(searchTab.ItemCountryClick);
            }
            else
            {
                countries.Remove(searchTab.ItemCountryClick);
            }


            //searchTab.ListCountryViewModels.Remove(searchTab.ItemCountryClick);

        }
    }
}
