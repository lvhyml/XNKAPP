using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XNKApp.Models
{
    public class RegisterModel
    {
        public string username { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string phone { get; set; }
        public string country { get; set; }
        public string tax { get; set; }
       // public string owner { get; set; }
       // public string active { get; set; }
        public string user_type { get; set; }
        public string mac_address { get; set; }
        public string interested_field { get; set; }
    }
}
