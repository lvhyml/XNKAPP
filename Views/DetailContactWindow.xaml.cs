using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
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
using XNKApp.UserControls;
using XNKApp.Utils;
using XNKApp.ViewModels;

namespace XNKApp.Views
{
    /// <summary>
    /// Interaction logic for DetailContactWindow.xaml
    /// </summary>
    public partial class DetailContactWindow : MetroWindow
    {
        public SearchTab SearchTab { get; set; }
        public BackgroundWorker workerLoadSearch;

        public DetailContactWindow()
        {
            InitializeComponent();

            workerLoadSearch = new BackgroundWorker();

            workerLoadSearch.DoWork += (o, ea) =>
            {
                this.Dispatcher.Invoke(() =>
                {
                    BusyIndicator.IsActive = true;
                    SearchTab.opacityBackground.Visibility = Visibility.Visible;
                });

                //var obj = new Dictionary<string, string>
                //{
                //    { "company", SearchTab.username}
                //};
                //if (SearchTab.isCheckAccount.Equals("1"))
                //{
                //    SearchTab.ContactLinkedinCompany = HttpClientHelper<List<ContactLinkedinCompanyModel>>.PostTest(Global.ApiUriTest, Global.APILinkedin_Company_AutoSearch, obj);
                //    SearchTab.ContactGoogleCompany = HttpClientHelper<List<ContactGoogleCompanyModel>>.PostTest(Global.ApiUriTest, Global.APIGoogle_Company_AutoSearch, obj);
                //}
            };

            workerLoadSearch.RunWorkerCompleted += (o, ea) =>
            {
                try
                {
                    //var web = "";
                    //var linkedin = "";
                    //var orther_phone = "";
                    //var address = "";
                    //if (SearchTab.isCheckAccount.Equals("1"))
                    //{
                    //    tbl_Username.Text = SearchTab.username;
                    //    tbl_Phone.Text = SearchTab.phone;
                    //    //tbl_Email.Text = SearchTab.email;

                    //    if (SearchTab.ContactLinkedinCompany.Count() > 0)
                    //    {
                    //        foreach (var item in SearchTab.ContactLinkedinCompany)
                    //        {
                    //            web = web + item.url_website + "  ";
                    //            orther_phone = orther_phone + item.url_website + "  ";
                    //            linkedin = linkedin + item.url_website + "  ";
                    //        }
                    //    }
                    //    if (SearchTab.ContactGoogleCompany.Count() > 0)
                    //    {
                    //        foreach (var item in SearchTab.ContactGoogleCompany)
                    //        {
                    //            web = web + item.Website + "  ";
                    //            orther_phone = orther_phone + item.So_dien_thoai + "  ";
                    //            address = linkedin + item.Dia_chi + "  ";
                    //        }
                    //    }
                    //    tbl_UrlLinkedin.Text = linkedin;
                    //    tbl_UrlWebsite.Text = web;
                    //    tbl_OtherPhone.Text = orther_phone;
                    //    tbl_Address.Text = address;
                    //}

                    //if (SearchTab.isCheckAccount.Equals("0"))
                    //{
                    tbl_Username.Text = SearchTab.username;
                    tbl_Phone.Text = SearchTab.phone;
                    tbl_UrlLinkedin.Text = SearchTab.linkedin;
                    tbl_UrlWebsite.Text = SearchTab.website;

                    //if (SearchTab.email != null) activeIcon(img_website_full, img_website_none);
                    //else activeIcon(img_website_none, img_website_full);
                    activeIcon(img_email_none, img_email_full);

                    if (SearchTab.phone != null && SearchTab.phone != "") activeIcon(img_phone_full, img_phone_none);
                    else activeIcon(img_phone_none, img_phone_full);

                    if (SearchTab.linkedin != null && SearchTab.linkedin != "") activeIcon(img_linkedin_full, img_linkedin_none);
                    else activeIcon(img_linkedin_none, img_linkedin_full);

                    if (SearchTab.website != null && SearchTab.website != "") activeIcon(img_website_full, img_website_none);
                    else activeIcon(img_website_none, img_website_full);

                    //tbl_Email.Text = SearchTab.email;
                    //}

                    this.Dispatcher.Invoke(() =>
                    {
                        BusyIndicator.IsActive = false;
                    });
                }
                catch (Exception)
                {
                }
            };
        }

        public void activeIcon(Image image_visible, Image image_hidden)
        {
            image_visible.Visibility = Visibility.Visible;
            image_hidden.Visibility = Visibility.Hidden;
        }


        private void CloseImageButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTab.opacityBackground.Visibility = Visibility.Collapsed;
            Application.Current.MainWindow.Opacity = 1;
            workerLoadSearch.Dispose();

            this.Close();
        }

        private void tbl_UrlLinkedin_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            TextBlock btn = (TextBlock)sender;
            System.Diagnostics.Process.Start(new ProcessStartInfo
            {
                FileName = btn.Text,
                UseShellExecute = true
            });
        }

        private void tbl_UrlWebsite_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            TextBlock btn = (TextBlock)sender;
            System.Diagnostics.Process.Start(new ProcessStartInfo
            {
                FileName = btn.Text,
                UseShellExecute = true
            });
        }

        private void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Global.Printblock_Screen_Capture(this);
        }
    }
}
