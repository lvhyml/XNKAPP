using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using XNKApp.ViewModels.Commands;
using System.Windows.Controls.Primitives;

namespace XNKApp.UserControls
{
    /// <summary>
    /// Interaction logic for AdministrationTab.xaml
    /// </summary>
    public partial class AdministrationTab : UserControl
    {
        public BackgroundWorker workerLoadSearch;
        public List<ListAccountResult> ListAccountResult { get; set; }
        public ActiveModel activeModel = new ActiveModel();

        public AdministrationTab()
        {
            InitializeComponent();
            if (Global.InfoUsernameModel.owner.Equals("1"))
            {
                workerLoadSearch = new BackgroundWorker();
                workerLoadSearch.DoWork += (o, ea) =>
                {
                    ListAccountModel listAccountModel = new ListAccountModel();
                    listAccountModel.owner = Global.InfoUsernameModel.owner;
                    try
                    {
                        Global.ListAccount = HttpClientHelper<List<ListAccountResult>>.Post(Global.ApiUri, Global.API_List_Account, listAccountModel);
                    }
                    catch (Exception)
                    {
                        System.Threading.Thread.Sleep(1000);
                        Global.ListAccount = HttpClientHelper<List<ListAccountResult>>.Post(Global.ApiUri, Global.API_List_Account, listAccountModel);
                    }
                };
                workerLoadSearch.RunWorkerCompleted += (o, ea) =>
                {
                    ListAccountResult = Global.ListAccount;
                    lv_list_user.ItemsSource = ListAccountResult;
                };
                workerLoadSearch.RunWorkerAsync();
            }
        }

        private void ToggleButton_Click(object sender, RoutedEventArgs e)
        {
            ToggleButton btn = (ToggleButton)sender;
            var item = btn.DataContext as ListAccountResult;
            activeModel.profile_id = item.profile_id;
            activeModel.active = item.active;
            if ((bool)(sender as ToggleButton).IsChecked)
            {

                var result = HttpClientHelper<SaveProductResult>.Post(Global.ApiUri, Global.API_Active_User, activeModel);
                if (result.code.Equals("200"))
                {
                    ToastNotification.Instance.showSuccessNotification(Application.Current.FindResource("Actived").ToString());
                }
                else
                {
                    ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("NotActived").ToString());
                }
            }
            else
            {
                var result = HttpClientHelper<SaveProductResult>.Post(Global.ApiUri, Global.API_Active_User, activeModel);
                if (result.code.Equals("200"))
                {
                    ToastNotification.Instance.showSuccessNotification(Application.Current.FindResource("CancelActived").ToString());
                }
                else
                {
                    ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("NotCancelActived").ToString());
                }

            }
        }
    }
}
