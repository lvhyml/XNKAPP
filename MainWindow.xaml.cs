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
        public MainWindow()
        {
            InitializeComponent();
            //var obj = new Dictionary<string, string>
            //        {
            //           { "company", "CôNG TY TNHH CôNG NGHệ VậT LIệU XâY DựNG JINKA" }
            //        };
            //var list = HttpClientHelper<List<ContactCompanyModel>>.Post($"/mst/get_comapy/", obj);
            //Console.WriteLine(list);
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

        }
    }
}
