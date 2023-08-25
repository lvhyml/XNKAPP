using MahApps.Metro.Controls;
using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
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
using XNKApp.Utils;
using XNKApp.ViewModels;

namespace XNKApp.Views
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : MetroWindow
    {
        public LoginViewModel loginViewModel;
        public RegisterWindow registerWindow;

        public LoginWindow()
        {
            InitializeComponent();
            loginViewModel = this.DataContext as LoginViewModel;

            MappingCountry();

            loginViewModel.ApplyConfigToSystem();
            try
            {
                if (Global.Language == null)
                {
                    Global.Language = string.Empty;
                }
                loginViewModel.settingModel = loginViewModel.ReadAppConfig();
                loginViewModel.SaveLoginInfo(loginViewModel.settingModel);

            }
            catch (Exception ex)
            {
                Console.Out.WriteLine(ex.Message);
            }
        }
        public void MappingCountry()
        {
            try
            {
                string filePath = AppDomain.CurrentDomain.BaseDirectory + "XML\\data_country.txt";
                using (StreamReader reader = new StreamReader(filePath))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        var text = line.Split(',');
                        Global.DictionaryCountry.Add(text[0], text[2].TrimEnd().TrimStart());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }

        private void LoginWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
                (this.DataContext as LoginViewModel).Btn_Login_Click.Execute(null);

            if (e.KeyboardDevice.IsKeyDown(Key.LeftCtrl) && e.Key == Key.Q)
            {
                this.Close();
            }
            else if (e.KeyboardDevice.IsKeyDown(Key.RightCtrl) && e.Key == Key.Q)
            {
                this.Close();
            }
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }

        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;


        }

        private void btnRestore_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Normal;
            btnRestore.Visibility = Visibility.Collapsed;
            btnMaximize.Visibility = Visibility.Visible;
        }

        private void btnMaximize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Maximized;
            btnMaximize.Visibility = Visibility.Collapsed;
            btnRestore.Visibility = Visibility.Visible;
        }

        private void btnCloseApp_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            Environment.Exit(0);
        }

        private void Username_TextChanged(object sender, TextChangedEventArgs e)
        {
            (this.DataContext as LoginViewModel).Username = this.Username.Text;
        }

        private void ShowPassword(object sender, MouseButtonEventArgs e)
        {
            imgShowPass.Visibility = Visibility.Collapsed;
            imgHidePass.Visibility = Visibility.Visible;
            TxtPassHidden.Text = Password.Password;
            Password.Visibility = Visibility.Collapsed;
            TxtPassHidden.Visibility = Visibility.Visible;
        }

        private void HidePassword(object sender, MouseButtonEventArgs e)
        {
            imgShowPass.Visibility = Visibility.Visible;
            imgHidePass.Visibility = Visibility.Collapsed;
            Password.Password = TxtPassHidden.Text;
            Password.Visibility = Visibility.Visible;
            TxtPassHidden.Visibility = Visibility.Collapsed;
        }

        private void LoginWindow_Loaded(object sender, RoutedEventArgs e)
        {
            ResourceDictionary dict = new ResourceDictionary();
            switch (Thread.CurrentThread.CurrentCulture.ToString())
            {
                case "en-EN":
                    dict.Source = new Uri("..\\..\\Language\\EN.xaml", UriKind.Relative);
                    break;
                default:
                    dict.Source = new Uri("..\\..\\Language\\VN.xaml", UriKind.Relative);
                    break;
            }
            Application.Current.Resources.MergedDictionaries.Add(dict);
        }

        private void Register_Click(object sender, MouseButtonEventArgs e)
        {
            registerWindow = new RegisterWindow();
            registerWindow.loginWindow = this;
            //registerWindow.PersonTab.RegisterWindow = registerWindow;
            //registerWindow.PersonTab.PersonRegisterViewModel.RegisterWindow = registerWindow;
            //registerWindow.PersonTab.PersonRegisterViewModel.LoginWindow = this;
            //registerWindow.PersonTab.LoginWindow = this;

            registerWindow.CompanyTab.RegisterWindow = registerWindow;
            registerWindow.CompanyTab.CompanyRegisterViewModel.RegisterWindow = registerWindow;
            registerWindow.CompanyTab.CompanyRegisterViewModel.LoginWindow = this;
            registerWindow.CompanyTab.LoginWindow = this;

            registerWindow.Activate();
            registerWindow.Show();
            opacityBackground.Visibility = Visibility.Visible;
            registerWindow.Owner = Window.GetWindow(this);

        }

        private void ForgetPassword_Click(object sender, MouseButtonEventArgs e)
        {

        }
    }
}
