using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XNKApp.ViewModels.Commands;

namespace XNKApp.ViewModels
{
    public class CompanyProfileViewModel : BaseViewModel
    {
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

        private string _Tax;

        public string Tax
        {
            get { return _Tax; }
            set { _Tax = value; OnPropertyChanged(); }
        }

        private string _AccountType;

        public string AccountType
        {
            get { return _AccountType; }
            set { _AccountType = value; OnPropertyChanged(); }
        }

        private string _Interested;

        public string Interested
        {
            get { return _Interested; }
            set { _Interested = value; OnPropertyChanged(); }
        }
    }
}
