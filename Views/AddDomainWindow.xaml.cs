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
using XNKApp.Utils;

namespace XNKApp.Views
{
    /// <summary>
    /// Interaction logic for AddDomainWindow.xaml
    /// </summary>
    public partial class AddDomainWindow : MetroWindow
    {
        List<DomainViewModel> domain = new List<DomainViewModel>();
        public PopInterestedFieldView popInterestedFieldView { get; set; }
        public DomainViewModel ItemDomainClick { get; set; }
        public AddDomainWindow()
        {
            InitializeComponent();
            domain.Add(new DomainViewModel("Bạt", false));
            domain.Add(new DomainViewModel("Tấm nhựa", false));
            domain.Add(new DomainViewModel("Sàn nhựa", false));
            domain.Add(new DomainViewModel("Thảm", false));
            domain.Add(new DomainViewModel("Bảng", false));

            this.Dispatcher.Invoke(() =>
            {
                ic_domain.ItemsSource = null;
                ic_domain.ItemsSource = domain;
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

        private void Item_Domain_Click(object sender, RoutedEventArgs e)
        {
            CheckBox btn = (CheckBox)sender;
            ItemDomainClick = btn.DataContext as DomainViewModel;
            ItemDomainClick.IsCheckSelect = btn.IsChecked.Value;
            popInterestedFieldView.isCheckSelAll = false;
            popInterestedFieldView.SelectAllIntersted.IsChecked = false;
            popInterestedFieldView.searchTab.ItemDomainClick = btn.DataContext as DomainViewModel;
            if (popInterestedFieldView.searchTab.ListDomainViewModels == null) popInterestedFieldView.searchTab.ListDomainViewModels = new List<DomainViewModel>();
            if (ItemDomainClick.IsCheckSelect)
            {
                popInterestedFieldView.searchTab.ListDomainViewModels.Add(popInterestedFieldView.searchTab.ItemDomainClick);
                popInterestedFieldView.searchTab.ItemDomainClick.IsCheckSelect = false;
            }
            else
            {
                popInterestedFieldView.searchTab.ListDomainViewModels.Remove(popInterestedFieldView.searchTab.ItemDomainClick);
            }
            this.Dispatcher.Invoke(() =>
            {
                popInterestedFieldView.ic_interested_fiel.ItemsSource = null;
                popInterestedFieldView.ic_interested_fiel.ItemsSource = popInterestedFieldView.searchTab.ListDomainViewModels;
                popInterestedFieldView.searchTab.ic_domain.ItemsSource = null;
                popInterestedFieldView.searchTab.ic_domain.ItemsSource = popInterestedFieldView.searchTab.ListDomainViewModels;
                popInterestedFieldView.searchTab.btn_find.Visibility = Visibility.Visible;
                popInterestedFieldView.searchTab.tbl_count_interested.Text = "(" + popInterestedFieldView.searchTab.ListDomainViewModels.Count().ToString() + ")";
                popInterestedFieldView.tbl_count_interested.Text = "(" + popInterestedFieldView.searchTab.ListDomainViewModels.Count().ToString() + ")";

            }, System.Windows.Threading.DispatcherPriority.Render);
        }
    }
}
