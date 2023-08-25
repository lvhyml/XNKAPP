using System;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using XNKApp.Models.ApiModels;
using XNKApp.Models;
using XNKApp.Utils;
using XNKApp.ViewModels;
using XNKApp.ViewModels.Commands;
using XNKApp.Views;

namespace XNKApp.UserControls
{
    /// <summary>
    /// Interaction logic for CompanyRegisterControl.xaml
    /// </summary>
    public partial class CompanyRegisterControl : UserControl
    {
        public RegisterWindow RegisterWindow { get; set; }
        public LoginWindow LoginWindow { get; set; }
        public CompanyRegisterViewModel CompanyRegisterViewModel { get; set; }
        public string AccountType { get; set; }

        public CompanyRegisterControl()
        {
            InitializeComponent();
            DataContext = CompanyRegisterViewModel = new CompanyRegisterViewModel();
            CompanyRegisterViewModel.RegisterWindow = RegisterWindow;
            CompanyRegisterViewModel.LoginWindow = LoginWindow;
            CompanyRegisterViewModel.CompanyRegisterControl = this;

            Countries = GetData();
        }

        private void Tax_TextChanged(object sender, TextChangedEventArgs e)
        {
            (this.DataContext as CompanyRegisterViewModel).Tax = this.Tax.Text;
        }

        private void Username_TextChanged(object sender, TextChangedEventArgs e)
        {
            (this.DataContext as CompanyRegisterViewModel).Username = this.Username.Text;

        }

        private void Email_TextChanged(object sender, TextChangedEventArgs e)
        {
            (this.DataContext as CompanyRegisterViewModel).Email = this.Email.Text;

        }

        private void Phone_TextChanged(object sender, TextChangedEventArgs e)
        {
            (this.DataContext as CompanyRegisterViewModel).Phone = this.Phone.Text;

        }


        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(CompanyRegisterViewModel.CompanyRegisterControl.Password.Password) && string.IsNullOrEmpty(CompanyRegisterViewModel.CompanyRegisterControl.TxtPassHidden.Text))
            {
                CompanyRegisterViewModel.Password = CompanyRegisterViewModel.TxtPassHidden = "";
            }
            if (string.IsNullOrEmpty(CompanyRegisterViewModel.Password) && !string.IsNullOrEmpty(CompanyRegisterViewModel.TxtPassHidden))
            {
                CompanyRegisterViewModel.Password = CompanyRegisterViewModel.TxtPassHidden;
            }
            if (!string.IsNullOrEmpty(CompanyRegisterViewModel.CompanyRegisterControl.Password.Password))
            {
                CompanyRegisterViewModel.Password = CompanyRegisterViewModel.CompanyRegisterControl.Password.Password;
            }
            if (!string.IsNullOrEmpty(CompanyRegisterViewModel.CompanyRegisterControl.TxtPassHidden.Text))
            {
                CompanyRegisterViewModel.Password = CompanyRegisterViewModel.CompanyRegisterControl.TxtPassHidden.Text;
            }

            if (string.IsNullOrEmpty(CompanyRegisterViewModel.CompanyRegisterControl.ConfirmPassword.Password) && string.IsNullOrEmpty(CompanyRegisterViewModel.CompanyRegisterControl.TxtConfirmPasswordHidden.Text))
            {
                CompanyRegisterViewModel.ConfirmPassword = CompanyRegisterViewModel.TxtConfirmPasswordHidden = "";
            }
            if (string.IsNullOrEmpty(CompanyRegisterViewModel.Password) && !string.IsNullOrEmpty(CompanyRegisterViewModel.TxtConfirmPasswordHidden))
            {
                CompanyRegisterViewModel.ConfirmPassword = CompanyRegisterViewModel.TxtConfirmPasswordHidden;
            }
            if (!string.IsNullOrEmpty(CompanyRegisterViewModel.CompanyRegisterControl.ConfirmPassword.Password))
            {
                CompanyRegisterViewModel.ConfirmPassword = CompanyRegisterViewModel.CompanyRegisterControl.ConfirmPassword.Password;
            }
            if (!string.IsNullOrEmpty(CompanyRegisterViewModel.CompanyRegisterControl.TxtConfirmPasswordHidden.Text))
            {
                CompanyRegisterViewModel.ConfirmPassword = CompanyRegisterViewModel.CompanyRegisterControl.TxtConfirmPasswordHidden.Text;
            }

            Registers();

        }

        bool IsValidEmail(string email)
        {
            var trimmedEmail = email.Trim();

            if (trimmedEmail.EndsWith("."))
            {
                return false;
            }
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == trimmedEmail;
            }
            catch
            {
                return false;
            }
        }

        private void Registers()
        {
            BusyIndicator.IsActive = true;

            RegisterModel registerModel = new RegisterModel()
            {
                email = CompanyRegisterViewModel.Email,
                password = CompanyRegisterViewModel.Password,
                username = CompanyRegisterViewModel.Username,
                phone = CompanyRegisterViewModel.Phone,
               // owner = Global.Owner,
                //active = Global.Active,
                tax = CompanyRegisterViewModel.Tax,
                country = CompanyRegisterViewModel.Country,
                user_type = AccountType,
                mac_address = Global.GetMacAddress(),
                interested_field = CompanyRegisterViewModel.Interested
            };
            if (CompanyRegisterViewModel.Interested == null) registerModel.interested_field = "";

            try
            {

                var brush = ColorUtil.MakeBrush("#FF0E40");

                if (string.IsNullOrEmpty(CompanyRegisterViewModel.Username))
                {
                    throw new Exception(Application.Current.FindResource("Enter_Username").ToString());
                }
                if (string.IsNullOrEmpty(CompanyRegisterViewModel.Password))
                {
                    throw new Exception(Application.Current.FindResource("Enter_Pass").ToString());
                }
                if (string.IsNullOrEmpty(CompanyRegisterViewModel.Phone))
                {
                    throw new Exception(Application.Current.FindResource("Enter_Phone").ToString());
                }
                if (string.IsNullOrEmpty(CompanyRegisterViewModel.Country))
                {
                    throw new Exception(Application.Current.FindResource("Enter_Country").ToString());
                }
                if (string.IsNullOrEmpty(CompanyRegisterViewModel.Email))
                {
                    throw new Exception(Application.Current.FindResource("Enter_Email").ToString());
                }
                if (string.IsNullOrEmpty(CompanyRegisterViewModel.ConfirmPassword))
                {
                    throw new Exception(Application.Current.FindResource("Enter_ConfirmPass").ToString());
                }
                if (string.IsNullOrEmpty(CompanyRegisterViewModel.Tax))
                {
                    throw new Exception(Application.Current.FindResource("Enter_Tax").ToString());
                }
                if (!IsValidEmail(CompanyRegisterViewModel.Email))
                {
                    throw new Exception(Application.Current.FindResource("Check_Email").ToString());
                }
                if (string.IsNullOrEmpty(CompanyRegisterViewModel.AccountType))
                {
                    throw new Exception(Application.Current.FindResource("Enter_AccountType").ToString());
                }

                try
                {
                    if (ConfirmPassword.Password == Password.Password)
                    {
                        Global.RegisterResult = HttpClientHelper<RegisterResult>.PostRegister(Global.ApiUri, Global.APIRegister, registerModel);
                        if (Global.RegisterResult.code == "200")
                        {
                            BusyIndicator.IsActive = false;
                            ToastNotification.Instance.showSuccessNotification(Application.Current.FindResource("SuccesRegister").ToString());
                            var window = Window.GetWindow(this);
                            LoginWindow.opacityBackground.Visibility = Visibility.Hidden;
                            window.Close();

                        }
                        else if (Global.RegisterResult.code == "401")
                        {
                            ToastNotification.Instance.showWarningNotification(Application.Current.FindResource("EmailRegisted").ToString());
                        }
                    }
                    else
                    {
                        ToastNotification.Instance.showWarningNotification(Application.Current.FindResource("CheckConfirmPass").ToString());
                    }
                }
                catch { }
            }
            catch (Exception ex)
            {
                var a = ex;
                BusyIndicator.IsActive = false;
                ToastNotification.Instance.showWarningNotification(((Exception)a).Message);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this);
            LoginWindow.opacityBackground.Visibility = Visibility.Hidden;
            window.Close();
        }

        public DataTable Countries
        {
            get { return (DataTable)GetValue(CountriesProperty); }
            set { SetValue(CountriesProperty, value); }
        }


        public static readonly DependencyProperty CountriesProperty =
            DependencyProperty.Register("Countries", typeof(DataTable), typeof(CompanyRegisterControl), new UIPropertyMetadata(null));

        public String SelectedCountry
        {
            get { return (String)GetValue(SelectedCountryProperty); }
            set { SetValue(SelectedCountryProperty, value); }
        }


        public static readonly DependencyProperty SelectedCountryProperty =
            DependencyProperty.Register("SelectedCountry", typeof(String), typeof(CompanyRegisterControl), new UIPropertyMetadata(null));

        public DataTable GetData()
        {
            DataTable dt = new DataTable();

            DataSet ds = new DataSet();

            ds.ReadXml(AppDomain.CurrentDomain.BaseDirectory + "XML\\countries.xml");
            return ds.Tables[0];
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

        private void ShowConfirmPassword(object sender, MouseButtonEventArgs e)
        {
            imgShowConfirmPassword.Visibility = Visibility.Collapsed;
            imgHideConfirmPassword.Visibility = Visibility.Visible;
            TxtConfirmPasswordHidden.Text = ConfirmPassword.Password;
            ConfirmPassword.Visibility = Visibility.Collapsed;
            TxtConfirmPasswordHidden.Visibility = Visibility.Visible;
        }

        private void HideConfirmPassword(object sender, MouseButtonEventArgs e)
        {
            imgShowConfirmPassword.Visibility = Visibility.Visible;
            imgHideConfirmPassword.Visibility = Visibility.Collapsed;
            ConfirmPassword.Password = TxtConfirmPasswordHidden.Text;
            ConfirmPassword.Visibility = Visibility.Visible;
            TxtConfirmPasswordHidden.Visibility = Visibility.Collapsed;
        }

        private void rdb_importer_Click(object sender, RoutedEventArgs e)
        {
            if (rdb_importer.IsChecked == true) 
            { 
                AccountType = "importer";
                (this.DataContext as CompanyRegisterViewModel).AccountType = AccountType;
            }

            else if (rdb_exporter.IsChecked == true)
            {
                AccountType = "exporter";
                (this.DataContext as CompanyRegisterViewModel).AccountType = AccountType;
            }
        }

        private void Interested_TextChanged(object sender, TextChangedEventArgs e)
        {
            (this.DataContext as CompanyRegisterViewModel).Interested = this.Interested.Text;
        }
    }
}
