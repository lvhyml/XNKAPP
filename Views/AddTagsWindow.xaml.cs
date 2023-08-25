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
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using XNKApp.Models;
using XNKApp.Utils;
using XNKApp.ViewModels.Commands;

namespace XNKApp.Views
{
    /// <summary>
    /// Interaction logic for AddTagsWindow.xaml
    /// </summary>
    public partial class AddTagsWindow : MetroWindow
    {
        public AddProductWindow addProductWindow { get; set; }
        public List<DefaultModel> ListUserTag = new List<DefaultModel>();
        public string user_tag { set; get; }

        public AddTagsWindow()
        {
            InitializeComponent();
        }

        private void CloseImageButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            addProductWindow.ListTags = this.ListUserTag;
            this.Dispatcher.Invoke(() =>
            {
                addProductWindow.ic_tag_product.ItemsSource = null;
                addProductWindow.ic_tag_product.ItemsSource = addProductWindow.ListTags;
            }, System.Windows.Threading.DispatcherPriority.Render);
            addProductWindow.opacityBackground.Visibility = Visibility.Collapsed;
        }


        private void Item_Tag_Click(object sender, RoutedEventArgs e)
        {

        }

        private void tb_add_new_tag_TextChanged(object sender, TextChangedEventArgs e)
        {
            user_tag = this.tb_add_new_tag.Text;
        }

        private void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Global.Printblock_Screen_Capture(this);
        }

        private void User_Add_Click(object sender, RoutedEventArgs e)
        {
            if (user_tag != null && user_tag != "")
            {
                ListUserTag.Add(new DefaultModel(user_tag));
            }
            else ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("CheckInput").ToString());

            this.Dispatcher.Invoke(() =>
            {
                ic_tags_user_add.ItemsSource = null;
                ic_tags_user_add.ItemsSource = ListUserTag;
                this.tb_add_new_tag.Text = null;
            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void Del_User_Add_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            ListUserTag.Remove(btn.DataContext as DefaultModel);
            this.Dispatcher.Invoke(() =>
            {
                ic_tags_user_add.ItemsSource = null;
                ic_tags_user_add.ItemsSource = ListUserTag;
            }, System.Windows.Threading.DispatcherPriority.Render);
        }
    }
}
