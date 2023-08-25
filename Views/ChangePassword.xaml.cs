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
using XNKApp.Models;
using XNKApp.Models.ApiModels;
using XNKApp.Utils;
using XNKApp.ViewModels;
using XNKApp.ViewModels.Commands;

namespace XNKApp.Views
{
    /// <summary>
    /// Interaction logic for ChangePassword.xaml
    /// </summary>
    public partial class ChangePassword : MetroWindow
    {
        public bool IsAgree { get; set; }
        public MainWindow MainWindow { get; set; }
        public ChangePasswordViewModel ChangePasswordViewModel { get; set; }

        public ChangePassword()
        {
            InitializeComponent();
            try
            {
                this.Owner = App.Current.MainWindow;
                DataContext = ChangePasswordViewModel = new ChangePasswordViewModel();
                ChangePasswordViewModel.ChangePassword = this;
            }
            catch (Exception) { };
            Application.Current.MainWindow.Opacity = 0.6;
        }
        private void Btn_No_Click(object sender, RoutedEventArgs e)
        {
            IsAgree = false;
            this.Close();
            MainWindow.opacityBackground.Visibility = Visibility.Collapsed;
            Application.Current.MainWindow.Opacity = 1;
        }

        private void Btn_Yes_Click(object sender, RoutedEventArgs e)
        {
            IsAgree = true;

            if (string.IsNullOrEmpty(ChangePasswordViewModel.ChangePassword.CPassword.Password) && string.IsNullOrEmpty(ChangePasswordViewModel.ChangePassword.TxtPassHidden.Text))
            {
                ChangePasswordViewModel.CPassword = ChangePasswordViewModel.TxtPassHidden = "";
            }
            if (string.IsNullOrEmpty(ChangePasswordViewModel.CPassword) && !string.IsNullOrEmpty(ChangePasswordViewModel.TxtPassHidden))
            {
                ChangePasswordViewModel.CPassword = ChangePasswordViewModel.TxtPassHidden;
            }
            if (!string.IsNullOrEmpty(ChangePasswordViewModel.ChangePassword.CPassword.Password))
            {
                ChangePasswordViewModel.CPassword = ChangePasswordViewModel.ChangePassword.CPassword.Password;
            }
            if (!string.IsNullOrEmpty(ChangePasswordViewModel.ChangePassword.TxtPassHidden.Text))
            {
                ChangePasswordViewModel.CPassword = ChangePasswordViewModel.ChangePassword.TxtPassHidden.Text;
            }

            if (string.IsNullOrEmpty(ChangePasswordViewModel.ChangePassword.NPassword.Password) && string.IsNullOrEmpty(ChangePasswordViewModel.ChangePassword.TxtPassNowHidden.Text))
            {
                ChangePasswordViewModel.NPassword = ChangePasswordViewModel.TxtPassNowHidden = "";
            }
            if (string.IsNullOrEmpty(ChangePasswordViewModel.NPassword) && !string.IsNullOrEmpty(ChangePasswordViewModel.TxtPassNowHidden))
            {
                ChangePasswordViewModel.NPassword = ChangePasswordViewModel.TxtPassNowHidden;
            }
            if (!string.IsNullOrEmpty(ChangePasswordViewModel.ChangePassword.NPassword.Password))
            {
                ChangePasswordViewModel.NPassword = ChangePasswordViewModel.ChangePassword.NPassword.Password;
            }
            if (!string.IsNullOrEmpty(ChangePasswordViewModel.ChangePassword.TxtPassNowHidden.Text))
            {
                ChangePasswordViewModel.NPassword = ChangePasswordViewModel.ChangePassword.TxtPassNowHidden.Text;
            }


            if (string.IsNullOrEmpty(ChangePasswordViewModel.ChangePassword.CNPassword.Password) && string.IsNullOrEmpty(ChangePasswordViewModel.ChangePassword.TxtPassNowConfirmHidden.Text))
            {
                ChangePasswordViewModel.CNPassword = ChangePasswordViewModel.TxtPassNowConfirmHidden = "";
            }
            if (string.IsNullOrEmpty(ChangePasswordViewModel.CNPassword) && !string.IsNullOrEmpty(ChangePasswordViewModel.TxtPassNowConfirmHidden))
            {
                ChangePasswordViewModel.CNPassword = ChangePasswordViewModel.TxtPassNowConfirmHidden;
            }
            if (!string.IsNullOrEmpty(ChangePasswordViewModel.ChangePassword.CNPassword.Password))
            {
                ChangePasswordViewModel.CNPassword = ChangePasswordViewModel.ChangePassword.CNPassword.Password;
            }
            if (!string.IsNullOrEmpty(ChangePasswordViewModel.ChangePassword.TxtPassNowConfirmHidden.Text))
            {
                ChangePasswordViewModel.CNPassword = ChangePasswordViewModel.ChangePassword.TxtPassNowConfirmHidden.Text;
            }

            ChangePass();

        }

        private void ChangePass()
        {
            try
            {

                var brush = ColorUtil.MakeBrush("#FF0E40");

                
                if (string.IsNullOrEmpty(ChangePasswordViewModel.CPassword))
                {
                    throw new Exception(Application.Current.FindResource("Enter_Pass").ToString());
                }
          
                if (string.IsNullOrEmpty(ChangePasswordViewModel.NPassword))
                {
                    throw new Exception(Application.Current.FindResource("Enter_NPassword").ToString());
                }

                if (string.IsNullOrEmpty(ChangePasswordViewModel.CNPassword))
                {
                    throw new Exception(Application.Current.FindResource("Enter_ConfirmPass").ToString());
                }


                try
                {
                    if (NPassword.Password == CNPassword.Password)
                    {
                        ChangePasswordModel changePasswordModel = new ChangePasswordModel()
                        {
                            email = Global.InfoUsernameModel.email,
                            old_password = ChangePasswordViewModel.CPassword,
                            new_password = ChangePasswordViewModel.NPassword
                        };

                        Global.ChangePasswordResult = HttpClientHelper<ChangePasswordResult>.Post(Global.ApiUri, Global.APIChangePassword, changePasswordModel);

                        if (Global.ChangePasswordResult.code == "200")
                        {
                            ToastNotification.Instance.showSuccessNotification(Application.Current.FindResource("SuccesChangePass").ToString());
                            var window = Window.GetWindow(this);
                            //LoginWindow.opacityBackground.Visibility = Visibility.Hidden;
                            window.Close();
                            MainWindow.opacityBackground.Visibility = Visibility.Collapsed;
                            Application.Current.MainWindow.Opacity = 1;

                        }
                        else if (Global.ChangePasswordResult.code == "403")
                        {
                            ToastNotification.Instance.showWarningNotification(Application.Current.FindResource("IncorrectPassword").ToString());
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
                ToastNotification.Instance.showWarningNotification(((Exception)a).Message);
            }
        }

        private void CloseImageButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            MainWindow.opacityBackground.Visibility = Visibility.Collapsed;
            Application.Current.MainWindow.Opacity = 1;
        }

        internal void ShowOneDialog()
        {
            throw new NotImplementedException();
        }

        private void ShowPassword(object sender, MouseButtonEventArgs e)
        {
            imgShowPass.Visibility = Visibility.Collapsed;
            imgHidePass.Visibility = Visibility.Visible;
            TxtPassHidden.Text = CPassword.Password;
            CPassword.Visibility = Visibility.Collapsed;
            TxtPassHidden.Visibility = Visibility.Visible;
        }

        private void HidePassword(object sender, MouseButtonEventArgs e)
        {
            imgShowPass.Visibility = Visibility.Visible;
            imgHidePass.Visibility = Visibility.Collapsed;
            CPassword.Password = TxtPassHidden.Text;
            CPassword.Visibility = Visibility.Visible;
            TxtPassHidden.Visibility = Visibility.Collapsed;
        }

        private void ShowPasswordNew(object sender, MouseButtonEventArgs e)
        {
            imgShowPassNow.Visibility = Visibility.Collapsed;
            imgHidePassNow.Visibility = Visibility.Visible;
            TxtPassNowHidden.Text = NPassword.Password;
            NPassword.Visibility = Visibility.Collapsed;
            TxtPassNowHidden.Visibility = Visibility.Visible;
        }

        private void HidePasswordNew(object sender, MouseButtonEventArgs e)
        {
            imgShowPassNow.Visibility = Visibility.Visible;
            imgHidePassNow.Visibility = Visibility.Collapsed;
            NPassword.Password = TxtPassNowHidden.Text;
            NPassword.Visibility = Visibility.Visible;
            TxtPassNowHidden.Visibility = Visibility.Collapsed;
        }

        private void ShowPasswordNewConfirm(object sender, MouseButtonEventArgs e)
        {
            imgShowPassNowConfirm.Visibility = Visibility.Collapsed;
            imgHidePassNowConfirm.Visibility = Visibility.Visible;
            TxtPassNowConfirmHidden.Text = CNPassword.Password;
            CNPassword.Visibility = Visibility.Collapsed;
            TxtPassNowConfirmHidden.Visibility = Visibility.Visible;
        }

        private void HidePasswordNewConfirm(object sender, MouseButtonEventArgs e)
        {
            imgShowPassNowConfirm.Visibility = Visibility.Visible;
            imgHidePassNowConfirm.Visibility = Visibility.Collapsed;
            CNPassword.Password = TxtPassNowConfirmHidden.Text;
            CNPassword.Visibility = Visibility.Visible;
            TxtPassNowConfirmHidden.Visibility = Visibility.Collapsed;
        }
    }
}