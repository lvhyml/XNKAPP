using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Xml.Serialization;
using XNKApp.Business;
using XNKApp.Models;
using XNKApp.Models.ApiModels;
using XNKApp.UserControls;
using XNKApp.Utils;
using XNKApp.ViewModels.Commands;
using XNKApp.Views;

namespace XNKApp.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private const string APP_CONFIG_FILE = "AppConfig.xml";
        private string StartPath
        {
            get
            {
                string location = Assembly.GetExecutingAssembly().Location;
                return location.Substring(0, location.LastIndexOf(@"\"));
            }
        }
        public ICommand Btn_Login_Click { get; set; }
        public ICommand PasswordChanged { get; set; }
        public ICommand LoadedWindowCommand { get; set; }
        public ICommand DropBox_Language_Changed { get; set; }
        public ICommand ClosedWindowCommand { get; set; }

        public LoginWindow loginWindow;
        public MainWindow mainview;
        public RegisterWindow registerWindow;
        public SearchTab SearchTab { get; set; }
        private string _Username;
        private string _Password;
        private string _TxtPassHidden;
        private bool _BusyIndicator;
        public Boolean IsLoginSuccess { get; private set; }
        private bool isLogin;
        public SettingModel settingModel { get; set; }

        private string _language;
        public string Language
        {
            get { return _language; }
            set
            {
                _language = value;
                if (settingModel != null) settingModel.Language = _language;
                OnPropertyChanged("Language");
            }
        }
        public string Username
        {
            get { return _Username; }
            set { _Username = value; OnPropertyChanged(); }
        }
        public string Password
        {
            get { return _Password; }
            set { _Password = value; OnPropertyChanged(); }
        }
        public string TxtPassHidden
        {
            get { return _TxtPassHidden; }
            set { _TxtPassHidden = value; OnPropertyChanged(); }
        }
        public bool BusyIndicator
        {
            get { return _BusyIndicator; }
            set { _BusyIndicator = value; OnPropertyChanged(); }
        }
        public LoginViewModel()
        {
            LoadedWindowCommand = new RelayCommand<LoginWindow>(p =>
            {
                this.loginWindow = p;
                settingModel = ReadAppConfig();
                ApplyConfigToSystem();
            });
            ClosedWindowCommand = new RelayCommand<LoginWindow>(p =>
            {
                Environment.Exit(0);
            });
            PasswordChanged = new RelayCommand<PasswordBox>(p =>
            {
                _Password = p.Password;
            });
            Btn_Login_Click = new RelayCommand<Window>(p =>
            {
                if (isLogin)
                {
                    return;
                }

                isLogin = true;
                if (string.IsNullOrEmpty(loginWindow.Password.Password) && string.IsNullOrEmpty(loginWindow.TxtPassHidden.Text))
                {
                    Password = TxtPassHidden = "";
                }
                if (string.IsNullOrEmpty(Password) && !string.IsNullOrEmpty(TxtPassHidden))
                {
                    Password = TxtPassHidden;
                }
                if (!string.IsNullOrEmpty(loginWindow.Password.Password))
                {
                    Password = loginWindow.Password.Password;
                }
                if (!string.IsNullOrEmpty(loginWindow.TxtPassHidden.Text))
                {
                    Password = loginWindow.TxtPassHidden.Text;
                }

                Login();
            });
            DropBox_Language_Changed = new RelayCommand<ComboBox>((p) =>
            {
                Global.Language = p.SelectedValue.ToString();
                MultiLanguage.Change(Global.Language);
            });

        }

        public void Login()
        {
            loginWindow.BusyIndicator.IsActive = true;
            LoginBusiness loginBusiness = new LoginBusiness();
            LoginModel loginModel = new LoginModel()
            {
                email = this.Username,
                password = this.Password,
                mac_address = Global.GetMacAddress(),
            };

            BackgroundWorker worker = new BackgroundWorker();
            worker.DoWork += (o, ea) =>
            {
                try
                {
                    var brush = ColorUtil.MakeBrush("#FF0E40");

                    if (string.IsNullOrEmpty(loginModel.email))
                    {
                        throw new Exception(Application.Current.FindResource("Enter_Username").ToString());
                    }
                    if (string.IsNullOrEmpty(loginModel.password))
                    {
                        throw new Exception(Application.Current.FindResource("Enter_Pass").ToString());
                    }

                    CancellationTokenSource source = new CancellationTokenSource();
                    try
                    {
                        loginBusiness.Login(loginModel);
                        if (Global.InfoUsernameModel == null)
                        {
                            ea.Result = Application.Current.FindResource("Err_Login").ToString();
                        }
                    }
                    catch (Exception)
                    {
                        //lần đầu nếu lỗi thì delay 1s gọi tiếp lần 2
                        System.Threading.Thread.Sleep(1000);
                        loginBusiness.Login(loginModel);
                    }

                }
                catch (Exception ex)
                {
                    //dn bị lỗi
                    ea.Result = ex;
                }
            };
            worker.RunWorkerCompleted += (o, ea) =>
            {
                loginWindow.BusyIndicator.IsActive = false;

                if (ea.Result == null)
                {
                    try
                    {
                        IsLoginSuccess = true;
                        //Xử lý hiên thị giao diện main                            
                        mainview = new MainWindow();
                        mainview.Activate();
                        mainview.Show();
                        loginWindow.Hide();
                    }
                    catch (Exception ex)
                    {
                        ToastNotification.Instance.showWarningNotification(ex.ToString());
                    }
                }
                else
                {
                    if (ea.Result.Equals(Application.Current.FindResource("Err_Login").ToString()))
                    {
                        ToastNotification.Instance.showWarningNotification(((string)ea.Result));
                        loginWindow.Password.Password = this.Password;
                    }
                    else
                    {
                        ToastNotification.Instance.showWarningNotification(((Exception)ea.Result).Message);
                        loginWindow.Password.Password = this.Password;
                    }
                }
                isLogin = false;
            };

            worker.RunWorkerAsync();

        }

        public void SaveLoginInfo(SettingModel configfile)
        {
            try
            {
                configfile.Language = Global.Language;
                //WriteAppConfig(configfile);
                MultiLanguage.Change(Global.Language);
            }
            catch
            {
                isLogin = false;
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

        public SettingModel ReadAppConfig()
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

                    Global.Language = string.IsNullOrEmpty(configSystem.Language) ? "VN" : configSystem.Language;
                    this.Language = Global.Language;

                    return configSystem;
                }
                else
                    return null;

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
        public void ApplyConfigToSystem()
        {
            //lưu thông tin config vào global sau khi login
            Stream fs = null;
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(SettingModel));
                FileInfo configFile = new FileInfo(StartPath + @"\Config\" + APP_CONFIG_FILE);
                var a = configFile.OpenRead();

                fs = configFile.OpenRead();
                SettingModel configSystem = (SettingModel)serializer.Deserialize(fs);
                SetLanguage(Global.Language);
            }
            catch
            {

            }
            finally
            {
                if (fs != null)
                    fs.Close();
            }
        }

        public void SetLanguage(string language)
        {
            if (loginWindow != null)
            {
                MultiLanguage.Change(language);
            }
        }
    }
}
