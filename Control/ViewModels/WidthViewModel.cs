using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XNKApp.Control.ViewModels
{
    public class WidthViewModel
    {
        public string Min { get; }
        public string Max { get; }

        public WidthViewModel(string min, string max)
        {
            Min = min;
            Max = max;
        }
    }
}
