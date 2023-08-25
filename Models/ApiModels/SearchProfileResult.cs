using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XNKApp.Models.ApiModels
{
    public class SearchProfileResult
    {
        public string id { get; set; }
        public string username { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public string country { get; set; }
        public string profile_id { get; set; }
        public string image { get; set; }
        public string address { get; set; }
        public string sex { get; set; }
        public string tax { get; set; }
        public string owner { get; set; }
    }
}
