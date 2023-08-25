using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using XNKApp.Models;
using XNKApp.Models.ApiModels;
using XNKApp.Utils;
using XNKApp.ViewModels.Commands;
using XNKApp.Views;

namespace XNKApp.UserControls
{
    /// <summary>
    /// Interaction logic for ProductTab.xaml
    /// </summary>
    public partial class ProductTab : UserControl
    {
        public List<ProductModel> ListProductLikeModel { get; set; }
        public List<ProductModel> ListSearchClick = new List<ProductModel>();
        List<DefaultModel> ListMaterial = new List<DefaultModel>();
        List<DefaultModel> ListSize = new List<DefaultModel>();
        List<DefaultModel> ListPrice = new List<DefaultModel>();
        List<DefaultModel> ListStatus = new List<DefaultModel>();
        List<DefaultModel> ListTags = new List<DefaultModel>();
        List<DefaultModel> ListTech = new List<DefaultModel>();
        List<ImageModel> ListImage = new List<ImageModel>();
        public BackgroundWorker workerLoadSearch;
        public BackgroundWorker workerLoadProductSearch;
        public List<ProductModel> ListProductAddModel { get; set; }
        public static GetApiAllProductModel DataAllProductAdd { get; set; }
        public static GetApiAllProductModel DataAllProductLike { get; set; }

        public TitleBar TitleBar { get; set; }

        public ProductTab()
        {
            InitializeComponent();
            ProductUserAddControl.productTab = this;

            workerLoadSearch = new BackgroundWorker();
            workerLoadSearch.DoWork += (o, ea) =>
            {
                ProfileIdModel profileIdModel = new ProfileIdModel();
                profileIdModel.profile_id = Global.InfoUsernameModel.profile_id;
                try
                {
                    DataAllProductLike = HttpClientHelper<GetApiAllProductModel>.Post(Global.ApiUri, Global.API_All_Product_User_Like, profileIdModel);
                    ListProductLikeModel = DataAllProductLike.data;
                }
                catch (Exception)
                {
                    System.Threading.Thread.Sleep(1000);
                    DataAllProductLike = HttpClientHelper<GetApiAllProductModel>.Post(Global.ApiUri, Global.API_All_Product_User_Like, profileIdModel);
                    ListProductLikeModel = DataAllProductLike.data;
                }
            };
            workerLoadSearch.RunWorkerCompleted += (o, ea) =>
            {

                foreach (var item in ListProductLikeModel)
                {
                    item.so_nguoi_mua = TitleBar.TitleBarModel.MainViewWindow.SearchTab.TotalTransaction(item.don_vi_doi_tac).ToString();
                    item.so_nguoi_ban = TitleBar.TitleBarModel.MainViewWindow.SearchTab.TotalTransaction(item.tax_code).ToString();
                    item.so_giao_dich_thuc_hien = TitleBar.TitleBarModel.MainViewWindow.SearchTab.TotalTransaction(item.gia_tri).ToString();
                    item.ngay_giao_dich_gan_nhat = TitleBar.TitleBarModel.MainViewWindow.SearchTab.FindTransactionLast(item.ngay_dk).ToString();
          
                    if (item.image_url != null && item.image_url != "")
                    {
                        item.image = item.image_url.Split(',')[0];
                    }
                    else
                    {
                        item.image = "/Images/product_image_default.png";
                    }
                }

                lv_save_item_product.ItemsSource = ListProductLikeModel;
                TitleBar.activeTab(main_product_user_like);
                TitleBar.inactiveTab(main_product_user_add);
                this.ProductUserLike.Visibility = Visibility.Visible;
                this.ProductUserAddControl.Visibility = Visibility.Collapsed;
            };
            workerLoadSearch.RunWorkerAsync();

            workerLoadProductSearch = new BackgroundWorker();
            workerLoadProductSearch.DoWork += (o, ea) =>
            {
                ProfileIdModel profileIdModel = new ProfileIdModel();
                profileIdModel.profile_id = Global.InfoUsernameModel.profile_id;
                try
                {
                    DataAllProductAdd = HttpClientHelper<GetApiAllProductModel>.Post(Global.ApiUri, Global.API_Get_Add_Product, profileIdModel);
                    ListProductAddModel = DataAllProductAdd.data;
                }
                catch (Exception)
                {
                    System.Threading.Thread.Sleep(1000);
                    DataAllProductAdd = HttpClientHelper<GetApiAllProductModel>.Post(Global.ApiUri, Global.API_Get_Add_Product, profileIdModel);
                    ListProductAddModel = DataAllProductAdd.data;
                }
            };
            workerLoadProductSearch.RunWorkerCompleted += (o, ea) =>
            {

                foreach (var item in ListProductAddModel)
                {
                    item.so_nguoi_mua = TitleBar.TitleBarModel.MainViewWindow.SearchTab.TotalTransaction(item.don_vi_doi_tac).ToString();
                    item.so_nguoi_ban = TitleBar.TitleBarModel.MainViewWindow.SearchTab.TotalTransaction(item.tax_code).ToString();
                    item.so_giao_dich_thuc_hien = TitleBar.TitleBarModel.MainViewWindow.SearchTab.TotalTransaction(item.gia_tri).ToString();
                    item.ngay_giao_dich_gan_nhat = TitleBar.TitleBarModel.MainViewWindow.SearchTab.FindTransactionLast(item.ngay_dk).ToString();

                 
                    if (item.image_url != null && item.image_url != "")
                    {
                        item.image = item.image_url.Split(',')[0];
                    }
                    else
                    {
                        item.image = "/Images/product_image_default.png";
                    }
                }

                ProductUserAddControl.lv_add_item_product.ItemsSource = ListProductAddModel;
                TitleBar.activeTab(main_product_user_add);
                TitleBar.inactiveTab(main_product_user_like);
                this.ProductUserAddControl.Visibility = Visibility.Visible;
                this.ProductUserLike.Visibility = Visibility.Collapsed;
            };
            
        }

        private void btn_search_Click(object sender, RoutedEventArgs e)
        {
            ListSearchClick.Clear();
            Button btn = (Button)sender;
            var item = btn.DataContext as ProductModel;
            ListSearchClick.Add(item);
            if (Global.InfoUsernameModel.owner.Equals("1"))
            {
                TitleBar.activeTab(TitleBar.main_Search);
                TitleBar.inactiveTab(TitleBar.main_Price);
                TitleBar.inactiveTab(TitleBar.main_Administration);
                TitleBar.inactiveTab(TitleBar.main_Service);
                TitleBar.inactiveTab(TitleBar.main_ProductMe);
                TitleBar.CurrentTab = TypeTab.Search;
                TitleBar.MainWindow.SearchTab.Visibility = Visibility.Visible;
                TitleBar.MainWindow.CostCalculatingTab.Visibility = Visibility.Collapsed;
                TitleBar.MainWindow.ServiceTab.Visibility = Visibility.Collapsed;
                TitleBar.MainWindow.ProductTab.Visibility = Visibility.Collapsed;
                TitleBar.MainWindow.AdministrationTab.Visibility = Visibility.Collapsed;
                TitleBar.MainWindow.PersonProfileTab.Visibility = Visibility.Collapsed;
                TitleBar.MainWindow.CompanyProfileTab.Visibility = Visibility.Collapsed;
                TitleBar.MainWindow.SearchTab.ListSearchHSCode = ListSearchClick;
                TitleBar.MainWindow.SearchTab.lv_item_product.ItemsSource = TitleBar.MainWindow.SearchTab.ListSearchHSCode;

            }
            else
            {
                TitleBar.activeTab(TitleBar.main_Search);
                TitleBar.inactiveTab(TitleBar.main_Price);
                TitleBar.inactiveTab(TitleBar.main_Service);
                TitleBar.inactiveTab(TitleBar.main_ProductMe);
                TitleBar.CurrentTab = TypeTab.Search;
                TitleBar.MainWindow.SearchTab.Visibility = Visibility.Visible;
                TitleBar.MainWindow.CostCalculatingTab.Visibility = Visibility.Collapsed;
                TitleBar.MainWindow.ServiceTab.Visibility = Visibility.Collapsed;
                TitleBar.MainWindow.ProductTab.Visibility = Visibility.Collapsed;
                TitleBar.MainWindow.AdministrationTab.Visibility = Visibility.Collapsed;
                TitleBar.MainWindow.PersonProfileTab.Visibility = Visibility.Collapsed;
                TitleBar.MainWindow.CompanyProfileTab.Visibility = Visibility.Collapsed;
                TitleBar.MainWindow.SearchTab.ListSearchHSCode = ListSearchClick;
                TitleBar.MainWindow.SearchTab.lv_item_product.ItemsSource = TitleBar.MainWindow.SearchTab.ListSearchHSCode;
            }
        }

        private void btn_delete_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            var item = btn.DataContext as ProductModel;
            ListProductLikeModel.Remove(item);
            this.Dispatcher.Invoke(() =>
            {
                lv_save_item_product.ItemsSource = null;
                lv_save_item_product.ItemsSource = ListProductLikeModel;
            }, System.Windows.Threading.DispatcherPriority.Render);

            try
            {
                SaveProductModel saveProductModel = new SaveProductModel();
                saveProductModel.profile_id = Global.InfoUsernameModel.profile_id;
                saveProductModel.product_id = item.id.ToString();
                SaveProductResult result = HttpClientHelper<SaveProductResult>.Post(Global.ApiUri, Global.API_UnSave_Product, saveProductModel);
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

        private void main_product_user_like_Click(object sender, RoutedEventArgs e)
        {
            workerLoadProductSearch.Dispose();
            workerLoadSearch.RunWorkerAsync();
        }

        private void main_product_user_add_Click(object sender, RoutedEventArgs e)
        {
            workerLoadSearch.Dispose();
            workerLoadProductSearch.RunWorkerAsync();
        }

        private void Add_Product_Click(object sender, RoutedEventArgs e)
        {
            AddProductWindow addProductWindow = new AddProductWindow();
            addProductWindow.productTab = this; 
            addProductWindow.searchTab = TitleBar.MainWindow.SearchTab;
            addProductWindow.Owner = Window.GetWindow(this);
            addProductWindow.Show();
            opacityBackground.Visibility = Visibility.Visible;
        }

        private void Item_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            Grid btn = (Grid)sender;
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
            addProductWindow.searchTab = this.TitleBar.MainWindow.SearchTab;
            addProductWindow.productModel = item;
            addProductWindow.productTab = this;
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
            addProductWindow.btn_save.Visibility = Visibility.Visible;
            addProductWindow.btn_update.Visibility = Visibility.Hidden;
            addProductWindow.tbl_title_name.Text = Application.Current.FindResource("AddProduct").ToString();
            this.opacityBackground.Visibility = Visibility.Visible;

        }
    }
}