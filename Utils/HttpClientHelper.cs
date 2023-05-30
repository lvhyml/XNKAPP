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

namespace XNKApp.Utils
{
    public static class HttpClientHelper<T>
    {
        private static string baseUri = "http://127.0.0.1:5000";
        //private static string apilink = "/mst/get_comapy/";

        public static T Post(string apiLink, Dictionary<string, string> param)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUri);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));
                client.Timeout = TimeSpan.FromSeconds(15);

                var content = new FormUrlEncodedContent(param);

                try
                {
                    response = client.PostAsync(apiLink, content).Result;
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

        public static async Task<T> PostAsync(string apiLink, Dictionary<string, string> param)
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
    }
}
