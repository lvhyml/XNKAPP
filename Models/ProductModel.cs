using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XNKApp.Models.ApiModels
{
    public class ProductModel
    {
        public string hscode { get; set; }
        public string name { get; set; }
        public string tax_code { get; set; }
        public string country { get; set; }
        public string length { get; set; }
        public string width { get; set; }
        public string height { get; set; }
        public string status { get; set; }
        public string khoi_luong { get; set; }
        public string gia_tri { get; set; }
        public string ngay_dk { get; set; }
        public string don_vi_doi_tac { get; set; }
        public string gia_sp { get; set; }
        public string technical_standards { get; set; }
        public string tags { get; set; }
        public string description { get; set; }
        public string material { get; set; }
        public string profile_id { get; set; }
        public string price { get; set; }
        public string size { get; set; }
        public int id { get; set; }
        public string image_url { get; set; }
        public string so_nguoi_ban { get; set; }
        public string so_nguoi_mua { get; set; }
        public string so_giao_dich_thuc_hien { get; set; }
        public string ngay_giao_dich_gan_nhat { get; set; }
        public string image { get; set; }
    }
}
