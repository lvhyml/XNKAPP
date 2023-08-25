using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XNKApp.Models
{
    public class AddProductModel
    {
        public string length { get; set; }
        public string width { get; set; }
        public string height { get; set; }
        public string status { get; set; }
        public string price_min { get; set; }
        public string price_max { get; set; }
        public string material { get; set; }
        public string image { get; set; }
        public string tags { get; set; }
        public string description { get; set; }
        public string profile_id { get; set; }
        public string technical_standards { get; set; }
    }
}
