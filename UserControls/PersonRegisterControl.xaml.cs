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
using System.ComponentModel;
using XNKApp.Business;
using System.Net.NetworkInformation;

namespace XNKApp.UserControls
{
    /// <summary>
    /// Interaction logic for PersonRegisterControl.xaml
    /// </summary>
    public partial class PersonRegisterControl : UserControl
    {
        public RegisterWindow RegisterWindow { get; set; }
        public LoginWindow LoginWindow { get; set; }
        public PersonRegisterViewModel PersonRegisterViewModel { get; set; }
        public string AccountType { get; set; }

        public PersonRegisterControl()
        {
            InitializeComponent();
            DataContext = PersonRegisterViewModel = new PersonRegisterViewModel();
            PersonRegisterViewModel.RegisterWindow = RegisterWindow;
            PersonRegisterViewModel.LoginWindow = LoginWindow;
            PersonRegisterViewModel.PersonRegisterControl = this;
            Countries = GetData();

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

        public DataTable GetData()
        {
            DataTable dt = new DataTable();

            DataSet ds = new DataSet();

            ds.ReadXml(AppDomain.CurrentDomain.BaseDirectory + "XML\\countries.xml");
            return ds.Tables[0];
        }

        private void Username_TextChanged(object sender, TextChangedEventArgs e)
        {
            (this.DataContext as PersonRegisterViewModel).Username = this.Username.Text;
        }

        private void Email_TextChanged(object sender, TextChangedEventArgs e)
        {
            (this.DataContext as PersonRegisterViewModel).Email = this.Email.Text;

        }

        private void Phone_TextChanged(object sender, TextChangedEventArgs e)
        {
            (this.DataContext as PersonRegisterViewModel).Phone = this.Phone.Text;

        }


        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(PersonRegisterViewModel.PersonRegisterControl.Password.Password) && string.IsNullOrEmpty(PersonRegisterViewModel.PersonRegisterControl.TxtPassHidden.Text))
            {
                PersonRegisterViewModel.Password = PersonRegisterViewModel.TxtPassHidden = "";
            }
            if (string.IsNullOrEmpty(PersonRegisterViewModel.Password) && !string.IsNullOrEmpty(PersonRegisterViewModel.TxtPassHidden))
            {
                PersonRegisterViewModel.Password = PersonRegisterViewModel.TxtPassHidden;
            }
            if (!string.IsNullOrEmpty(PersonRegisterViewModel.PersonRegisterControl.Password.Password))
            {
                PersonRegisterViewModel.Password = PersonRegisterViewModel.PersonRegisterControl.Password.Password;
            }
            if (!string.IsNullOrEmpty(PersonRegisterViewModel.PersonRegisterControl.TxtPassHidden.Text))
            {
                PersonRegisterViewModel.Password = PersonRegisterViewModel.PersonRegisterControl.TxtPassHidden.Text;
            }

            if (string.IsNullOrEmpty(PersonRegisterViewModel.PersonRegisterControl.ConfirmPassword.Password) && string.IsNullOrEmpty(PersonRegisterViewModel.PersonRegisterControl.TxtConfirmPasswordHidden.Text))
            {
                PersonRegisterViewModel.ConfirmPassword = PersonRegisterViewModel.TxtConfirmPasswordHidden = "";
            }
            if (string.IsNullOrEmpty(PersonRegisterViewModel.Password) && !string.IsNullOrEmpty(PersonRegisterViewModel.TxtConfirmPasswordHidden))
            {
                PersonRegisterViewModel.ConfirmPassword = PersonRegisterViewModel.TxtConfirmPasswordHidden;
            }
            if (!string.IsNullOrEmpty(PersonRegisterViewModel.PersonRegisterControl.ConfirmPassword.Password))
            {
                PersonRegisterViewModel.ConfirmPassword = PersonRegisterViewModel.PersonRegisterControl.ConfirmPassword.Password;
            }
            if (!string.IsNullOrEmpty(PersonRegisterViewModel.PersonRegisterControl.TxtConfirmPasswordHidden.Text))
            {
                PersonRegisterViewModel.ConfirmPassword = PersonRegisterViewModel.PersonRegisterControl.TxtConfirmPasswordHidden.Text;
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
                email = PersonRegisterViewModel.Email,
                password = PersonRegisterViewModel.Password,
                username = PersonRegisterViewModel.Username,
                phone = PersonRegisterViewModel.Phone,
                //owner = Global.Owner,
                // active = Global.Active,
                tax = "",
                country = PersonRegisterViewModel.Country,
                user_type = AccountType,
                mac_address = Global.GetMacAddress(),
                interested_field = PersonRegisterViewModel.Interested
            };
            if (PersonRegisterViewModel.Interested == null) registerModel.interested_field = "";

            try
            {

                var brush = ColorUtil.MakeBrush("#FF0E40");

                if (string.IsNullOrEmpty(PersonRegisterViewModel.Username))
                {
                    throw new Exception(Application.Current.FindResource("Enter_Username").ToString());
                }
                if (string.IsNullOrEmpty(PersonRegisterViewModel.Password))
                {
                    throw new Exception(Application.Current.FindResource("Enter_Pass").ToString());
                }
                if (string.IsNullOrEmpty(PersonRegisterViewModel.Phone))
                {
                    throw new Exception(Application.Current.FindResource("Enter_Phone").ToString());
                }
                if (string.IsNullOrEmpty(PersonRegisterViewModel.Country))
                {
                    throw new Exception(Application.Current.FindResource("Enter_Country").ToString());
                }
                if (string.IsNullOrEmpty(PersonRegisterViewModel.Email))
                {
                    throw new Exception(Application.Current.FindResource("Enter_Email").ToString());
                }
                if (string.IsNullOrEmpty(PersonRegisterViewModel.ConfirmPassword))
                {
                    throw new Exception(Application.Current.FindResource("Enter_ConfirmPass").ToString());
                }
                if (!IsValidEmail(PersonRegisterViewModel.Email))
                {
                    throw new Exception(Application.Current.FindResource("Check_Email").ToString());
                }
                if (string.IsNullOrEmpty(PersonRegisterViewModel.AccountType))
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
                (this.DataContext as PersonRegisterViewModel).AccountType = AccountType;

            }
            else if (rdb_exporter.IsChecked == true)
            {
                AccountType = "exporter";
                (this.DataContext as PersonRegisterViewModel).AccountType = AccountType;
            }
        }

        private void Interested_TextChanged(object sender, TextChangedEventArgs e)
        {
            (this.DataContext as PersonRegisterViewModel).Interested = this.Interested.Text;

        }
    }
}
