using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XNKApp.Models.ApiModels;

namespace XNKApp.Models
{
    public class GetApiAllProductModel
    {
        public List<ProductModel> data { get; set; }
        public int total { get; set; }
        public int page { get; set; }
        public int limit { get; set; }
    }
}
