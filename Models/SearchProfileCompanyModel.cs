using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XNKApp.Models
{
    public class SearchProfileCompanyModel
    {
        public string id { get; set; }
        public string tax_code { get; set; }
        public string type { get; set; }
        public int paging { get; set; }
        public int limit { get; set; }
    }
}
