using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using XNKApp.UserControls;
using XNKApp.ViewModels.Commands;
using XNKApp.Views;

namespace XNKApp.ViewModels
{
    public class ChangePasswordViewModel:BaseViewModel
    {
        public ICommand CurrentPassword { get; set; }
        public ICommand NewPassword { get; set; }
        public ICommand ConfirmNewPassword { get; set; }
        public ChangePassword ChangePassword { get; set; }
        private string _TxtPassHidden;

        public string TxtPassHidden
        {
            get { return _TxtPassHidden; }
            set { _TxtPassHidden = value; OnPropertyChanged(); }
        }
        private string _TxtPassNowHidden;

        public string TxtPassNowHidden
        {
            get { return _TxtPassNowHidden; }
            set { _TxtPassNowHidden = value; OnPropertyChanged(); }
        }
        private string _TxtPassNowConfirmHidden;

        public string TxtPassNowConfirmHidden
        {
            get { return _TxtPassNowConfirmHidden; }
            set { _TxtPassNowConfirmHidden = value; OnPropertyChanged(); }
        }
        private string _CPassword;
        public string CPassword
        {
            get { return _CPassword; }
            set { _CPassword = value; OnPropertyChanged(); }
        }

        private string _NPassword;
        public string NPassword
        {
            get { return _NPassword; }
            set { _NPassword = value; OnPropertyChanged(); }
        }


        private string _CNPassword;
        public string CNPassword
        {
            get { return _CNPassword; }
            set { _CNPassword = value; OnPropertyChanged(); }
        }

        public ChangePasswordViewModel()
        {
            CurrentPassword = new RelayCommand<PasswordBox>(p =>
            {
                _CPassword = p.Password;
            });

            NewPassword = new RelayCommand<PasswordBox>(p =>
            {
                _NPassword = p.Password;
            });

            ConfirmNewPassword = new RelayCommand<PasswordBox>(p =>
            {
                _CNPassword = p.Password;
            });

        }
    }
}
