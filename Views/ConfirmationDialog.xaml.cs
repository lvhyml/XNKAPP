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

namespace XNKApp.Views
{
    /// <summary>
    /// Interaction logic for ConfirmationDialog.xaml
    /// </summary>
    public partial class ConfirmationDialog : MetroWindow
    {
        public bool IsAgree { get; set; }
        public ConfirmationDialog(string message)
        {
            InitializeComponent();
            try
            {
                this.Owner = App.Current.MainWindow;
            }
            catch (Exception) { };
            this.confirmationTextBlock.Text = message;
            Application.Current.MainWindow.Opacity = 0.6;
        }
        private void Btn_No_Click(object sender, RoutedEventArgs e)
        {
            IsAgree = false;
            this.Close();
            Application.Current.MainWindow.Opacity = 1;
        }

        private void Btn_Yes_Click(object sender, RoutedEventArgs e)
        {
            IsAgree = true;
            this.Close();
            Application.Current.MainWindow.Opacity = 1;
        }

        private void CloseImageButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            Application.Current.MainWindow.Opacity = 1;
        }

        internal void ShowOneDialog()
        {
            throw new NotImplementedException();
        }
    }
}
