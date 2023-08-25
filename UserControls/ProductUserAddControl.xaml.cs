using ControlzEx.Standard;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using XNKApp.Models;
using XNKApp.Models.ApiModels;
using XNKApp.Utils;
using XNKApp.ViewModels.Commands;
using XNKApp.Views;

namespace XNKApp.UserControls
{
    /// <summary>
    /// Interaction logic for ProductUserAddControl.xaml
    /// </summary>
    public partial class ProductUserAddControl : UserControl
    {
        public ProductTab productTab { get; set; }
        TextBox product_name { get; set; }
        TextBox product_price { get; set; }
        TextBox product_hscode { get; set; }
        TextBlock btn_text { get; set; }
        Button btn_edit_save { get; set; }
        bool is_check_click_edit = true;

        List<DefaultModel> ListMaterial = new List<DefaultModel>();
        List<DefaultModel> ListSize = new List<DefaultModel>();
        List<DefaultModel> ListPrice = new List<DefaultModel>();
        List<DefaultModel> ListStatus = new List<DefaultModel>();
        List<DefaultModel> ListTags = new List<DefaultModel>();
        List<DefaultModel> ListTech = new List<DefaultModel>();
        List<ImageModel> ListImage = new List<ImageModel>();

        public ProductUserAddControl()
        {
            InitializeComponent();
        }

        public List<ProductModel> ListSearchClick = new List<ProductModel>();

        private void btn_search_Click(object sender, RoutedEventArgs e)
        {
            ListSearchClick.Clear();
            Button btn = (Button)sender;
            var item = btn.DataContext as ProductModel;
            ListSearchClick.Add(item);
            if (Global.InfoUsernameModel.owner.Equals("1"))
            {
                productTab.TitleBar.activeTab(productTab.TitleBar.main_Search);
                productTab.TitleBar.inactiveTab(productTab.TitleBar.main_Price);
                productTab.TitleBar.inactiveTab(productTab.TitleBar.main_Administration);
                productTab.TitleBar.inactiveTab(productTab.TitleBar.main_Service);
                productTab.TitleBar.inactiveTab(productTab.TitleBar.main_ProductMe);
                productTab.TitleBar.CurrentTab = TypeTab.Search;
                productTab.TitleBar.MainWindow.SearchTab.Visibility = Visibility.Visible;
                productTab.TitleBar.MainWindow.CostCalculatingTab.Visibility = Visibility.Collapsed;
                productTab.TitleBar.MainWindow.ServiceTab.Visibility = Visibility.Collapsed;
                productTab.TitleBar.MainWindow.ProductTab.Visibility = Visibility.Collapsed;
                productTab.TitleBar.MainWindow.AdministrationTab.Visibility = Visibility.Collapsed;
                productTab.TitleBar.MainWindow.PersonProfileTab.Visibility = Visibility.Collapsed;
                productTab.TitleBar.MainWindow.CompanyProfileTab.Visibility = Visibility.Collapsed;
                productTab.TitleBar.MainWindow.SearchTab.ListSearchHSCode = ListSearchClick;
                productTab.TitleBar.MainWindow.SearchTab.lv_item_product.ItemsSource = productTab.TitleBar.MainWindow.SearchTab.ListSearchHSCode;

            }
            else
            {
                productTab.TitleBar.activeTab(productTab.TitleBar.main_Search);
                productTab.TitleBar.inactiveTab(productTab.TitleBar.main_Price);
                productTab.TitleBar.inactiveTab(productTab.TitleBar.main_Service);
                productTab.TitleBar.inactiveTab(productTab.TitleBar.main_ProductMe);
                productTab.TitleBar.CurrentTab = TypeTab.Search;
                productTab.TitleBar.MainWindow.SearchTab.Visibility = Visibility.Visible;
                productTab.TitleBar.MainWindow.CostCalculatingTab.Visibility = Visibility.Collapsed;
                productTab.TitleBar.MainWindow.ServiceTab.Visibility = Visibility.Collapsed;
                productTab.TitleBar.MainWindow.ProductTab.Visibility = Visibility.Collapsed;
                productTab.TitleBar.MainWindow.AdministrationTab.Visibility = Visibility.Collapsed;
                productTab.TitleBar.MainWindow.PersonProfileTab.Visibility = Visibility.Collapsed;
                productTab.TitleBar.MainWindow.CompanyProfileTab.Visibility = Visibility.Collapsed;
                productTab.TitleBar.MainWindow.SearchTab.ListSearchHSCode = ListSearchClick;
                productTab.TitleBar.MainWindow.SearchTab.lv_item_product.ItemsSource = productTab.TitleBar.MainWindow.SearchTab.ListSearchHSCode;
            }
        }

        private void btn_delete_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            var item = btn.DataContext as ProductModel;
            productTab.ListProductAddModel.Remove(item);
            this.Dispatcher.Invoke(() =>
            {
                lv_add_item_product.ItemsSource = null;
                lv_add_item_product.ItemsSource = productTab.ListProductAddModel;
            }, System.Windows.Threading.DispatcherPriority.Render);

            try
            {
                SaveProductModel saveProductModel = new SaveProductModel();
                saveProductModel.profile_id = Global.InfoUsernameModel.profile_id;
                saveProductModel.product_id = item.id.ToString();
                SaveProductResult result = HttpClientHelper<SaveProductResult>.Post(Global.ApiUri, Global.API_Delete_Product, saveProductModel);
                if (result.code.Equals("200"))
                {
                    ToastNotification.Instance.showSuccessNotification(Application.Current.FindResource("DelLikeSucess").ToString());
                }
                else
                {
                    ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("UnDelLikeSucess").ToString());
                }
            }
            catch (Exception ex)
            {
                ToastNotification.Instance.showErrorNotification(ex.ToString());
            }
        }

        private void btn_edit_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            var item = btn.DataContext as ProductModel;
            ListMaterial.Clear();
            ListSize.Clear();
            ListPrice.Clear();
            ListStatus.Clear();
            ListTags.Clear();
            ListTech.Clear();
            ListImage.Clear();
            AddProductWindow addProductWindow = new AddProductWindow();
            addProductWindow.Owner = Window.GetWindow(this);
            addProductWindow.searchTab = productTab.TitleBar.MainWindow.SearchTab;
            addProductWindow.productModel = item;
            addProductWindow.productTab = productTab;
            addProductWindow.Show();
            if (item.material != null && item.material != "")
            {
                foreach (var i in item.material.Split(','))
                {
                    ListMaterial.Add(new DefaultModel(i));
                }
            }
            if (item.price != null && item.price != "")
            {
                foreach (var i in item.price.Split(','))
                {
                    ListPrice.Add(new DefaultModel(i));
                }
            }
            if (item.size != null && item.size != "")
            {
                foreach (var i in item.size.Split(','))
                {
                    ListSize.Add(new DefaultModel(i));
                }
            }
            if (item.tags != null && item.tags != "")
            {
                foreach (var i in item.tags.Split(','))
                {
                    ListTags.Add(new DefaultModel(i));
                }
            }
            if (item.technical_standards != null && item.technical_standards != "")
            {
                foreach (var i in item.technical_standards.Split(','))
                {
                    ListTech.Add(new DefaultModel(i));
                }
            }
            if (item.status != null && item.status != "")
            {
                foreach (var i in item.status.Split(','))
                {
                    ListStatus.Add(new DefaultModel(i));
                }
            }
            if (item.image_url != null && item.image_url != "")
            {
                foreach (var i in item.image_url.Split(','))
                {
                    ListImage.Add(new ImageModel(i));
                }
            }

            if (ListImage.Count < 6)
            {
                while (ListImage.Count < 5)
                {
                    ListImage.Add(new ImageModel(AppDomain.CurrentDomain.BaseDirectory + "Images\\product_image_default.png"));
                }
            }
            addProductWindow.ListMaterial = ListMaterial;
            addProductWindow.ListPrice = ListPrice;
            addProductWindow.ListSize = ListSize;
            addProductWindow.ListTags = ListTags;
            addProductWindow.ListTech = ListTech;
            addProductWindow.ListStatus = ListStatus;
            addProductWindow.imageModel = ListImage;
            foreach (var i in ListImage)
            {
                addProductWindow.image_files.Add(i.Source);
            }
            addProductWindow.ic_material.ItemsSource = ListMaterial;
            addProductWindow.ic_price.ItemsSource = ListPrice;
            addProductWindow.ic_size.ItemsSource = ListSize;
            addProductWindow.ic_tag_product.ItemsSource = ListTags;
            addProductWindow.ic_tech_product.ItemsSource = ListTech;
            addProductWindow.ic_status.ItemsSource = ListStatus;
            addProductWindow.ic_image_product.ItemsSource = ListImage;
            addProductWindow.tbx_product_name.Text = item.name;
            addProductWindow.tbx_product_hscode.Text = item.hscode;
            addProductWindow.tbx_product_description.Text = item.description;
            addProductWindow.btn_save.Visibility = Visibility.Hidden;
            addProductWindow.btn_update.Visibility = Visibility.Visible;
            addProductWindow.tbl_title_name.Text = Application.Current.FindResource("UpdateProduct").ToString();
            productTab.opacityBackground.Visibility = Visibility.Visible;


        }

        private void Item_PreviewMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Grid btn = (Grid)sender;
            //Image clickedImage = btn.Children.OfType<Image>().FirstOrDefault();
            //clickedImage.IsHitTestVisible = false;
            var item = btn.DataContext as ProductModel;
            ListMaterial.Clear();
            ListSize.Clear();
            ListPrice.Clear();
            ListStatus.Clear();
            ListTags.Clear();
            ListTech.Clear();
            ListImage.Clear();
            AddProductWindow addProductWindow = new AddProductWindow();
            addProductWindow.Owner = Window.GetWindow(this);
            addProductWindow.searchTab = productTab.TitleBar.MainWindow.SearchTab;
            addProductWindow.productTab = productTab;
            addProductWindow.productModel = item;
            addProductWindow.Show();
            if (item.material != null && item.material != "")
            {
                foreach (var i in item.material.Split(','))
                {
                    ListMaterial.Add(new DefaultModel(i));
                }
            }
            if (item.price != null && item.price != "")
            {
                foreach (var i in item.price.Split(','))
                {
                    ListPrice.Add(new DefaultModel(i));
                }
            }
            if (item.size != null && item.size != "")
            {
                foreach (var i in item.size.Split(','))
                {
                    ListSize.Add(new DefaultModel(i));
                }
            }
            if (item.tags != null && item.tags != "")
            {
                foreach (var i in item.tags.Split(','))
                {
                    ListTags.Add(new DefaultModel(i));
                }
            }
            if (item.technical_standards != null && item.technical_standards != "")
            {
                foreach (var i in item.technical_standards.Split(','))
                {
                    ListTech.Add(new DefaultModel(i));
                }
            }
            if (item.status != null && item.status != "")
            {
                foreach (var i in item.status.Split(','))
                {
                    ListStatus.Add(new DefaultModel(i));
                }
            }
            if (item.image_url != null && item.image_url != "")
            {
                foreach (var i in item.image_url.Split(','))
                {
                    ListImage.Add(new ImageModel(i));
                }
            }
            if (ListImage.Count < 6)
            {
                while (ListImage.Count < 5)
                {
                    ListImage.Add(new ImageModel(AppDomain.CurrentDomain.BaseDirectory + "Images\\product_image_default.png"));
                }
            }

            addProductWindow.ic_material.ItemsSource = ListMaterial;
            addProductWindow.ic_price.ItemsSource = ListPrice;
            addProductWindow.ic_size.ItemsSource = ListSize;
            addProductWindow.ic_tag_product.ItemsSource = ListTags;
            addProductWindow.ic_tech_product.ItemsSource = ListTech;
            addProductWindow.ic_status.ItemsSource = ListStatus;
            addProductWindow.ic_image_product.ItemsSource = ListImage;
            addProductWindow.tbx_product_name.Text = item.name;
            addProductWindow.tbx_product_hscode.Text = item.hscode;
            addProductWindow.tbx_product_description.Text = item.description;
            addProductWindow.tbx_product_name.IsEnabled = false;
            addProductWindow.tbx_product_hscode.IsEnabled = false;
            addProductWindow.tbx_product_description.IsEnabled = false;
            addProductWindow.tbx_product_name.BorderThickness = new Thickness(0);
            addProductWindow.tbx_product_hscode.BorderThickness = new Thickness(0);
            addProductWindow.tbx_product_description.BorderThickness = new Thickness(0);
            addProductWindow.img_add_technical.Visibility = Visibility.Hidden;
            addProductWindow.img_add_tag.Visibility = Visibility.Hidden;
            addProductWindow.img_add_properties.Visibility = Visibility.Hidden;
            addProductWindow.btn_save.Visibility = Visibility.Hidden;
            addProductWindow.btn_update.Visibility = Visibility.Hidden;
            addProductWindow.tbl_title_name.Text = Application.Current.FindResource("DetailProduct").ToString();
            productTab.opacityBackground.Visibility = Visibility.Visible;
        }
    }
}
