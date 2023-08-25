using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Interop;
using System.Windows;
using XNKApp.Control.ViewModels;
using XNKApp.Models;
using XNKApp.Models.ApiModels;
using XNKApp.UserControls;
using System.Windows.Controls;

namespace XNKApp.Utils
{
    public class Global
    {

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern uint SetWindowDisplayAffinity(IntPtr hwnd, uint dwAffinity);
        const uint WDA_MONITOR = 1;

        public static void Printblock_Screen_Capture(Window window)
        {
            //var _curWindHandle = new WindowInteropHelper(window).Handle;
            //SetWindowDisplayAffinity(_curWindHandle, WDA_MONITOR);
        }

        //public static Uri ApiUri = new Uri("http://103.237.144.86:7001/");
        public static Uri ApiUri = new Uri("http://45.118.146.36:7002/");
        // public static Uri ApiUriTest = new Uri("http://103.237.144.86:7002/");
        public static string APILogin = "/api/login_app";
        public static string APIInfoUsername = "/api/info_user";
        public static string APIRegister = "/api/register";
        public static string APIChangePassword = "/api/change_password";
        public static string APIEditProfile = "/api/edit_user_info";
        public static string APIExtract_Product_info = "/api/extract_product_info";
        public static string APISearch_HSCode = "/api/search_hscode";
        public static string APIGet_All_Product = "/api/get_all_product";
        public static string APISearch_Dimension = "/api/search_dimension";
        public static string APISearch_Profile = "/api/search_profile_id";
        public static string APILinkedin_Company_AutoSearch = "/linkedin/get_company/";
        public static string APIGoogle_Company_AutoSearch = "/google/get_comapy/";
        public static string API_Company_Contact = "/api/profile_contacts";
        public static string API_Save_Product = "/api/user_save_product";
        public static string API_UnSave_Product = "/api/user_unsave_product";
        public static string API_List_Account = "/api/list_account";
        public static string API_Active_User = "/api/actived_user";
        public static string API_All_Product_User_Like = "/api/get_all_product_user_like";
        public static string API_Count_Search_User = "/api/count_search_user";
        public static string API_Get_Count_Search_User = "/api/get_count_search_user";
        public static string API_Search_Field = "/api/search_field";
        public static string API_Search_Filter = "/api/search_filter";
        public static string API_Get_Id_Product_User_Like = "/api/get_product_user_like";
        public static string API_Count_Transaction_Exporter = "/api/exporter_transaction_info";
        public static string API_Count_Transaction_Importer = "/api/importer_transaction_info";
        public static string API_Add_Product = "/api/add_product";
        public static string API_Get_Add_Product = "/api/get_all_product_add";
        public static string API_Delete_Product = "/api/delete_products_add";
        public static string API_Edit_Product = "/api/edit_products_add";
        public static string API_Update_Product = "/api/update_add_product";


        public static int CountSearch = 10;
        // public static string Owner = "0";
        //public static string Active = "0";

        public static string Language { get; set; }
        public static LoginResult LoginResult { get; set; }
        public static InfoUsernameModel InfoUsernameModel { get; set; }
        public static List<ListAccountResult> ListAccount { get; set; }
        public static List<ProductModel> ListProductLike { get; set; }
        public static RegisterResult RegisterResult { get; set; }
        public static ChangePasswordResult ChangePasswordResult { get; set; }
        public static List<TransactionModel> ListTransactionModel { get; set; }
        public static List<ProductModel> ListProductModel { get; set; }
        public static List<IdProductLikeModel> ListProductUserLikeModel { get; set; }

        public static GetApiAllProductModel DataAllProductModel { get; set; }


        public static string GetMacAddress()
        {
            var macAddress =
                      (
                          from nic in NetworkInterface.GetAllNetworkInterfaces()
                          where nic.OperationalStatus == OperationalStatus.Up
                          select nic.GetPhysicalAddress().ToString()
                      ).FirstOrDefault();
            return macAddress;
        }

        public static bool CheckTextIsNumber(string text)
        {
            return int.TryParse(text, out int n);

        }

        public static Dictionary<string, string> DictionaryCountry = new Dictionary<string, string>();
    }
}
