using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using XNKApp.Models;
using System.Web;
using System.Windows;
using System.Web.UI.WebControls;

namespace XNKApp.Utils
{
    public static class HttpClientHelper<T>
    {
        public static T PostLogin(Uri baseAddress, string apiLink, Object param)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = baseAddress;
                client.Timeout = TimeSpan.FromSeconds(60);
                var json = JsonConvert.SerializeObject(param);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                try
                {
                    response = client.PostAsync(apiLink, content).Result;
                    var a = response.Content.ReadAsStringAsync().Result;
                }
                catch (Exception ex)
                {

                }

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    return JsonConvert.DeserializeObject<T>(response.Content.ReadAsStringAsync().Result);
                }
                if (response.StatusCode == HttpStatusCode.NotAcceptable)
                {
                    throw new Exception(Application.Current.FindResource("LicenseExpired").ToString());
                }
                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    throw new Exception(Application.Current.FindResource("Err_Login").ToString());
                }
                if (response.StatusCode == HttpStatusCode.MethodNotAllowed)
                {
                    throw new Exception(Application.Current.FindResource("MacError").ToString());
                }
                else
                {
                    var msg = response.Content.ReadAsStringAsync().Result;
                    try
                    {
                        msg = ExtractMessage(msg);
                    }
                    catch (Exception)
                    {
                    }
                    throw new Exception(msg);
                }
            }
        }
        public static T PostRegister(Uri baseAddress, string apiLink, Object param)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = baseAddress;
                client.Timeout = TimeSpan.FromSeconds(60);
                var json = JsonConvert.SerializeObject(param);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                try
                {
                    response = client.PostAsync(apiLink, content).Result;
                    var a = response.Content.ReadAsStringAsync().Result;
                }
                catch (Exception ex)
                {

                }

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    return JsonConvert.DeserializeObject<T>(response.Content.ReadAsStringAsync().Result);
                }
                else
                {
                    var msg = response.Content.ReadAsStringAsync().Result;
                    try
                    {
                        msg = ExtractMessage(msg);
                    }
                    catch (Exception)
                    {
                    }
                    throw new Exception(msg);
                }
            }
        }

        public static async Task<T> PostAsync(string baseUri, string apiLink, Dictionary<string, string> param)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUri);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));
                client.Timeout = TimeSpan.FromSeconds(30);

                var content = new FormUrlEncodedContent(param);

                try
                {
                    response = await client.PostAsync(apiLink, content);
                }
                catch (Exception ex)
                {
                }

                if (response.StatusCode == HttpStatusCode.OK && response.Content != null)
                {
                    try
                    {
                        return JsonConvert.DeserializeObject<T>(response.Content.ReadAsStringAsync().Result);
                    }
                    catch (Exception ex)
                    {
                    }
                }

                return default;
            }
        }

        public static string ExtractMessage(string json)
        {
            dynamic obj = JsonConvert.DeserializeObject<JObject>(json);
            return obj.message;
        }

        public static T Post(Uri baseAddress, string apiLink, Object param)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = baseAddress;
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Global.LoginResult.Access_Token);
                client.Timeout = TimeSpan.FromSeconds(60);
                var json = JsonConvert.SerializeObject(param);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                try
                {
                    response = client.PostAsync(apiLink, content).Result;
                    var a = response.Content.ReadAsStringAsync().Result;
                }
                catch (Exception ex)
                {

                }

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    return JsonConvert.DeserializeObject<T>(response.Content.ReadAsStringAsync().Result);
                }
                else
                {
                    var msg = response.Content.ReadAsStringAsync().Result;
                    try
                    {
                        msg = ExtractMessage(msg);
                    }
                    catch (Exception)
                    {
                    }
                    throw new Exception(msg);
                }
            }
        }

        public static T Put(Uri baseAddress, string apiLink, Object param)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = baseAddress;
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Global.LoginResult.Access_Token);
                client.Timeout = TimeSpan.FromSeconds(60);
                var json = JsonConvert.SerializeObject(param);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                try
                {
                    response = client.PutAsync(apiLink, content).Result;
                }
                catch (Exception ex)
                {

                }

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    return JsonConvert.DeserializeObject<T>(response.Content.ReadAsStringAsync().Result);
                }
                else
                {
                    var msg = response.Content.ReadAsStringAsync().Result;
                    try
                    {
                        msg = ExtractMessage(msg);
                    }
                    catch (Exception)
                    {
                    }
                    throw new Exception(msg);
                }
            }
        }

        public static T Get(string apiLink)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = Global.ApiUri;
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Global.LoginResult.Access_Token);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.Timeout = TimeSpan.FromSeconds(30);
                try
                {
                    response = client.GetAsync(apiLink).Result;
                }
                catch (Exception ex)
                {

                }

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    return JsonConvert.DeserializeObject<T>(response.Content.ReadAsStringAsync().Result);
                }
                else
                {
                    var msg = response.Content.ReadAsStringAsync().Result;
                    try
                    {
                        msg = ExtractMessage(msg);
                    }
                    catch (Exception)
                    {
                    }
                    throw new Exception(msg);
                }
            }
        }

        public static T Get(string apiLink, int page, int limit)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = Global.ApiUri;
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Global.LoginResult.Access_Token);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.Timeout = TimeSpan.FromSeconds(30);
                string api = $"{apiLink}?page={page}&limit={limit}";
                try
                {
                    response = client.GetAsync(api).Result;
                }
                catch (Exception ex)
                {

                }

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    return JsonConvert.DeserializeObject<T>(response.Content.ReadAsStringAsync().Result);
                }
                else
                {
                    var msg = response.Content.ReadAsStringAsync().Result;
                    try
                    {
                        msg = ExtractMessage(msg);
                    }
                    catch (Exception)
                    {
                    }
                    throw new Exception(msg);
                }
            }
        }

        public static T Post(Uri baseAddress, string apiLink, MultipartFormDataContent param)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = baseAddress;
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Global.LoginResult.Access_Token);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("multipart/form-data"));
                client.Timeout = TimeSpan.FromSeconds(60);
                try
                {
                    response = client.PostAsync(apiLink, param).Result;
                    var a = response.Content.ReadAsStringAsync().Result;

                }
                catch (Exception ex)
                {
                    throw new Exception(Application.Current.FindResource("System_Error").ToString());
                }

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    return JsonConvert.DeserializeObject<T>(response.Content.ReadAsStringAsync().Result);
                }
                else
                {
                    var msg = response.Content.ReadAsStringAsync().Result;
                    try
                    {
                        msg = ExtractMessage(msg);
                    }
                    catch (Exception)
                    {
                    }
                    throw new Exception(msg);
                }
            }
        }
    }
}
