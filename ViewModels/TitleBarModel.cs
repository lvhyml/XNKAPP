using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Xml.Serialization;
using XNKApp.Business;
using XNKApp.Models;
using XNKApp.UserControls;
using XNKApp.Utils;
using XNKApp.ViewModels.Commands;
using XNKApp.Views;
using TypeTab = XNKApp.UserControls.TypeTab;

namespace XNKApp.ViewModels
{
    public class TitleBarModel : BaseViewModel
    {
        public ICommand DropBox_Language_Changed { get; set; }
        public ICommand Btn_Profile { get; set; }
        public ICommand Btn_ChangePassword { get; set; }
        public ICommand Btn_Logout { get; set; }
        public LoginBusiness loginBusiness = new LoginBusiness();

        public MainWindow MainViewWindow { get; set; }
        public TitleBar TitleBar { get; set; }

        private string _Language = Global.Language;
        private string _Username = Global.InfoUsernameModel.username;

        public string Username
        {
            get { return _Username; }
            set { _Username = value; OnPropertyChanged(); }
        }
        public TitleBarModel() {
            settingModel = ReadAppConfig();

            DropBox_Language_Changed = new RelayCommand<ComboBox>(p =>
            {
                try
                {
                    Global.Language = p.SelectedValue.ToString();
                    MultiLanguage.Change(Global.Language);

                    string lang = Global.Language.ToLower();
                    if (lang.Equals("vn"))
                    {
                        lang = "vi";
                    }


                }
                catch (Exception ex)
                {
                }
            });

            Btn_Profile = new RelayCommand<Button>(p =>
            {
                ShowProfileAccount();
            });

             Btn_ChangePassword = new RelayCommand<Button>(p =>
            {
                ChangePassword changePassword = new ChangePassword();
                changePassword.MainWindow = MainViewWindow;
                MainViewWindow.opacityBackground.Visibility = Visibility.Visible;
                changePassword.Owner = Window.GetWindow(MainViewWindow);
                changePassword.ShowDialog();
              
            });

            Btn_Logout = new RelayCommand<MainWindow>(p =>
            {
                ConfirmationDialog confirmationDialog = new ConfirmationDialog(Application.Current.FindResource("logout_confirm").ToString());
                confirmationDialog.Owner = Window.GetWindow(MainViewWindow);
                confirmationDialog.ShowDialog();
                if (confirmationDialog.IsAgree)
                {
                    Logout_Account();
                }
            });
        }

        private void Logout_Account()
        {
            try
            {
                MainViewWindow.Dispatcher.Invoke(() =>
                {
                    MainViewWindow.isLogout = true;
                    MainViewWindow.Close();
                    LoginWindow login = new LoginWindow();
                    LoginViewModel loginViewModel = login.loginViewModel;
                    login.Show();
                });
                
            }
            catch (Exception ex)
            {
                WarningDialog result = new WarningDialog(Application.Current.FindResource("System_Error").ToString());
                Log.LogError("Logout", ex.StackTrace);
                result.Owner = Window.GetWindow(MainViewWindow);
                result.ShowOneDialog();
            }
        }

        private void ShowProfileAccount()
        {
            TitleBar.inactiveTab(TitleBar.main_Search);
            TitleBar.inactiveTab(TitleBar.main_Price);
            TitleBar.inactiveTab(TitleBar.main_Service);
            TitleBar.inactiveTab(TitleBar.main_ProductMe);
            MainViewWindow.SearchTab.Visibility = Visibility.Collapsed;
            MainViewWindow.CostCalculatingTab.Visibility = Visibility.Collapsed;
            MainViewWindow.ServiceTab.Visibility = Visibility.Collapsed;
            MainViewWindow.ProductTab.Visibility = Visibility.Collapsed;
            if (Global.InfoUsernameModel.owner == "0")
            {
                MainViewWindow.PersonProfileTab.Visibility = Visibility.Visible;
            }
            else if (Global.InfoUsernameModel.owner == "1")
            {
                MainViewWindow.CompanyProfileTab.Visibility = Visibility.Visible;
            }

        }

        public string Language
        {
            get { return _Language; }
            set
            {
                _Language = value;

                settingModel.Language = value;
                WriteAppConfig(settingModel);

                OnPropertyChanged();
            }
        }

        private const string APP_CONFIG_FILE = "AppConfig.xml";
        private string StartPath
        {
            get
            {
                string location = Assembly.GetExecutingAssembly().Location;
                return location.Substring(0, location.LastIndexOf(@"\"));
            }
        }

        private SettingModel settingModel;
        private SettingModel ReadAppConfig()
        {
            Stream fs = null;
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(SettingModel));
                FileInfo configFile = new FileInfo(StartPath + @"\Config\" + APP_CONFIG_FILE);
                if (configFile.Exists)
                {
                    fs = configFile.OpenRead();
                    SettingModel configSystem = (SettingModel)serializer.Deserialize(fs);
                    fs.Close();

                    return configSystem;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (fs != null)
                    fs.Close();
            }
        }
        private bool WriteAppConfig(SettingModel settingModel)
        {
            StreamWriter writer = null;
            try
            {
                //Kiểm tra xem tồn tại file cấu hình chưa
                if (!File.Exists(StartPath + @"\Config\" + APP_CONFIG_FILE))
                {
                    FileStream fileStream = File.Create(StartPath + @"\Config\" + APP_CONFIG_FILE);
                    fileStream.Close();
                }

                XmlSerializer serializer = new XmlSerializer(typeof(SettingModel));
                writer = new StreamWriter(StartPath + @"\Config\" + APP_CONFIG_FILE);
                serializer.Serialize(writer, settingModel);
                writer.Close();

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (writer != null)
                    writer.Close();
            }
        }

    }
}
