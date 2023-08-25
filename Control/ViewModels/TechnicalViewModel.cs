using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XNKApp.Control.ViewModels
{
    public class TechnicalViewModel : ViewModelBase
    {
        public string Name { get; }
        public bool IsCheckSelect { get; set; }
        public TechnicalViewModel(string name)
        {
            Name = name;
        }
        public TechnicalViewModel(string name, bool isCheckSelect)
        {
            Name = name;
            IsCheckSelect = isCheckSelect;
        }
    }
}
