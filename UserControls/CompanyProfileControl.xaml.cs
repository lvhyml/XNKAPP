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
using System.Windows.Navigation;
using System.Windows.Shapes;
using XNKApp.Utils;
using XNKApp.ViewModels;

namespace XNKApp.UserControls
{
    /// <summary>
    /// Interaction logic for CompanyProfileControl.xaml
    /// </summary>
    public partial class CompanyProfileControl : UserControl
    {
        public CompanyProfileViewModel CompanyProfileViewModel { get; set; }

        public CompanyProfileControl()
        {
            InitializeComponent();
            DataContext = CompanyProfileViewModel = new CompanyProfileViewModel();
            CompanyProfileViewModel.Username = Global.InfoUsernameModel.username;
            CompanyProfileViewModel.Profile_id = Global.InfoUsernameModel.profile_id;
            CompanyProfileViewModel.Email = Global.InfoUsernameModel.email;
            CompanyProfileViewModel.Address = Global.InfoUsernameModel.address;
            CompanyProfileViewModel.Tax = Global.InfoUsernameModel.tax;
            CompanyProfileViewModel.Phone = Global.InfoUsernameModel.phone;
            CompanyProfileViewModel.Country = Global.InfoUsernameModel.country;
            CompanyProfileViewModel.AccountType = Global.InfoUsernameModel.type;
            CompanyProfileViewModel.Interested = Global.InfoUsernameModel.interested_field;
        }

        private void btn_edit_contact_info_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btn_change_avatar_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
