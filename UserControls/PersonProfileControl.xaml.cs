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
using XNKApp.Business;
using XNKApp.Models;
using XNKApp.Models.ApiModels;
using XNKApp.Utils;
using XNKApp.ViewModels;
using XNKApp.ViewModels.Commands;
using XNKApp.Views;

namespace XNKApp.UserControls
{
    /// <summary>
    /// Interaction logic for ProfileAccountControl.xaml
    /// </summary>
    public partial class PersonProfileControl : UserControl
    {
        public PersonProfileViewModel PersonProfileViewModel { get; set; }
        public MainWindow MainWindow { get; set; }


        public PersonProfileControl()
        {
            InitializeComponent();
            DataContext = PersonProfileViewModel = new PersonProfileViewModel();
            PersonProfileViewModel.PersonProfileControl = this;

            PersonProfileViewModel.Username = Global.InfoUsernameModel.username;
            PersonProfileViewModel.Profile_id = Global.InfoUsernameModel.profile_id;
            PersonProfileViewModel.Email = Global.InfoUsernameModel.email;
            PersonProfileViewModel.Address = Global.InfoUsernameModel.address;
            PersonProfileViewModel.Sex = Global.InfoUsernameModel.sex;
            PersonProfileViewModel.Phone = Global.InfoUsernameModel.phone;
            PersonProfileViewModel.Country = Global.InfoUsernameModel.country;

        }


        private void btn_edit_contact_info_Click(object sender, RoutedEventArgs e)
        {
            tbl_addres.Visibility = Visibility.Collapsed;
            tbl_country.Visibility = Visibility.Collapsed;
            tbl_phone.Visibility = Visibility.Collapsed;
            tbl_sex.Visibility = Visibility.Collapsed;
            btn_edit_contact_info.Visibility = Visibility.Collapsed;

            tbx_addres.Visibility = Visibility.Visible;
            tbx_country.Visibility = Visibility.Visible;
            tbx_phone.Visibility = Visibility.Visible;
            tbx_sex.Visibility = Visibility.Visible;
            grid_edit_button.Visibility = Visibility.Visible;

        }

        private void btn_change_avatar_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btn_save_contact_info_Click(object sender, RoutedEventArgs e)
        {
            Save();
        }

        public void Save()
        {
            EditProfileModel editProfileModel = new EditProfileModel()
            {
                email = (this.DataContext as PersonProfileViewModel).Email,
                address = (this.DataContext as PersonProfileViewModel).Address,
                phone_number = (this.DataContext as PersonProfileViewModel).Phone,
                nationality = (this.DataContext as PersonProfileViewModel).Country,
                sex = (this.DataContext as PersonProfileViewModel).Sex,
                tax_number = null,
            };
            try
            {

                var brush = ColorUtil.MakeBrush("#FF0E40");

                if (string.IsNullOrEmpty((this.DataContext as PersonProfileViewModel).Email))
                {
                    throw new Exception(Application.Current.FindResource("Enter_Email").ToString());
                }
                if (string.IsNullOrEmpty((this.DataContext as PersonProfileViewModel).Address))
                {
                    throw new Exception(Application.Current.FindResource("Enter_Address").ToString());
                }
                if (string.IsNullOrEmpty((this.DataContext as PersonProfileViewModel).Country))
                {
                    throw new Exception(Application.Current.FindResource("Enter_Country").ToString());
                }
                if (string.IsNullOrEmpty((this.DataContext as PersonProfileViewModel).Phone))
                {
                    throw new Exception(Application.Current.FindResource("Enter_Phone").ToString());
                }

                try
                {
                    var result = HttpClientHelper<ResultHttp>.Put(Global.ApiUri, Global.APIEditProfile, editProfileModel);

                    if (result.code == "200")
                    {
                        ToastNotification.Instance.showSuccessNotification(Application.Current.FindResource("SaveSucess").ToString());
                        tbl_addres.Visibility = Visibility.Visible;
                        tbl_country.Visibility = Visibility.Visible;
                        tbl_phone.Visibility = Visibility.Visible;
                        tbl_sex.Visibility = Visibility.Visible;
                        btn_edit_contact_info.Visibility = Visibility.Visible;

                        tbx_addres.Visibility = Visibility.Collapsed;
                        tbx_country.Visibility = Visibility.Collapsed;
                        tbx_phone.Visibility = Visibility.Collapsed;
                        tbx_sex.Visibility = Visibility.Collapsed;
                        grid_edit_button.Visibility = Visibility.Collapsed;

                        Global.InfoUsernameModel.email = editProfileModel.email;
                        Global.InfoUsernameModel.phone = editProfileModel.phone_number;
                        Global.InfoUsernameModel.address = editProfileModel.address;
                        Global.InfoUsernameModel.sex = editProfileModel.sex;
                        (this.DataContext as PersonProfileViewModel).Email = Global.InfoUsernameModel.email;
                        (this.DataContext as PersonProfileViewModel).Phone = Global.InfoUsernameModel.phone;
                        (this.DataContext as PersonProfileViewModel).Address = Global.InfoUsernameModel.address;
                        (this.DataContext as PersonProfileViewModel).Sex = Global.InfoUsernameModel.sex;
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

        private void btn_cancel_contact_info_Click(object sender, RoutedEventArgs e)
        {
            tbl_addres.Visibility = Visibility.Visible;
            tbl_country.Visibility = Visibility.Visible;
            tbl_phone.Visibility = Visibility.Visible;
            tbl_sex.Visibility = Visibility.Visible;
            btn_edit_contact_info.Visibility = Visibility.Visible;

            tbx_addres.Visibility = Visibility.Collapsed;
            tbx_country.Visibility = Visibility.Collapsed;
            tbx_phone.Visibility = Visibility.Collapsed;
            tbx_sex.Visibility = Visibility.Collapsed;
            grid_edit_button.Visibility = Visibility.Collapsed;
        }
        private void tbx_country_TextChanged(object sender, TextChangedEventArgs e)
        {
            (this.DataContext as PersonProfileViewModel).Country = this.tbx_country.Text;
        }

        private void tbx_addres_TextChanged(object sender, TextChangedEventArgs e)
        {
            (this.DataContext as PersonProfileViewModel).Address = this.tbx_addres.Text;

        }

        private void tbx_phone_TextChanged(object sender, TextChangedEventArgs e)
        {
            (this.DataContext as PersonProfileViewModel).Phone = this.tbx_phone.Text;

        }

        private void tbx_sex_TextChanged(object sender, TextChangedEventArgs e)
        {
            (this.DataContext as PersonProfileViewModel).Sex = this.tbx_sex.Text;

        }
    }
}
