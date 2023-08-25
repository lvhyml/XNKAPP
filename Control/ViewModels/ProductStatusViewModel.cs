using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XNKApp.Control.ViewModels
{
    public class ProductStatusViewModel : ViewModelBase
    {
        public string Name { get; }
        public bool IsCheckSelect { get; set; }
        public ProductStatusViewModel(string name)
        {
            Name = name;
        }
        public ProductStatusViewModel(string name, bool isCheckSelect)
        {
            Name = name;
            IsCheckSelect = isCheckSelect;
        }
    }
}
