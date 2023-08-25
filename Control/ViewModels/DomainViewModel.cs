using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XNKApp.Control.ViewModels
{
    public class DomainViewModel : ViewModelBase
    {
        public string Name { get; }
        public bool IsCheckSelect { get; set; }

        public DomainViewModel(string name)
        {
            Name = name;
        }
        public DomainViewModel(string name, bool isCheckSelect)
        {
            Name = name;
            IsCheckSelect = isCheckSelect;
        }
    }
}