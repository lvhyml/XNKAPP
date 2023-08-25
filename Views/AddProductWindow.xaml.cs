using ControlzEx.Standard;
using MahApps.Metro.Controls;
using MaterialDesignThemes.Wpf;
using Microsoft.Win32;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Reflection.Emit;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using System.Xml.Linq;
using XNKApp.Control.ViewModels;
using XNKApp.Models;
using XNKApp.Models.ApiModels;
using XNKApp.UserControls;
using XNKApp.Utils;
using XNKApp.ViewModels;
using XNKApp.ViewModels.Commands;
using Image = System.Windows.Controls.Image;
using Path = System.IO.Path;

namespace XNKApp.Views
{
    /// <summary>
    /// Interaction logic for AddProductWindow.xaml
    /// </summary>
    /// 

    public class ImageModel
    {
        public string Source { get; set; }
        public ImageModel(string source)
        {
            Source = source;
        }
    }

    public partial class AddProductWindow : MetroWindow
    {
        public List<ImageModel> imageModel = new List<ImageModel>();
        public List<DefaultModel> ListMaterial { get; set; }
        public List<DefaultModel> ListSize { get; set; }
        public List<DefaultModel> ListPrice { get; set; }
        public List<DefaultModel> ListStatus { get; set; }
        public List<DefaultModel> ListTags { get; set; }
        public List<DefaultModel> ListTech { get; set; }
        public SearchTab searchTab { get; set; }
        public ProductTab productTab { get; set; }
        public string product_name { set; get; }
        public string product_description { set; get; }
        public string product_hscode { set; get; }
        public List<string> image_files = new List<string>();
        public ProductModel productModel = new ProductModel();

        public AddProductWindow()
        {
            InitializeComponent();
            imageModel.Add(new ImageModel(AppDomain.CurrentDomain.BaseDirectory + "Images\\product_image_default.png"));
            imageModel.Add(new ImageModel(AppDomain.CurrentDomain.BaseDirectory + "Images\\product_image_default.png"));
            imageModel.Add(new ImageModel(AppDomain.CurrentDomain.BaseDirectory + "Images\\product_image_default.png"));
            imageModel.Add(new ImageModel(AppDomain.CurrentDomain.BaseDirectory + "Images\\product_image_default.png"));
            imageModel.Add(new ImageModel(AppDomain.CurrentDomain.BaseDirectory + "Images\\product_image_default.png"));

            this.Dispatcher.Invoke(() =>
            {
                ic_image_product.ItemsSource = imageModel;
            }, System.Windows.Threading.DispatcherPriority.Render);
            //test();

        }

        private void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Global.Printblock_Screen_Capture(this);
        }

        static string ConvertListToString(List<DefaultModel> input)
        {
            var str = JsonConvert.SerializeObject(input, Formatting.Indented).Replace("\r\n", "")
                    .Replace("\"", "").Replace("Name", "").Replace(":", "").Replace("[", "").Replace("{", "").Replace("]", "").Replace("}", "");
            return string.Join(" ", str.Split(default(string[]), StringSplitOptions.RemoveEmptyEntries));
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (product_name == null || product_name == "")
            {
                ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("CheckInput").ToString());
                return;
            }
            else productModel.name = product_name;
            if (product_description == null || product_description == "")
            {
                ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("CheckInput").ToString());
                return;
            }
            else productModel.description = product_description;
            if (product_hscode == null || product_hscode == "")
            {
                ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("CheckInput").ToString());
                return;
            }
            else productModel.hscode = product_hscode;

            if (ListTags != null && ListTags.Count() > 0)
            {
                productModel.tags = ConvertListToString(ListTags);
            }
            else productModel.tags = "";

            if (ListMaterial != null && ListMaterial.Count() > 0)
            {
                productModel.material = ConvertListToString(ListMaterial);
            }
            else productModel.material = "";

            if (ListSize != null && ListSize.Count() > 0)
            {
                productModel.size = ConvertListToString(ListSize);
            }
            else productModel.size = "";

            if (ListPrice != null && ListPrice.Count() > 0)
            {
                productModel.price = ConvertListToString(ListPrice);
            }
            else productModel.price = "";

            if (ListStatus != null && ListStatus.Count() > 0)
            {
                productModel.status = ConvertListToString(ListStatus);
            }
            else productModel.status = "";
            if (ListTech != null && ListTech.Count() > 0)
            {
                productModel.technical_standards = ConvertListToString(ListTech);
            }
            else productModel.technical_standards = "";

            productModel.profile_id = Global.InfoUsernameModel.profile_id;
            productModel.tax_code = Global.InfoUsernameModel.tax;
            productModel.country = Global.InfoUsernameModel.country;
            productModel.length = "";
            productModel.width = "";
            productModel.height = "";
            productModel.khoi_luong = "";
            productModel.gia_tri = "";
            productModel.ngay_dk = "";
            productModel.don_vi_doi_tac = "";
            productModel.gia_sp = "";
            try
            {
                var joinedString_image_url = "";
                List<string> stringsToJoin = new List<string>();
                MultipartFormDataContent formData = new MultipartFormDataContent();
                formData.Add(new StringContent(productModel.hscode), "hscode");
                formData.Add(new StringContent(productModel.name), "name");
                formData.Add(new StringContent(productModel.tax_code), "tax_code");
                formData.Add(new StringContent(productModel.country), "country");
                //formData.Add(new StringContent(null), "length");
                //formData.Add(new StringContent(null), "width");
                //formData.Add(new StringContent(null), "height");
                formData.Add(new StringContent(productModel.status), "status");
                //formData.Add(new StringContent(null), "khoi_luong");
                //formData.Add(new StringContent(null), "gia_tri");
                //formData.Add(new StringContent(null), "ngay_dk");
                //formData.Add(new StringContent(null), "don_vi_doi_tac");
                //formData.Add(new StringContent(null), "gia_sp");
                if (image_files == null || image_files.Count() == 0)
                {
                    ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("CheckInput").ToString());
                    return;
                }
                else
                {
                    foreach (string filePath in image_files)
                    {

                        if (filePath.Contains("http://45.118.146.36:7002/images"))
                        {
                            stringsToJoin.Add(filePath);
                            continue;
                        }
                        if (filePath.Contains("product_image_default.png"))
                        {
                            continue;
                        }
                        byte[] imageBytes = File.ReadAllBytes(filePath);
                        ByteArrayContent imageContent = new ByteArrayContent(imageBytes);
                        string extension = Path.GetExtension(filePath).ToLower();
                        string contentType;
                        switch (extension)
                        {
                            case ".jpg":
                            case ".jpeg":
                                contentType = "image/jpeg";
                                break;
                            case ".png":
                                contentType = "image/png";
                                break;
                            default:
                                contentType = "application/octet-stream";
                                break;
                        }
                        imageContent.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
                        formData.Add(imageContent, "images", Path.GetFileName(filePath));
                    }
                }
                formData.Add(new StringContent(productModel.technical_standards), "technical_standards");
                formData.Add(new StringContent(productModel.tags), "tags");
                formData.Add(new StringContent(productModel.description), "description");
                formData.Add(new StringContent(productModel.material), "material");
                formData.Add(new StringContent(productModel.profile_id), "profile_id");
                formData.Add(new StringContent(productModel.price), "price");
                formData.Add(new StringContent(productModel.size), "size");

                var result = HttpClientHelper<ResultHttp>.Post(Global.ApiUri, Global.API_Add_Product, formData);
                if (result.code.Equals("200"))
                {
                    ToastNotification.Instance.showSuccessNotification(Application.Current.FindResource("AddSucess").ToString());
                }
                else
                {
                    ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("NotAddSucess").ToString());
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            this.Dispatcher.Invoke(() =>
            {
                searchTab.opacityBackground.Visibility = Visibility.Collapsed;
                if (productTab != null) productTab.opacityBackground.Visibility = Visibility.Collapsed;
                this.Close();
                RefreshTree();

            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        public void RefreshTree()
        {
            this.Dispatcher.Invoke(() =>
            {
                if (Global.InfoUsernameModel.active.Equals("1"))
                {
                    searchTab.BusyIndicator.IsActive = true;
                    searchTab.search_not_actived.Visibility = Visibility.Collapsed;
                    searchTab.search_actived.Visibility = Visibility.Visible;
                    searchTab.txt_Search.Text = "";
                    searchTab.ic_country.ItemsSource = null;
                    searchTab.ic_size.ItemsSource = null;
                    searchTab.ic_price.ItemsSource = null;
                    searchTab.ic_product_status.ItemsSource = null;
                    searchTab.lv_item_product.ItemsSource = null;
                    searchTab.domains.Clear();
                    searchTab.mcChart.Visibility = Visibility.Collapsed;
                    searchTab.lv_info_company.Visibility = Visibility.Collapsed;
                    searchTab.tbl_count_country.Text = "";
                    searchTab.tbl_count_interested.Text = "";
                    searchTab.tbl_count_status.Text = "";
                    searchTab.workerLoadSearch.RunWorkerAsync();
                    if (productTab != null) productTab.workerLoadProductSearch.RunWorkerAsync();
                }
                else
                {
                    searchTab.search_actived.Visibility = Visibility.Collapsed;
                    searchTab.search_not_actived.Visibility = Visibility.Visible;
                }
            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void tbx_product_name_TextChanged(object sender, TextChangedEventArgs e)
        {
            product_name = this.tbx_product_name.Text;
        }

        private void tbx_product_description_TextChanged(object sender, TextChangedEventArgs e)
        {
            product_description = this.tbx_product_description.Text;
        }

        private void Add_Image_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            Image btn = (Image)sender;
            ImageModel item = btn.DataContext as ImageModel;

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png; *.gif)|*.jpg; *.jpeg; *.png; *.gif|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == true)
            {
                item.Source = openFileDialog.FileName;
                image_files.Add(openFileDialog.FileName);
            }
            this.Dispatcher.Invoke(() =>
            {
                ic_image_product.ItemsSource = null;
                ic_image_product.ItemsSource = imageModel;
            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void CloseImageButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            searchTab.opacityBackground.Visibility = Visibility.Collapsed;
            if (productTab != null) productTab.opacityBackground.Visibility = Visibility.Collapsed;

        }

        private void Add_Tags_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            AddTagsWindow addTagsWindow = new AddTagsWindow();
            addTagsWindow.addProductWindow = this;
            addTagsWindow.ListUserTag = ListTags;
            this.Dispatcher.Invoke(() =>
            {
                addTagsWindow.ic_tags_user_add.ItemsSource = null;
                addTagsWindow.ic_tags_user_add.ItemsSource = addTagsWindow.ListUserTag;
                addTagsWindow.tb_add_new_tag.Text = null;
            }, System.Windows.Threading.DispatcherPriority.Render);
            addTagsWindow.Owner = Window.GetWindow(this);
            opacityBackground.Visibility = Visibility.Visible;
            addTagsWindow.ShowDialog();
        }

        private void Add_Properties_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            AddPropertiesWindow addPropertiesWindow = new AddPropertiesWindow();
            addPropertiesWindow.addProductWindow = this;
            addPropertiesWindow.ListMaterial = ListMaterial;
            addPropertiesWindow.ListSize = ListSize;
            addPropertiesWindow.ListPrice = ListPrice;
            addPropertiesWindow.ListStatus = ListStatus;
            this.Dispatcher.Invoke(() =>
            {
                addPropertiesWindow.ic_material_add.ItemsSource = null;
                addPropertiesWindow.ic_material_add.ItemsSource = addPropertiesWindow.ListMaterial;
                addPropertiesWindow.ic_size_add.ItemsSource = null;
                addPropertiesWindow.ic_size_add.ItemsSource = addPropertiesWindow.ListSize;
                addPropertiesWindow.ic_price_add.ItemsSource = null;
                addPropertiesWindow.ic_price_add.ItemsSource = addPropertiesWindow.ListPrice;
                addPropertiesWindow.ic_status_add.ItemsSource = null;
                addPropertiesWindow.ic_status_add.ItemsSource = addPropertiesWindow.ListStatus;
            }, System.Windows.Threading.DispatcherPriority.Render);
            addPropertiesWindow.Owner = Window.GetWindow(this);
            opacityBackground.Visibility = Visibility.Visible;
            addPropertiesWindow.Show();
        }

        private void Add_TechnicalStandards_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            AddTechnicalStandardWindow addTechnicalStandardWindow = new AddTechnicalStandardWindow();
            addTechnicalStandardWindow.addProductWindow = this;
            addTechnicalStandardWindow.ListUserTech = ListTech;
            this.Dispatcher.Invoke(() =>
            {
                addTechnicalStandardWindow.ic_tech_user_add.ItemsSource = null;
                addTechnicalStandardWindow.ic_tech_user_add.ItemsSource = addTechnicalStandardWindow.ListUserTech;
            }, System.Windows.Threading.DispatcherPriority.Render);
            addTechnicalStandardWindow.Owner = Window.GetWindow(this);
            opacityBackground.Visibility = Visibility.Visible;
            addTechnicalStandardWindow.Show();
        }

        private void tbx_product_hscode_TextChanged(object sender, TextChangedEventArgs e)
        {
            product_hscode = this.tbx_product_hscode.Text;
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (product_name == null || product_name == "")
            {
                ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("CheckInput").ToString());
                return;
            }
            else productModel.name = product_name;
            if (product_description == null || product_description == "")
            {
                ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("CheckInput").ToString());
                return;
            }
            else productModel.description = product_description;
            if (product_hscode == null || product_hscode == "")
            {
                ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("CheckInput").ToString());
                return;
            }
            else productModel.hscode = product_hscode;

            if (ListTags != null && ListTags.Count() > 0)
            {
                productModel.tags = ConvertListToString(ListTags);
            }
            else productModel.tags = "";

            if (ListMaterial != null && ListMaterial.Count() > 0)
            {
                productModel.material = ConvertListToString(ListMaterial);
            }
            else productModel.material = "";

            if (ListSize != null && ListSize.Count() > 0)
            {
                productModel.size = ConvertListToString(ListSize);
            }
            else productModel.size = "";

            if (ListPrice != null && ListPrice.Count() > 0)
            {
                productModel.price = ConvertListToString(ListPrice);
            }
            else productModel.price = "";

            if (ListStatus != null && ListStatus.Count() > 0)
            {
                productModel.status = ConvertListToString(ListStatus);
            }
            else productModel.status = "";
            if (ListTech != null && ListTech.Count() > 0)
            {
                productModel.technical_standards = ConvertListToString(ListTech);
            }
            else productModel.technical_standards = "";

            productModel.profile_id = Global.InfoUsernameModel.profile_id;
            try
            {
                var joinedString_image_url = "";
                List<string> stringsToJoin = new List<string>();
                MultipartFormDataContent formData = new MultipartFormDataContent();
                formData.Add(new StringContent(productModel.hscode), "hscode");
                formData.Add(new StringContent(productModel.name), "name");
                formData.Add(new StringContent(productModel.status), "status");
                if (image_files == null || image_files.Count() == 0)
                {
                    ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("CheckInput").ToString());
                    return;
                }
                else
                {
                    foreach (string filePath in image_files)
                    {
                        if (filePath.Contains("http://45.118.146.36:7002/images"))
                        {
                            stringsToJoin.Add(filePath);
                            continue;
                        }
                        if(filePath.Contains("product_image_default.png"))
                        {
                            continue;
                        }
                        byte[] imageBytes = File.ReadAllBytes(filePath);
                        ByteArrayContent imageContent = new ByteArrayContent(imageBytes);
                        string extension = Path.GetExtension(filePath).ToLower();
                        string contentType;
                        switch (extension)
                        {
                            case ".jpg":
                            case ".jpeg":
                                contentType = "image/jpeg";
                                break;
                            case ".png":
                                contentType = "image/png";
                                break;
                            default:
                                contentType = "application/octet-stream";
                                break;
                        }
                        imageContent.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
                        formData.Add(imageContent, "images", Path.GetFileName(filePath));
                    }
                }
                joinedString_image_url = string.Join(",", stringsToJoin);
                formData.Add(new StringContent(joinedString_image_url), "image_url");
                formData.Add(new StringContent(productModel.technical_standards), "technical_standards");
                formData.Add(new StringContent(productModel.tags), "tags");
                formData.Add(new StringContent(productModel.description), "description");
                formData.Add(new StringContent(productModel.material), "material");
                formData.Add(new StringContent(productModel.profile_id), "profile_id");
                formData.Add(new StringContent(productModel.price), "price");
                formData.Add(new StringContent(productModel.size), "size");
                formData.Add(new StringContent(productModel.id.ToString()), "product_id");


                var result = HttpClientHelper<ResultHttp>.Post(Global.ApiUri, Global.API_Update_Product, formData);
                if (result.code.Equals("200"))
                {
                    ToastNotification.Instance.showSuccessNotification(Application.Current.FindResource("AddSucess").ToString());
                }
                else
                {
                    ToastNotification.Instance.showErrorNotification(Application.Current.FindResource("NotAddSucess").ToString());
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            this.Dispatcher.Invoke(() =>
            {
                searchTab.opacityBackground.Visibility = Visibility.Collapsed;
                if (productTab != null) productTab.opacityBackground.Visibility = Visibility.Collapsed;
                this.Close();
                RefreshTree();

            }, System.Windows.Threading.DispatcherPriority.Render);
        }
    }
}
