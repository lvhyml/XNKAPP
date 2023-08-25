using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using XNKApp.Control.ViewModels;
using XNKApp.Models;
using XNKApp.Models.ApiModels;
using XNKApp.Utils;
using XNKApp.ViewModels;
using XNKApp.ViewModels.Commands;
using System.Windows.Controls.DataVisualization.Charting;
using XNKApp.Views;
using Button = System.Windows.Controls.Button;
using Image = System.Windows.Controls.Image;
using System.Windows.Shapes;
using System.Diagnostics;
using System.Windows.Documents;

namespace XNKApp.UserControls
{
    /// <summary>
    /// Interaction logic for SearchTab.xaml
    /// </summary>
    /// 
    public enum TypeListSearch
    {
        Default = 0,
        HSCode = 1,
        Text = 2
    }

    public partial class SearchTab : UserControl
    {
        private TypeListSearch isCheckSearch = TypeListSearch.Default;
        public SearchTabModels searchTabModels { get; set; }
        public List<ContactMSTCompanyModel> ContactMSTCompany { get; set; }
        public List<ContactLinkedinCompanyModel> ContactLinkedinCompany { get; set; }
        public List<ContactLinkedinCompanyModel> ContactLinkedinInfoCompany = new List<ContactLinkedinCompanyModel>();
        public List<ContactGoogleCompanyModel> ContactGoogleCompany { get; set; }
        public List<ProductModel> ListProductModel { get; set; }
        public List<ProductModel> ListSearchHSCode { get; set; }
        public List<ContactCompanyModel> ContactCompanyList { get; set; }
        public SearchExtractProductInfoResult ExtractProductInfoResult { get; set; }
        public BackgroundWorker workerLoadSearch;
        BackgroundWorker workerSearchCode = new BackgroundWorker();
        BackgroundWorker workerSearchText = new BackgroundWorker();
        BackgroundWorker workerSearchChart = new BackgroundWorker();
        public ProductModel ItemLikeProductClick { get; set; }
        public ProductModel ItemProductClick { get; set; }
        public ContactCompanyModel ItemContactClick { get; set; }
        public CountryViewModel ItemCountryClick { get; set; }
        public ProductStatusViewModel ItemProductStatusClick { get; set; }
        public DefautlViewModel ItemPriceClick { get; set; }
        public DefautlViewModel ItemSizeClick { get; set; }
        public DefautlViewModel ItemTechnicalClick { get; set; }
        public DomainViewModel ItemDomainClick { get; set; }
        public List<CountryViewModel> ListCountryViewModels { get; set; }
        public List<ProductStatusViewModel> ListProductStatusViewModels { get; set; }
        public List<DefautlViewModel> ListPriceViewModels { get; set; }
        public List<DefautlViewModel> ListSizeViewModels { get; set; }
        public List<DefautlViewModel> ListTechnicalViewModels { get; set; }
        public List<DomainViewModel> ListDomainViewModels { get; set; }
        public string isCheckAccount { get; set; }
        public string username { get; set; }
        public string phone { get; set; }
        public string linkedin { get; set; }
        public string website { get; set; }
        //public string email { get; set; }
        string api_path = "";
        int count_Search = 0;
        public List<ProductStatusViewModel> productStatus = new List<ProductStatusViewModel>();
        public List<CountryViewModel> countries = new List<CountryViewModel>();
        public List<DefautlViewModel> prices = new List<DefautlViewModel>();
        public List<DefautlViewModel> sizes = new List<DefautlViewModel>();
        public List<DomainViewModel> domains = new List<DomainViewModel>();
        public List<DefautlViewModel> technicals = new List<DefautlViewModel>();
        List<DefaultModel> ListMaterial = new List<DefaultModel>();
        List<DefaultModel> ListSize = new List<DefaultModel>();
        List<DefaultModel> ListPrice = new List<DefaultModel>();
        List<DefaultModel> ListStatus = new List<DefaultModel>();
        List<DefaultModel> ListTags = new List<DefaultModel>();
        List<DefaultModel> ListTech = new List<DefaultModel>();
        List<ImageModel> ListImage = new List<ImageModel>();
        CountSearchModel countSearchModel = new CountSearchModel();
        List<ProductModel> product_tmp = new List<ProductModel>();
        List<KeyValuePair<string, double>> keyValuePairsListweight = new List<KeyValuePair<string, double>>();
        List<KeyValuePair<string, double>> keyValuePairsListPrice = new List<KeyValuePair<string, double>>();
        #region khai bao
        string inputFormat = "dd/MM/yyyy hh:mm:ss tt";
        double weight1 = 0;
        double weight2 = 0;
        double weight3 = 0;
        double weight4 = 0;
        double weight5 = 0;
        double weight6 = 0;
        double weight7 = 0;
        double weight8 = 0;
        double weight9 = 0;
        double weight10 = 0;
        double weight11 = 0;
        double weight12 = 0;
        double price1 = 0;
        double price2 = 0;
        double price3 = 0;
        double price4 = 0;
        double price5 = 0;
        double price6 = 0;
        double price7 = 0;
        double price8 = 0;
        double price9 = 0;
        double price10 = 0;
        double price11 = 0;
        double price12 = 0;
        string date1 = DateTime.Now.ToString("MM/yyyy");
        string date2 = DateTime.Now.ToString("MM/yyyy");
        string date3 = DateTime.Now.ToString("MM/yyyy");
        string date4 = DateTime.Now.ToString("MM/yyyy");
        string date5 = DateTime.Now.ToString("MM/yyyy");
        string date6 = DateTime.Now.ToString("MM/yyyy");
        string date7 = DateTime.Now.ToString("MM/yyyy");
        string date8 = DateTime.Now.ToString("MM/yyyy");
        string date9 = DateTime.Now.ToString("MM/yyyy");
        string date10 = DateTime.Now.ToString("MM/yyyy");
        string date11 = DateTime.Now.ToString("MM/yyyy");
        string date12 = DateTime.Now.ToString("MM/yyyy");
        #endregion
        NamePartnerModel namePartnerModel = new NamePartnerModel();
        int page = 1;
        int limit = 20;

        public SearchTab()
        {
            InitializeComponent();
            DataContext = searchTabModels = new SearchTabModels();

            if (Global.InfoUsernameModel.active.Equals("1"))
            {
                search_not_actived.Visibility = Visibility.Collapsed;
                search_actived.Visibility = Visibility.Visible;
                SearchFieldModel searchFieldModel = new SearchFieldModel();
                searchFieldModel.interested_field = Global.InfoUsernameModel.interested_field;
                workerLoadSearch = new BackgroundWorker();

                workerLoadSearch.DoWork += (o, ea) =>
                {
                    try
                    {
                        if (Global.InfoUsernameModel.interested_field == null || Global.InfoUsernameModel.interested_field == "")
                        {
                            BusyIndicator.IsActive = true;
                            Global.DataAllProductModel = HttpClientHelper<GetApiAllProductModel>.Get(Global.APIGet_All_Product, page, limit);
                            Global.ListProductModel = Global.DataAllProductModel.data;
                        }
                        else if (Global.InfoUsernameModel.interested_field != null)
                        {
                            BusyIndicator.IsActive = true;
                            Global.ListProductModel = HttpClientHelper<List<ProductModel>>.Post(Global.ApiUri, Global.API_Search_Field, searchFieldModel);
                            foreach (var field in Global.InfoUsernameModel.interested_field.Split(','))
                            {
                                domains.Add(new DomainViewModel(field));
                            }
                            this.Dispatcher.Invoke(() =>
                            {
                                ic_domain.ItemsSource = null;
                                ic_domain.ItemsSource = ListDomainViewModels;
                                ListDomainViewModels = domains;
                                ic_domain.ItemsSource = ListDomainViewModels;
                            }, System.Windows.Threading.DispatcherPriority.Render);
                        }

                    }
                    catch (Exception)
                    {
                        System.Threading.Thread.Sleep(1000);
                        if (Global.InfoUsernameModel.interested_field == null || Global.InfoUsernameModel.interested_field == "")
                        {
                            Global.DataAllProductModel = HttpClientHelper<GetApiAllProductModel>.Get(Global.APIGet_All_Product, page, limit);
                            Global.ListProductModel = Global.DataAllProductModel.data;
                        }
                        else if (Global.InfoUsernameModel.interested_field != null)
                        {
                            Global.ListProductModel = HttpClientHelper<List<ProductModel>>.Post(Global.ApiUri, Global.API_Search_Field, searchFieldModel);
                            foreach (var field in Global.InfoUsernameModel.interested_field.Split(','))
                            {
                                domains.Add(new DomainViewModel(field));
                            }
                            this.Dispatcher.Invoke(() =>
                            {
                                ic_domain.ItemsSource = null;
                                ic_domain.ItemsSource = ListDomainViewModels;
                                ListDomainViewModels = domains;
                                ic_domain.ItemsSource = ListDomainViewModels;
                            }, System.Windows.Threading.DispatcherPriority.Render);
                        }

                    }
                };
                workerLoadSearch.RunWorkerCompleted += (o, ea) =>
                {
                    ListProductModel = Global.ListProductModel;
                    foreach (var item in ListProductModel)
                    {

                        item.so_nguoi_mua = TotalTransaction(item.don_vi_doi_tac).ToString();

                        item.so_nguoi_ban = TotalTransaction(item.tax_code).ToString();

                        item.so_giao_dich_thuc_hien = TotalTransaction(item.gia_tri).ToString();

                        item.ngay_giao_dich_gan_nhat = FindTransactionLast(item.ngay_dk).ToString();

                        if (item.image_url != null && item.image_url != "")
                        {
                            item.image = item.image_url.Split(',')[0];
                        }
                        else
                        {
                            item.image = "/Images/product_image_default.png";
                        }
                    }

                    tbl_count_interested.Text = "(" + domains.Count().ToString() + ")";

                    lv_item_product.ItemsSource = ListProductModel;
                    BusyIndicator.IsActive = false;
                    isCheckSearch = TypeListSearch.Default;

                };
                workerLoadSearch.RunWorkerAsync();
            }
            else
            {
                search_actived.Visibility = Visibility.Collapsed;
                search_not_actived.Visibility = Visibility.Visible;
            }
        }

        public int TotalTransaction(string totalTransaction)
        {
            if (totalTransaction == null || totalTransaction.Equals("null") || totalTransaction.Equals("")) return 0;

            return totalTransaction.Split(',').Count();
        }

        public string FindTransactionLast(string listTime)
        {
            try
            {
                if (listTime == null || listTime.Equals("null") || listTime.Equals("")) return "";
                int sub_day = 1000000;
                var time = "";
                string inputFormat = "dd/MM/yyyy hh:mm:ss tt";
                var list_time = listTime.Split(',');
                var now = DateTime.Now.ToString(inputFormat);
                DateTime timedate_now = DateTime.ParseExact(now, inputFormat, System.Globalization.CultureInfo.InvariantCulture);
                foreach (var item in list_time)
                {
                    var time_current = DateTime.ParseExact(item.TrimStart().Replace("SA", "AM").Replace("CH", "PM"), inputFormat, CultureInfo.InvariantCulture).ToString(inputFormat);
                    DateTime timecurrent = DateTime.ParseExact(time_current, inputFormat, System.Globalization.CultureInfo.InvariantCulture);
                    TimeSpan timeDifference = timedate_now - timecurrent;
                    int daysDifference = (int)timeDifference.TotalDays;

                    if (daysDifference < sub_day)
                    {
                        sub_day = daysDifference;
                        time = timecurrent.ToString(inputFormat);
                    }
                }
                return time;
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {

        }

        private void showWarningExtend()
        {
            RegisterUsagePackView registerUsagePackView = new RegisterUsagePackView();
            registerUsagePackView.searchTab = this;
            registerUsagePackView.Activate();
            registerUsagePackView.Show();
            opacityBackground.Visibility = Visibility.Visible;
            registerUsagePackView.Owner = Window.GetWindow(this);
        }

        private void txt_Search_KeyDown(object sender, KeyEventArgs e)
        {
            this.Dispatcher.Invoke(() =>
            {
                ic_country.ItemsSource = null;
                ic_product_status.ItemsSource = null;
                ic_size.ItemsSource = null;
                ic_price.ItemsSource = null;
                ic_domain.ItemsSource = null;
            }, System.Windows.Threading.DispatcherPriority.Render);
            if (txt_Search.Text == null || txt_Search.Text == "")
            {
                isCheckSearch = TypeListSearch.Default;
                txt_Search.Text = "";
                lv_info_company.ItemsSource = null;
                lv_item_product.ItemsSource = ListProductModel;
            }
            if (e.Key == Key.Enter)
            {
                var isNumeric = int.TryParse(txt_Search.Text, out int n);
                if (isNumeric)
                {
                    if (Global.InfoUsernameModel.license_type.Equals("0"))
                    {
                        countSearchModel.profile_id = Global.InfoUsernameModel.profile_id;
                        countSearchModel.count_search = "0";
                        List<CountSearchModel> count = HttpClientHelper<List<CountSearchModel>>.Post(Global.ApiUri, Global.API_Get_Count_Search_User, countSearchModel);
                        if (Int32.Parse(count[0].count_search) > Global.CountSearch)
                        {
                            count_Search = Int32.Parse(count[0].count_search);
                            ToastNotification.Instance.showWarningNotification(Application.Current.FindResource("ErrorSearch").ToString());
                            showWarningExtend();
                            return;
                        }
                        else
                        {
                            count_Search = 0;
                            var total = Int32.Parse(count[0].count_search) + 1;
                            countSearchModel.profile_id = Global.InfoUsernameModel.profile_id;
                            countSearchModel.count_search = total.ToString();

                            ResultHttp status = HttpClientHelper<ResultHttp>.Post(Global.ApiUri, Global.API_Count_Search_User, countSearchModel);


                            BusyIndicator.IsActive = true;
                            isCheckSearch = TypeListSearch.HSCode;

                            SearchHSCodeModel searchHSCodeModel = new SearchHSCodeModel()
                            {
                                hs_code = txt_Search.Text,
                            };
                            workerSearchCode.DoWork += async (o, ea) =>
                            {
                                ListSearchHSCode = HttpClientHelper<List<ProductModel>>.Post(Global.ApiUri, Global.APISearch_HSCode, searchHSCodeModel);

                            };
                            workerSearchCode.RunWorkerCompleted += (o, ea) =>
                            {
                                foreach (var item in ListSearchHSCode)
                                {
                                    item.so_nguoi_mua = TotalTransaction(item.don_vi_doi_tac).ToString();
                                    item.so_nguoi_ban = TotalTransaction(item.tax_code).ToString();
                                    item.so_giao_dich_thuc_hien = TotalTransaction(item.gia_tri).ToString();
                                    item.ngay_giao_dich_gan_nhat = FindTransactionLast(item.ngay_dk).ToString();
                                }
                                lv_item_product.ItemsSource = ListSearchHSCode;
                                lv_info_company.ItemsSource = null;
                                BusyIndicator.IsActive = false;
                            };
                            workerSearchCode.RunWorkerAsync();

                        }
                    }
                    else
                    {
                        BusyIndicator.IsActive = true;
                        isCheckSearch = TypeListSearch.HSCode;

                        SearchHSCodeModel searchHSCodeModel = new SearchHSCodeModel()
                        {
                            hs_code = txt_Search.Text,
                        };
                        workerSearchCode.DoWork += async (o, ea) =>
                        {
                            ListSearchHSCode = HttpClientHelper<List<ProductModel>>.Post(Global.ApiUri, Global.APISearch_HSCode, searchHSCodeModel);

                        };
                        workerSearchCode.RunWorkerCompleted += (o, ea) =>
                        {
                            foreach (var item in ListSearchHSCode)
                            {
                                item.so_nguoi_mua = TotalTransaction(item.don_vi_doi_tac).ToString();
                                item.so_nguoi_ban = TotalTransaction(item.tax_code).ToString();
                                item.so_giao_dich_thuc_hien = TotalTransaction(item.gia_tri).ToString();
                                item.ngay_giao_dich_gan_nhat = FindTransactionLast(item.ngay_dk).ToString();
                            }
                            lv_item_product.ItemsSource = ListSearchHSCode;
                            lv_info_company.ItemsSource = null;
                            BusyIndicator.IsActive = false;
                        };
                        workerSearchCode.RunWorkerAsync();
                    }
                }

                #region search text
                //if (!isNumeric)
                //{
                //    if (txt_Search.Text == null || txt_Search.Text == "")
                //    {
                //        isCheckAccount = "0";
                //        BusyIndicator.IsActive = true;
                //        isCheckSearch = TypeListSearch.Default;
                //        txt_Search.Text = "";
                //        filter_menu.Visibility = Visibility.Visible;
                //        filter_menu.Width = 0;
                //        workerLoadSearch.RunWorkerAsync();
                //        lv_info_company.ItemsSource = null;
                //    }
                //    else
                //    {
                //        isCheckSearch = TypeListSearch.Text;
                //        BusyIndicator.IsActive = true;
                //        isCheckAccount = "1";


                //        SearchProductDescription searchProductDescription = new SearchProductDescription()
                //        {
                //            product_description = txt_Search.Text,
                //        };
                //        workerSearchText.DoWork += async (o, ea) =>
                //        {
                //            ExtractProductInfoResult = HttpClientHelper<SearchExtractProductInfoResult>.Post(Global.ApiUri, Global.APIExtract_Product_info, searchProductDescription);

                //        };

                //        workerSearchText.RunWorkerCompleted += (o, ea) =>
                //        {

                //            tbl_size.Text = ExtractProductInfoResult.size;
                //            tbl_material.Text = ExtractProductInfoResult.material;
                //            filter_menu.Visibility = Visibility.Visible;
                //            filter_menu.Width = 300;

                //            SearchDimensionModel searchDimensionModel = new SearchDimensionModel();
                //            searchDimensionModel.productname = ExtractProductInfoResult.productname;
                //            if ("*".Contains(ExtractProductInfoResult.size))
                //            {
                //                var size = ExtractProductInfoResult.size.Split('*');
                //                if (Int32.Parse(size[0]) < Int32.Parse(size[1]))
                //                {
                //                    searchDimensionModel.length = ExtractProductInfoResult.size.Split('x')[1];
                //                    searchDimensionModel.width = ExtractProductInfoResult.size.Split('x')[0];
                //                }
                //                else if (Int32.Parse(size[0]) >= Int32.Parse(size[1]))
                //                {
                //                    searchDimensionModel.length = ExtractProductInfoResult.size.Split('x')[0];
                //                    searchDimensionModel.width = ExtractProductInfoResult.size.Split('x')[1];
                //                }
                //            }
                //            else if ("x".Contains(ExtractProductInfoResult.size.ToLower()))
                //            {
                //                var size = ExtractProductInfoResult.size.Split('x');
                //                if (Int32.Parse(size[0]) < Int32.Parse(size[1]))
                //                {
                //                    searchDimensionModel.length = ExtractProductInfoResult.size.Split('x')[1];
                //                    searchDimensionModel.width = ExtractProductInfoResult.size.Split('x')[0];
                //                }
                //                else if (Int32.Parse(size[0]) >= Int32.Parse(size[1]))
                //                {
                //                    searchDimensionModel.length = ExtractProductInfoResult.size.Split('x')[0];
                //                    searchDimensionModel.width = ExtractProductInfoResult.size.Split('x')[1];
                //                }
                //            }

                //            ListSearchDimension = HttpClientHelper<List<TransactionModel>>.Post(Global.ApiUri, Global.APISearch_Dimension, searchDimensionModel);
                //            lv_item_product.ItemsSource = ListSearchDimension;
                //            lv_info_company.ItemsSource = null;
                //            BusyIndicator.IsActive = false;
                //        };
                //        workerSearchText.RunWorkerAsync();

                //    }
                //}
                #endregion
            }
        }

        private void ClearFilter_Click(object sender, RoutedEventArgs e)
        {
            txt_Search.Text = "";
            this.Dispatcher.Invoke(() =>
            {
                ic_country.ItemsSource = null;
                ic_product_status.ItemsSource = null;
                ic_price.ItemsSource = null;
                ic_size.ItemsSource = null;
            }, System.Windows.Threading.DispatcherPriority.Render);
            workerLoadSearch.RunWorkerAsync();
        }

        public void ExtractData(List<ProductModel> productModels, int index)
        {

        }

        private void Country_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Product_Status_Click(object sender, RoutedEventArgs e)
        {
            //Button btn = (Button)sender;
            //ItemProductStatusClick = btn.DataContext as ProductStatusViewModel;
            //ListProductStatusViewModels.Remove(ItemProductStatusClick);
            //this.Dispatcher.Invoke(() =>
            //{
            //    ic_product_status.ItemsSource = null;
            //    tbl_count_status.Text = "(" + ListProductStatusViewModels.Count().ToString() + ")";
            //    ic_product_status.ItemsSource = ListProductStatusViewModels;
            //    btn_find.Visibility = Visibility.Visible;
            //}, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void Price_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            ItemPriceClick = btn.DataContext as DefautlViewModel;
            ListPriceViewModels.Remove(ItemPriceClick);
            this.Dispatcher.Invoke(() =>
            {
                ic_price.ItemsSource = null;
                ic_price.ItemsSource = ListPriceViewModels;
            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        public void viewDetail(ProductModel item)
        {
            ListMaterial.Clear();
            ListSize.Clear();
            ListPrice.Clear();
            ListStatus.Clear();
            ListTags.Clear();
            ListTech.Clear();
            ListImage.Clear();
            AddProductWindow addProductWindow = new AddProductWindow();
            addProductWindow.Owner = Window.GetWindow(this);
            addProductWindow.searchTab = this;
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
            opacityBackground.Visibility = Visibility.Visible;
        }

        private void Item_Product_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if ((count_Search > 0 || Int32.Parse(Global.InfoUsernameModel.count_search) >= 10) && Global.InfoUsernameModel.license_type.Equals("0"))
            {
                showWarningExtend();
            }
            else
            {
                this.Dispatcher.Invoke(() =>
                {
                   
                    BusyIndicator.IsActive = true;
                    btn_find.Visibility = Visibility.Collapsed;

                }, System.Windows.Threading.DispatcherPriority.Render);

                if (ContactCompanyList != null) ContactCompanyList.Clear();
                lv_info_company.ItemsSource = null;
                SearchProfileCompanyModel searchProfileCompanyModel = new SearchProfileCompanyModel();

                Grid btn = (Grid)sender;
                ItemProductClick = btn.DataContext as ProductModel;
                viewDetail(ItemProductClick);
                if (isCheckSearch == TypeListSearch.Default)
                {
                    searchProfileCompanyModel.tax_code = ItemProductClick.tax_code;
                    searchProfileCompanyModel.type = Global.InfoUsernameModel.type;
                    searchProfileCompanyModel.id = ItemProductClick.id.ToString();
                    searchProfileCompanyModel.paging = 1;
                    searchProfileCompanyModel.limit = 10;
                    LoadLineChartData(btn.DataContext as ProductModel);
                    mcChart.Visibility = Visibility.Visible;
                }
                else if (isCheckSearch == TypeListSearch.HSCode)
                {
                    searchProfileCompanyModel.tax_code = ItemProductClick.tax_code;
                    searchProfileCompanyModel.type = Global.InfoUsernameModel.type;
                    searchProfileCompanyModel.id = ItemProductClick.id.ToString();
                    searchProfileCompanyModel.paging = 1;
                    searchProfileCompanyModel.limit = 10;
                    LoadLineChartData(btn.DataContext as ProductModel);
                    mcChart.Visibility = Visibility.Visible;
                }

                countries.Clear();
                if (ItemProductClick.country != null)
                {
                    foreach (var country in ItemProductClick.country.Split(','))
                    {
                        countries.Add(new CountryViewModel(Global.DictionaryCountry[country.TrimStart().TrimEnd()], false));
                    }

                    this.Dispatcher.Invoke(() =>
                    {
                        tbl_count_country.Text = "(" + countries.Count().ToString() + ")";
                        ic_country.ItemsSource = null;
                        ic_country.ItemsSource = ListCountryViewModels;
                        ListCountryViewModels = countries;
                        ic_country.ItemsSource = ListCountryViewModels;
                    }, System.Windows.Threading.DispatcherPriority.Render);
                }

                domains.Clear();
                if (Global.InfoUsernameModel.interested_field != null && Global.InfoUsernameModel.interested_field != "")
                {
                    foreach (var field in Global.InfoUsernameModel.interested_field.Split(','))
                    {
                        domains.Add(new DomainViewModel(field));
                    }

                    this.Dispatcher.Invoke(() =>
                    {
                        tbl_count_interested.Text = "(" + domains.Count().ToString() + ")";
                        ic_domain.ItemsSource = null;
                        ic_domain.ItemsSource = ListDomainViewModels;
                        ListDomainViewModels = domains;
                        ic_domain.ItemsSource = ListDomainViewModels;
                    }, System.Windows.Threading.DispatcherPriority.Render);
                }

                productStatus.Clear();
                if (ItemProductClick.status != null)
                {
                    foreach (var status in ItemProductClick.status.Split(','))
                    {
                        productStatus.Add(new ProductStatusViewModel(status));
                    }

                    this.Dispatcher.Invoke(() =>
                    {
                        tbl_count_status.Text = "(" + productStatus.Count().ToString() + ")";
                        ic_product_status.ItemsSource = null;
                        ic_product_status.ItemsSource = ListProductStatusViewModels;
                        ListProductStatusViewModels = productStatus;
                        ic_product_status.ItemsSource = ListProductStatusViewModels;
                    }, System.Windows.Threading.DispatcherPriority.Render);
                }
                prices.Clear();
                if (ItemProductClick.price != null)
                {
                    var price = ItemProductClick.price.Split(',').ToList();
                    foreach (var i in price)
                    {
                        prices.Add(new DefautlViewModel(i));

                    }

                    this.Dispatcher.Invoke(() =>
                    {
                        ic_price.ItemsSource = null;
                        ic_price.ItemsSource = ListPriceViewModels;
                        ListPriceViewModels = prices;
                        ic_price.ItemsSource = ListPriceViewModels;

                    }, System.Windows.Threading.DispatcherPriority.Render);
                }
               

                sizes.Clear();
                if (ItemProductClick.size != null)
                {
                    var size = ItemProductClick.size.Split(',').ToList();
                    foreach (var i in size)
                    {
                        sizes.Add(new DefautlViewModel(i));
                    }

                    this.Dispatcher.Invoke(() =>
                    {

                        ic_size.ItemsSource = null;
                        ic_size.ItemsSource = ListSizeViewModels;
                        ListSizeViewModels = sizes;
                        ic_size.ItemsSource = ListSizeViewModels;

                    }, System.Windows.Threading.DispatcherPriority.Render);
                }

                technicals.Clear();
                if (ItemProductClick.technical_standards != null)
                {
                    var technical = ItemProductClick.technical_standards.Split(',').ToList();
                    foreach (var i in technical)
                    {
                        technicals.Add(new DefautlViewModel(i));
                    }

                    this.Dispatcher.Invoke(() =>
                    {
                        ic_technical.ItemsSource = null;
                        ic_technical.ItemsSource = ListTechnicalViewModels;
                        ListTechnicalViewModels = technicals;
                        ic_technical.ItemsSource = ListTechnicalViewModels;
                    }, System.Windows.Threading.DispatcherPriority.Render);
                }

                if (ItemProductClick.profile_id != null)
                {
                    this.Dispatcher.Invoke(() =>
                    {
                        BusyIndicator.IsActive = false;
                        lv_info_company.Visibility = Visibility.Hidden;
                        mcChart.Visibility = Visibility.Hidden;

                    }, System.Windows.Threading.DispatcherPriority.Render);
                    return;
                }
                try
                {
                    var a = HttpClientHelper<List<ContactCompanyModel>>.Post(Global.ApiUri, Global.API_Company_Contact, searchProfileCompanyModel);
                    ContactCompanyList = a;
                    foreach (var i in ContactCompanyList)
                    {
                        namePartnerModel.don_vi_doi_tac = i.ten_DN.TrimStart().TrimEnd();
                        if (Global.InfoUsernameModel.type.Equals("importer")) api_path = Global.API_Count_Transaction_Importer;
                        if (Global.InfoUsernameModel.type.Equals("exporter")) api_path = Global.API_Count_Transaction_Exporter;
                        var count_transaction_partner = HttpClientHelper<CountTransactionPartner>.Post(Global.ApiUri, api_path, namePartnerModel);
                        if (count_transaction_partner.last_trading_date != null)
                        {
                            i.ngay_giao_dich_gan_nhat = count_transaction_partner.last_trading_date.ToString();
                        }
                        if (count_transaction_partner.transaction != null)
                        {
                            i.so_giao_dich = count_transaction_partner.transaction.ToString();
                        }

                    }
                }
                catch (Exception ex)
                {
                    System.Threading.Thread.Sleep(1000);
                    var a = HttpClientHelper<List<ContactCompanyModel>>.Post(Global.ApiUri, Global.API_Company_Contact, searchProfileCompanyModel);
                    ContactCompanyList = a;
                    foreach (var i in ContactCompanyList)
                    {
                        namePartnerModel.don_vi_doi_tac = i.ten_DN.TrimStart().TrimEnd();
                        if (Global.InfoUsernameModel.type.Equals("importer")) api_path = Global.API_Count_Transaction_Importer;
                        if (Global.InfoUsernameModel.type.Equals("exporter")) api_path = Global.API_Count_Transaction_Exporter;
                        var count_transaction_partner = HttpClientHelper<CountTransactionPartner>.Post(Global.ApiUri, api_path, namePartnerModel);
                        if (count_transaction_partner.last_trading_date != null)
                        {
                            i.ngay_giao_dich_gan_nhat = count_transaction_partner.last_trading_date.ToString();
                        }
                        if (count_transaction_partner.transaction != null)
                        {
                            i.so_giao_dich = count_transaction_partner.transaction.ToString();
                        }
                    }
                    Log.LogError("BUG -> : ", $"{ex.Message} \n {ex.StackTrace}");
                }

                if (ContactCompanyList != null)
                {
                    lv_info_company.ItemsSource = ContactCompanyList;
                }
                this.Dispatcher.Invoke(() =>
                {
                    BusyIndicator.IsActive = false;
                    lv_info_company.Visibility = Visibility.Visible;
                }, System.Windows.Threading.DispatcherPriority.Render); 

            }

        }

        private void LoadLineChartData(ProductModel productModels)
        {
            if (productModels.khoi_luong == null || productModels.gia_tri == null || productModels.ngay_dk == null)
            {
                return;
            }
            weight1 = 0;
            weight2 = 0;
            weight3 = 0;
            weight4 = 0;
            weight5 = 0;
            weight6 = 0;
            weight7 = 0;
            weight8 = 0;
            weight9 = 0;
            weight10 = 0;
            weight11 = 0;
            weight12 = 0;
            price1 = 0;
            price2 = 0;
            price3 = 0;
            price4 = 0;
            price5 = 0;
            price6 = 0;
            price7 = 0;
            price8 = 0;
            price9 = 0;
            price10 = 0;
            price11 = 0;
            price12 = 0;
            keyValuePairsListweight.Clear();
            keyValuePairsListPrice.Clear();
            ((ColumnSeries)mcChart.Series[0]).ItemsSource = null;
            ((LineSeries)mcChart.Series[1]).ItemsSource = null;
            //workerSearchChart.DoWork += (o, ea) =>
            //{

            var khoi_luong = productModels.khoi_luong.Split(',').ToList();
            var gia_tri = productModels.gia_tri.Split(',').ToList();
            var ngay_dk = productModels.ngay_dk.Split(',').ToList();
            for (int i = 0; i < ngay_dk.Count(); i++)
            {
                var time_current = DateTime.ParseExact(ngay_dk[i].TrimStart().Replace("SA", "AM").Replace("CH", "PM"), inputFormat, CultureInfo.InvariantCulture).ToString(inputFormat);
                DateTime timecurrent = DateTime.ParseExact(time_current, inputFormat, System.Globalization.CultureInfo.InvariantCulture);
                if (timecurrent.Month == 1)
                {
                    weight1 += Convert.ToDouble(khoi_luong[i]);
                    price1 += Convert.ToDouble(gia_tri[i]);
                    date1 = timecurrent.Date.ToString("MM/yyyy");
                }
                if (timecurrent.Month == 2)
                {
                    weight2 += Convert.ToDouble(khoi_luong[i]);
                    price2 += Convert.ToDouble(gia_tri[i]);
                    date2 = timecurrent.Date.ToString("MM/yyyy");
                }
                if (timecurrent.Month == 3)
                {
                    date3 = timecurrent.Date.ToString("MM/yyyy");
                    price3 += Convert.ToDouble(gia_tri[i]);
                    weight3 += Convert.ToDouble(khoi_luong[i]);
                }
                if (timecurrent.Month == 4)
                {
                    date4 = timecurrent.Date.ToString("MM/yyyy");
                    price4 += Convert.ToDouble(gia_tri[i]);
                    weight4 += Convert.ToDouble(khoi_luong[i]);
                }
                if (timecurrent.Month == 5)
                {
                    price5 += Convert.ToDouble(gia_tri[i]);
                    date5 = timecurrent.Date.ToString("MM/yyyy");
                    weight5 += Convert.ToDouble(khoi_luong[i]);
                }
                if (timecurrent.Month == 6)
                {
                    date6 = timecurrent.Date.ToString("MM/yyyy");
                    price6 += Convert.ToDouble(gia_tri[i]);
                    weight6 += Convert.ToDouble(khoi_luong[i]);
                }
                if (timecurrent.Month == 7)
                {
                    date7 = timecurrent.Date.ToString("MM/yyyy");
                    price7 += Convert.ToDouble(gia_tri[i]);
                    weight7 += Convert.ToDouble(khoi_luong[i]);
                }
                if (timecurrent.Month == 8)
                {
                    price8 += Convert.ToDouble(gia_tri[i]);
                    date8 = timecurrent.Date.ToString("MM/yyyy");
                    weight8 += Convert.ToDouble(khoi_luong[i]);
                }
                if (timecurrent.Month == 9)
                {
                    date9 = timecurrent.Date.ToString("MM/yyyy");
                    price9 += Convert.ToDouble(gia_tri[i]);
                    weight9 += Convert.ToDouble(khoi_luong[i]);
                }
                if (timecurrent.Month == 10)
                {
                    price10 += Convert.ToDouble(gia_tri[i]);
                    date10 = timecurrent.Date.ToString("MM/yyyy");
                    weight10 += Convert.ToDouble(khoi_luong[i]);
                }
                if (timecurrent.Month == 11)
                {
                    date11 = timecurrent.Date.ToString("MM/yyyy");
                    price11 += Convert.ToDouble(gia_tri[i]);
                    weight11 += Convert.ToDouble(khoi_luong[i]);
                }
                if (timecurrent.Month == 12)
                {
                    date12 = timecurrent.Date.ToString("MM/yyyy");
                    weight12 += Convert.ToDouble(khoi_luong[i]);
                    price12 += Convert.ToDouble(gia_tri[i]);
                }

            }
            if (weight1 > 0) keyValuePairsListweight.Add(new KeyValuePair<string, double>(date1, weight1));
            if (weight2 > 0) keyValuePairsListweight.Add(new KeyValuePair<string, double>(date2, weight2));
            if (weight3 > 0) keyValuePairsListweight.Add(new KeyValuePair<string, double>(date3, weight3));
            if (weight4 > 0) keyValuePairsListweight.Add(new KeyValuePair<string, double>(date4, weight4));
            if (weight5 > 0) keyValuePairsListweight.Add(new KeyValuePair<string, double>(date5, weight5));
            if (weight6 > 0) keyValuePairsListweight.Add(new KeyValuePair<string, double>(date6, weight6));
            if (weight7 > 0) keyValuePairsListweight.Add(new KeyValuePair<string, double>(date7, weight7));
            if (weight8 > 0) keyValuePairsListweight.Add(new KeyValuePair<string, double>(date8, weight8));
            if (weight9 > 0) keyValuePairsListweight.Add(new KeyValuePair<string, double>(date9, weight9));
            if (weight10 > 0) keyValuePairsListweight.Add(new KeyValuePair<string, double>(date10, weight10));
            if (weight11 > 0) keyValuePairsListweight.Add(new KeyValuePair<string, double>(date11, weight11));
            if (weight12 > 0) keyValuePairsListweight.Add(new KeyValuePair<string, double>(date12, weight12));

            if (price1 > 0) keyValuePairsListPrice.Add(new KeyValuePair<string, double>(date1, price1));
            if (price2 > 0) keyValuePairsListPrice.Add(new KeyValuePair<string, double>(date2, price2));
            if (price3 > 0) keyValuePairsListPrice.Add(new KeyValuePair<string, double>(date3, price3));
            if (price4 > 0) keyValuePairsListPrice.Add(new KeyValuePair<string, double>(date4, price4));
            if (price5 > 0) keyValuePairsListPrice.Add(new KeyValuePair<string, double>(date5, price5));
            if (price6 > 0) keyValuePairsListPrice.Add(new KeyValuePair<string, double>(date6, price6));
            if (price7 > 0) keyValuePairsListPrice.Add(new KeyValuePair<string, double>(date7, price7));
            if (price8 > 0) keyValuePairsListPrice.Add(new KeyValuePair<string, double>(date8, price8));
            if (price9 > 0) keyValuePairsListPrice.Add(new KeyValuePair<string, double>(date9, price9));
            if (price10 > 0) keyValuePairsListPrice.Add(new KeyValuePair<string, double>(date10, price10));
            if (price11 > 0) keyValuePairsListPrice.Add(new KeyValuePair<string, double>(date11, price11));
            if (price12 > 0) keyValuePairsListPrice.Add(new KeyValuePair<string, double>(date12, price12));

            ((ColumnSeries)mcChart.Series[0]).ItemsSource = keyValuePairsListweight;
            ((LineSeries)mcChart.Series[1]).ItemsSource = keyValuePairsListPrice;
            //};
            //workerSearchChart.RunWorkerCompleted += (o, ea) =>
            //{

            //};
            //workerSearchChart.RunWorkerAsync();
        }

        private void Save_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if ((count_Search > 0 || Int32.Parse(Global.InfoUsernameModel.count_search) >= 10) && Global.InfoUsernameModel.license_type.Equals("0"))
            {
                showWarningExtend();
            }
            else
            {
                Image btn = (Image)sender;
                ItemLikeProductClick = btn.DataContext as ProductModel;
                SaveProductModel saveProductModel = new SaveProductModel();
                saveProductModel.profile_id = Global.InfoUsernameModel.profile_id;
                saveProductModel.product_id = ItemLikeProductClick.id.ToString();

                if (!product_tmp.Contains(ItemLikeProductClick))
                {
                    product_tmp.Add(ItemLikeProductClick);
                    SaveProductResult result1 = HttpClientHelper<SaveProductResult>.Post(Global.ApiUri, Global.API_Save_Product, saveProductModel);
                    if (result1.code.Equals("200"))
                    {
                        ToastNotification.Instance.showSuccessNotification(Application.Current.FindResource("LikeSucess").ToString());
                        BitmapImage logo = new BitmapImage();
                        logo.BeginInit();
                        logo.UriSource = new Uri("pack://application:,,,/Images/heart-circle.png");
                        logo.EndInit();
                        btn.Source = logo;
                    }
                    else
                    {
                        ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("UnLikeSucess").ToString());
                    }
                }
                else
                {
                    product_tmp.Remove(ItemLikeProductClick);
                    SaveProductResult result2 = HttpClientHelper<SaveProductResult>.Post(Global.ApiUri, Global.API_UnSave_Product, saveProductModel);
                    if (result2.code.Equals("200"))
                    {
                        ToastNotification.Instance.showSuccessNotification(Application.Current.FindResource("DelLikeSucess").ToString());
                        BitmapImage logo = new BitmapImage();
                        logo.BeginInit();
                        logo.UriSource = new Uri("pack://application:,,,/Images/heartcircle.png");
                        logo.EndInit();
                        btn.Source = logo;
                    }
                    else
                    {
                        ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("UnDelLikeSucess").ToString());
                    }
                }

            }

        }

        private void Item_Company_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if ((count_Search > 0 || Int32.Parse(Global.InfoUsernameModel.count_search) >= 10) && Global.InfoUsernameModel.license_type.Equals("0"))
            {
                showWarningExtend();
            }
            else
            {
                Button btn = (Button)sender;
                ItemContactClick = btn.DataContext as ContactCompanyModel;
                DetailContactWindow detailContactWindow = new DetailContactWindow();
                detailContactWindow.SearchTab = this;
                if (detailContactWindow.SearchTab != null)
                {

                    if (isCheckSearch == TypeListSearch.Default)
                    {
                        username = ItemContactClick.nguoi_dai_dien;
                        phone = ItemContactClick.dien_thoai;
                        linkedin = ItemContactClick.linkedin;
                        website = ItemContactClick.website;
                    }
                    else if (isCheckSearch == TypeListSearch.HSCode)
                    {
                        username = ItemContactClick.nguoi_dai_dien;
                        phone = ItemContactClick.dien_thoai;
                        linkedin = ItemContactClick.linkedin;
                        website = ItemContactClick.website;
                    }
                    //else if (isCheckSearch == TypeListSearch.Text)
                    //{
                    //    username = ContactCompanyList[index].nguoi_dai_dien;
                    //    phone = ContactCompanyList[index].sdt_khac;
                    //}

                }

                detailContactWindow.Owner = Window.GetWindow(this);
                detailContactWindow.workerLoadSearch.RunWorkerAsync();
                opacityBackground.Visibility = Visibility.Visible;
                detailContactWindow.ShowDialog();
            }
        }

        private void Field_Click(object sender, RoutedEventArgs e)
        {

            //Button btn = (Button)sender;
            //ItemDomainClick = btn.DataContext as DomainViewModel;
            //ListDomainViewModels.Remove(ItemDomainClick);
            //this.Dispatcher.Invoke(() =>
            //{
            //    ic_domain.ItemsSource = null;
            //    ic_domain.ItemsSource = ListDomainViewModels;
            //    btn_find.Visibility = Visibility.Visible;
            //    tbl_count_interested.Text = "(" + ListDomainViewModels.Count().ToString() + ")";
            //}, System.Windows.Threading.DispatcherPriority.Render);

        }

        private void Find_Click(object sender, RoutedEventArgs e)
        {
            BusyIndicator.IsActive = true;
            ListProductModel.Clear();
            List<ProductModel> ListProduct = new List<ProductModel>();
            SearchFilterModel searchFilterModel = new SearchFilterModel();
            if (ListCountryViewModels != null && ListCountryViewModels.Count() > 0)
            {
                foreach (var item in ListCountryViewModels)
                {
                    string key = Global.DictionaryCountry.FirstOrDefault(x => x.Value == item.Name).Key;

                    searchFilterModel.country += key.ToString() + ",";
                }
            }
            else
            {
                searchFilterModel.country = "";
            }
            if (ListProductStatusViewModels != null && ListProductStatusViewModels.Count() > 0)
            {
                foreach (var item in ListProductStatusViewModels)
                {
                    searchFilterModel.status += item.Name.ToString() + ",";
                }
            }
            else
            {
                searchFilterModel.status = "";
            }
            if (ListDomainViewModels != null && ListDomainViewModels.Count() > 0)
            {
                foreach (var item in ListDomainViewModels)
                {
                    searchFilterModel.interested_field = item.Name.ToString();
                    List<ProductModel> a = HttpClientHelper<List<ProductModel>>.Post(Global.ApiUri, Global.API_Search_Filter, searchFilterModel);
                    foreach (var i in a)
                    {
                        ListProduct.Add(i);
                    }
                }
            }
            else
            {
                if (Global.InfoUsernameModel.interested_field != null && Global.InfoUsernameModel.interested_field.Count() > 0)
                {
                    foreach (var item in Global.InfoUsernameModel.interested_field.Split(','))
                    {
                        searchFilterModel.interested_field = item.ToString();
                        List<ProductModel> a = HttpClientHelper<List<ProductModel>>.Post(Global.ApiUri, Global.API_Search_Filter, searchFilterModel);
                        foreach (var i in a)
                        {
                            ListProduct.Add(i);
                        }
                    }
                }
                else
                {
                    searchFilterModel.interested_field = "";
                    ListProductModel = HttpClientHelper<List<ProductModel>>.Post(Global.ApiUri, Global.API_Search_Filter, searchFilterModel);
                }
            }

            if (ListProduct != null && ListProduct.Count() > 0)
            {
                ListProductModel = ListProduct;

            }
            this.Dispatcher.Invoke(() =>
            {
                BusyIndicator.IsActive = false;
                lv_item_product.ItemsSource = null;
                lv_item_product.ItemsSource = ListProductModel;
                lv_info_company.Visibility = Visibility.Collapsed;
                mcChart.Visibility = Visibility.Collapsed;
                foreach (var item in ListProductModel)
                {
                    item.so_nguoi_mua = TotalTransaction(item.don_vi_doi_tac).ToString();
                    item.so_nguoi_ban = TotalTransaction(item.tax_code).ToString();
                    item.so_giao_dich_thuc_hien = TotalTransaction(item.gia_tri).ToString();
                    item.ngay_giao_dich_gan_nhat = FindTransactionLast(item.ngay_dk).ToString();

                }
            }, System.Windows.Threading.DispatcherPriority.Render);

        }

        private void Country_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            PopCountryView popCountryView = new PopCountryView();
            popCountryView.ic_country.ItemsSource = ListCountryViewModels;
            if (ListCountryViewModels != null) popCountryView.tbl_count_country.Text = "(" + ListCountryViewModels.Count().ToString() + ")";
            popCountryView.searchTab = this;
            popCountryView.Show();
            popCountryView.Owner = Window.GetWindow(this);
            opacityBackground.Visibility = Visibility.Visible;
        }

        private void Interested_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            PopInterestedFieldView popInterestedFieldView = new PopInterestedFieldView();
            popInterestedFieldView.ic_interested_fiel.ItemsSource = ListDomainViewModels;
            if (ListDomainViewModels != null) popInterestedFieldView.tbl_count_interested.Text = "(" + ListDomainViewModels.Count().ToString() + ")";
            popInterestedFieldView.searchTab = this;
            popInterestedFieldView.Show();
            popInterestedFieldView.Owner = Window.GetWindow(this);
            opacityBackground.Visibility = Visibility.Visible;
        }

        private void Status_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            PopStatusProductView popStatusProductView = new PopStatusProductView();
            popStatusProductView.ic_status.ItemsSource = ListProductStatusViewModels;
            if (ListProductStatusViewModels != null) popStatusProductView.tbl_count_status.Text = "(" + ListProductStatusViewModels.Count().ToString() + ")";
            popStatusProductView.searchTab = this;
            popStatusProductView.Show();
            popStatusProductView.Owner = Window.GetWindow(this);
            opacityBackground.Visibility = Visibility.Visible;
        }

        private void Add_Product_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            AddProductWindow addProductWindow = new AddProductWindow();
            addProductWindow.searchTab = this;
            addProductWindow.Owner = Window.GetWindow(this);
            addProductWindow.Show();
            opacityBackground.Visibility = Visibility.Visible;
        }

        private void Size_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            ItemSizeClick = btn.DataContext as DefautlViewModel;
            ListSizeViewModels.Remove(ItemSizeClick);
            this.Dispatcher.Invoke(() =>
            {
                ic_size.ItemsSource = null;
                ic_size.ItemsSource = ListSizeViewModels;
            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void Technical_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
