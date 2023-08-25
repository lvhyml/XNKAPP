using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XNKApp.Models.ApiModels
{
    public class ListAccountResult
    {
        public string id { get; set; }
        public string username { get; set; }
        public string email { get; set; }
        public string profile_id { get; set; }
        public string tax { get; set; }
        public string active { get; set; }
        public string created_account { get; set; }
        public string type { get; set; }
        public string mac_address { get; set; }
        public string expiration_date { get; set; }
        public string license { get; set; }
        public string activation_date { get; set; }
        public string interested_field { get; set; }
        public string license_type { get; set; }
    }
}
