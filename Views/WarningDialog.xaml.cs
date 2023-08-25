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
using XNKApp.Utils;

namespace XNKApp.Views
{
    /// <summary>
    /// Interaction logic for WarningDialog.xaml
    /// </summary>
    public partial class WarningDialog : MetroWindow
    {
        public void ShowOneDialog()
        {
            if (this.messageTextBlock.Text.Equals(""))
                return;

            this.ShowDialog();
        }
        public WarningDialog(string message)
        {
            InitializeComponent();
            try
            {
                this.Topmost = true;
                Owner = App.Current.MainWindow;
            }
            catch (Exception) { }

            this.messageTextBlock.Text = message;
        }

        public WarningDialog(Exception ex)
        {
            InitializeComponent();
            try
            {
                this.Topmost = true;
                Owner = App.Current.MainWindow;
            }
            catch (Exception) { }

            this.messageTextBlock.Text = ex.Message;

            Log.LogError("", ex.Message + " " + ex.StackTrace);
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void CloseImageButton_Click(object sender, RoutedEventArgs e)
        {
            if (Owner != null) Owner.Opacity = 1;
            this.Close();
        }
    }
}
