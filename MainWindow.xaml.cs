using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using XNKApp.Models;
using XNKApp.Utils;

namespace XNKApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : MetroWindow
    {
        public bool isLogout { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            isLogout = false;

            this.TitleBar.MainWindow = this;
            this.TitleBar.TitleBarModel.MainViewWindow = this;
            this.ProductTab.TitleBar = this.TitleBar;
            //this.PersonProfileTab.PersonProfileViewModel.MainWindow = this;
        }
        private void MetroWindow_MouseDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void MetroWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {

        }

        private void MetroWindow_MouseUp(object sender, MouseButtonEventArgs e)
        {

        }

        private void MetroWindow_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void MetroWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
    
        }

        private void MetroWindow_Closed(object sender, EventArgs e)
        {
            if (!isLogout)
            {
                Environment.Exit(0);
            }
        }

        private void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Global.Printblock_Screen_Capture(this);
        }
    }
}
