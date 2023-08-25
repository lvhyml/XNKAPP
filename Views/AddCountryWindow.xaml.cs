using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Interaction logic for AddCountryWindow.xaml
    /// </summary>

    public partial class AddCountryWindow : MetroWindow
    {
        List<CountryViewModel> countries = new List<CountryViewModel>();
        public PopCountryView popCountryView { get; set; }
        public CountryViewModel ItemCountryClick { get; set; }

        int index = 0;
        public AddCountryWindow()
        {
            InitializeComponent();
            Countries = GetData();
            foreach (var country in Countries.Rows)
            {
                countries.Add(new CountryViewModel(Countries.Rows[index][2].ToString(), false));
                index++;
            }
            this.Dispatcher.Invoke(() =>
            {
                ic_country.ItemsSource = null;
                ic_country.ItemsSource = countries;
            }, System.Windows.Threading.DispatcherPriority.Render);
        }
        public DataTable GetData()
        {
            DataTable dt = new DataTable();

            DataSet ds = new DataSet();

            ds.ReadXml(AppDomain.CurrentDomain.BaseDirectory + "XML\\countries.xml");
            return ds.Tables[0];
        }

        public DataTable Countries
        {
            get { return (DataTable)GetValue(CountriesProperty); }
            set { SetValue(CountriesProperty, value); }
        }


        public static readonly DependencyProperty CountriesProperty =
            DependencyProperty.Register("Countries", typeof(DataTable), typeof(PersonRegisterControl), new UIPropertyMetadata(null));

        public String SelectedCountry
        {
            get { return (String)GetValue(SelectedCountryProperty); }
            set { SetValue(SelectedCountryProperty, value); }
        }


        public static readonly DependencyProperty SelectedCountryProperty =
            DependencyProperty.Register("SelectedCountry", typeof(String), typeof(PersonRegisterControl), new UIPropertyMetadata(null));
        private void Item_Country_Click(object sender, RoutedEventArgs e)
        {
            CheckBox btn = (CheckBox)sender;
            ItemCountryClick = btn.DataContext as CountryViewModel;
            ItemCountryClick.IsCheckSelect = btn.IsChecked.Value;
            popCountryView.isCheckSelAll = false;
            popCountryView.SelectAllCountry.IsChecked = false;
            popCountryView.searchTab.ItemCountryClick = btn.DataContext as CountryViewModel;
            if(popCountryView.searchTab.ListCountryViewModels == null) popCountryView.searchTab.ListCountryViewModels = new List<CountryViewModel>();
            if (ItemCountryClick.IsCheckSelect)
            {
                popCountryView.searchTab.ListCountryViewModels.Add(popCountryView.searchTab.ItemCountryClick);
                popCountryView.searchTab.ItemCountryClick.IsCheckSelect = false;
            }
            else
            {
                popCountryView.searchTab.ListCountryViewModels.Remove(popCountryView.searchTab.ItemCountryClick);
            }
            this.Dispatcher.Invoke(() =>
            {
                popCountryView.ic_country.ItemsSource = null;
                popCountryView.ic_country.ItemsSource = popCountryView.searchTab.ListCountryViewModels;
                popCountryView.searchTab.ic_country.ItemsSource = null;
                popCountryView.searchTab.ic_country.ItemsSource = popCountryView.searchTab.ListCountryViewModels;
                popCountryView.searchTab.btn_find.Visibility = Visibility.Visible;
                popCountryView.searchTab.tbl_count_country.Text = "(" + popCountryView.searchTab.ListCountryViewModels.Count().ToString() + ")";
                popCountryView.tbl_count_country.Text = "(" + popCountryView.searchTab.ListCountryViewModels.Count().ToString() + ")";

            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Global.Printblock_Screen_Capture(this);
        }

        private void CloseImageButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
