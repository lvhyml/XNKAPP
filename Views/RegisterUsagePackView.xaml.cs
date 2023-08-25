using MahApps.Metro.Controls;
using MaterialDesignThemes.Wpf;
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
using XNKApp.ViewModels;

namespace XNKApp.Views
{
    /// <summary>
    /// Interaction logic for RegisterUsagePackView.xaml
    /// </summary>
    public partial class RegisterUsagePackView : MetroWindow
    {
        public SearchTab searchTab { get; set; }

        public RegisterUsagePackView()
        {
            InitializeComponent();
            List<UsagePackModel> usagePackModel = new List<UsagePackModel>
            {
                new UsagePackModel("BUSINESS 1", "7", Application.Current.FindResource("Limited").ToString(), "10", Application.Current.FindResource("Quicksupport").ToString()),
                new UsagePackModel("BUSINESS 2", "30", Application.Current.FindResource("Limited").ToString(), "20", Application.Current.FindResource("Quicksupport").ToString()),
                new UsagePackModel("BUSINESS 3", "90", Application.Current.FindResource("Limited").ToString(), "50", Application.Current.FindResource("Quicksupport").ToString()),
                new UsagePackModel("BUSINESS 4", "120", Application.Current.FindResource("Limited").ToString(), Application.Current.FindResource("AllHS").ToString(), Application.Current.FindResource("Quicksupport247").ToString()),
                new UsagePackModel("BUSINESS 5", "360", Application.Current.FindResource("Limited").ToString(), Application.Current.FindResource("AllHS").ToString(), Application.Current.FindResource("Quicksupport247").ToString()),
            };

            ic_usage_pack.ItemsSource = usagePackModel;
        }

        private void CloseImageButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            searchTab.opacityBackground.Visibility = Visibility.Collapsed;
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {

        }

        private void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Global.Printblock_Screen_Capture(this);
        }
    }
}
