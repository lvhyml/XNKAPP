using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XNKApp.Control.ViewModels
{
    public class LengthViewModel
    {
        public string Min { get; }
        public string Max { get; }

        public LengthViewModel(string min, string max)
        {
            Min = min;
            Max = max;
        }
    }
}
