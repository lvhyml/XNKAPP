using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using XNKApp.Models;
using XNKApp.Models.ApiModels;
using XNKApp.UserControls;
using XNKApp.Utils;
using XNKApp.ViewModels.Commands;
using XNKApp.Views;

namespace XNKApp.ViewModels
{
    public class PersonRegisterViewModel : BaseViewModel
    {
        public RegisterWindow RegisterWindow { get; set; }
        public LoginWindow LoginWindow { get; set; }
        public PersonRegisterControl PersonRegisterControl { get; set; }
        public ICommand PasswordChanged { get; set; }
        public ICommand ConfirmPasswordChanged { get; set; }
        //public ICommand Btn_Register_Click { get; set; }
        public ICommand DropBox_Country { get; set; }

        private string _Username;
        public string Username
        {
            get { return _Username; }
            set { _Username = value; OnPropertyChanged(); }
        }
        private string _Email;
        public string Email
        {
            get { return _Email; }
            set { _Email = value; OnPropertyChanged(); }
        }

        private string _Password;
        public string Password
        {
            get { return _Password; }
            set { _Password = value; OnPropertyChanged(); }
        }

        private string _ConfirmPassword;
        public string ConfirmPassword
        {
            get { return _ConfirmPassword; }
            set { _ConfirmPassword = value; OnPropertyChanged(); }
        }

        private string _Phone;
        public string Phone
        {
            get { return _Phone; }
            set { _Phone = value; OnPropertyChanged(); }
        }

        private string _Country;
        public string Country
        {
            get { return _Country; }
            set { _Country = value; OnPropertyChanged(); }
        }  
        
        private string _AccountType;
        public string AccountType
        {
            get { return _AccountType; }
            set { _AccountType = value; OnPropertyChanged(); }
        }

        private string _TxtPassHidden;

        public string TxtPassHidden
        {
            get { return _TxtPassHidden; }
            set { _TxtPassHidden = value; OnPropertyChanged(); }
        }

        private string _TxtConfirmPasswordHidden;

        public string TxtConfirmPasswordHidden
        {
            get { return _TxtConfirmPasswordHidden; }
            set { _TxtConfirmPasswordHidden = value; OnPropertyChanged(); }
        }
        private string _Interested;
        public string Interested
        {
            get { return _Interested; }
            set { _Interested = value; OnPropertyChanged(); }
        }
        public PersonRegisterViewModel()
        {
            PasswordChanged = new RelayCommand<PasswordBox>(p =>
            {
                _Password = p.Password;
            });

            ConfirmPasswordChanged = new RelayCommand<PasswordBox>(p =>
            {
                _ConfirmPassword = p.Password;
            });

            DropBox_Country = new RelayCommand<ComboBox>(p =>
            {
                _Country = p.SelectedValue.ToString();

            });

        }

    }
}
