using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XNKApp.Models.ApiModels
{
    public class SearchExtractProductInfoResult
    {
        public string productname { get; set; }
        public string producttype { get; set; }
        public string brand { get; set; }
        public string material { get; set; }
        //public string length { get; set; }
        //public string width { get; set; }
        public string size { get; set; }
        public string weight { get; set; }
        public string status { get; set; }

    }
}
