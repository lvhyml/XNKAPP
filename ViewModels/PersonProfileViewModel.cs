using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using XNKApp.UserControls;
using XNKApp.Utils;
using XNKApp.ViewModels.Commands;

namespace XNKApp.ViewModels
{
    public class PersonProfileViewModel : BaseViewModel
    {
        public MainWindow MainWindow { get; set; }

        public ICommand DropBox_Country { get; set; }
        public PersonProfileControl PersonProfileControl { get; set; }

        public PersonProfileViewModel()
        {
            DropBox_Country = new RelayCommand<ComboBox>(p =>
            {
                _Country = p.SelectedValue.ToString();
            });
        }

        private string _Profile_id;

        public string Profile_id
        {
            get { return _Profile_id; }
            set { _Profile_id = value; OnPropertyChanged(); }
        }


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

        private string _Country;

        public string Country
        {
            get { return _Country; }
            set { _Country = value; OnPropertyChanged(); }
        }

        private string _Address;

        public string Address
        {
            get { return _Address; }
            set { _Address = value; OnPropertyChanged(); }
        }

        private string _Phone;

        public string Phone
        {
            get { return _Phone; }
            set { _Phone = value; OnPropertyChanged(); }
        }

        private string _Sex;

        public string Sex
        {
            get { return _Sex; }
            set { _Sex = value; OnPropertyChanged(); }
        }
    }
}
