using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XNKApp.Models
{
    public class ChangePasswordModel
    {
        public string email { get; set; }
        public string old_password { get; set; }
        public string new_password { get; set; }
    }
}
