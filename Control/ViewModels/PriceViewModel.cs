using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XNKApp.Control.ViewModels
{
    public class PriceViewModel
    {
        public string Min { get; }
        public string Max { get; }

        public PriceViewModel(string min, string max)
        {
            Min = min;
            Max = max;
        }
    }
}
