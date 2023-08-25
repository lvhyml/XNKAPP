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
using XNKApp.UserControls;
using XNKApp.ViewModels;

namespace XNKApp.Views
{
    /// <summary>
    /// Interaction logic for RegisterWindow.xaml
    /// </summary>
    /// 
    public enum TypeTab
    {
        Person = 0,
        Organization = 1
    }

    public partial class RegisterWindow : MetroWindow
    {
        public TypeTab CurrentTab = TypeTab.Person;
        public RegisterViewModel RegisterViewModel { get; set; }
        public LoginWindow loginWindow { get; set; }
        public PersonRegisterControl PersonRegisterControl { get; set; }
        public CompanyRegisterControl CompanyRegisterControl { get; set; }
        public RegisterViewModel TitleBarModel { get; set; }

        public RegisterWindow()
        {
            InitializeComponent();
            DataContext = RegisterViewModel = new RegisterViewModel();
            RegisterViewModel.LoginWindow = this.loginWindow;
            activeTab(btn_register_organization);
            //inactiveTab(btn_register_person);
           // inactiveTab(btn_register_organization);

        }


        //private void btn_register_person_Click(object sender, RoutedEventArgs e)
        //{
        //    CurrentTab = TypeTab.Person;
        //    activeTab(btn_register_person);
        //    inactiveTab(btn_register_organization);
        //    PersonTab.Visibility = Visibility.Visible;
        //    CompanyTab.Visibility = Visibility.Collapsed;

        //}

        private void btn_register_organization_Click(object sender, RoutedEventArgs e)
        {
            CurrentTab = TypeTab.Organization;
           // inactiveTab(btn_register_person);
            activeTab(btn_register_organization);
           // PersonTab.Visibility = Visibility.Collapsed;
            CompanyTab.Visibility = Visibility.Visible;
        }

        public void activeTab(Button button)
        {
            button.Background = (Brush)new BrushConverter().ConvertFrom("#1293F6");
            button.Foreground = (Brush)new BrushConverter().ConvertFrom("#FFFFFF");
        }

        public void inactiveTab(Button button)
        {
            button.Background = (Brush)new BrushConverter().ConvertFrom("#FEFAFA");
            button.Foreground = (Brush)new BrushConverter().ConvertFrom("#76828B");
        }
    }
}
