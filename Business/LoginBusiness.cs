using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using XNKApp.Models;
using XNKApp.Models.ApiModels;
using XNKApp.Utils;

namespace XNKApp.Business
{
    public class loginBaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
    public class LoginBusiness : loginBaseViewModel
    {
        public LoginResult Login(LoginModel loginModel)
        {
            ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;
            //try
            //{
            //Global.LoginResult = HttpClientHelper<LoginResult>.Post(Global.ApiUri, Global.APILogin, loginModel);

            //return Global.LoginResult;

            ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;
            try
            {
                LoginResult loginResult = HttpClientHelper<LoginResult>.PostLogin(Global.ApiUri, Global.APILogin, loginModel);

                if (!string.IsNullOrEmpty(loginResult.Access_Token))
                {
                    Global.LoginResult = loginResult;

                    Global.InfoUsernameModel = HttpClientHelper<InfoUsernameModel>.Get(Global.APIInfoUsername);

                }
                return loginResult;
            }
            catch (Exception ex)
            {


                throw ex;
            }
            //}
            //catch (Exception ex)
            //{
            //    throw new Exception(Application.Current.FindResource("Unauthorized").ToString());
            //}
        }

        private bool _IsAllowedSetting;

        public bool IsAllowedSetting
        {
            get { return _IsAllowedSetting; }
            set { _IsAllowedSetting = value; OnPropertyChanged(); }
        }
    }
}
