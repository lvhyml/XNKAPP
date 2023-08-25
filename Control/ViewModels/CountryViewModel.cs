using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace XNKApp.Control.ViewModels
{
    public class CountryViewModel : ViewModelBase
    {
        public string Name { get; set; }
        public bool IsCheckSelect { get; set; }
        public CountryViewModel(string name)
        {
            Name = name;
        }
        public CountryViewModel(string name, bool isCheckSelect)
        {
            Name = name;
            IsCheckSelect = isCheckSelect;
        }
    }
}