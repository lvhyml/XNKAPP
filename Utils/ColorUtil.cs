using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace XNKApp.Utils
{
    public class ColorUtil
    {
        public static Brush MakeBrush(string color)
        {
            return (Brush)new BrushConverter().ConvertFrom(color);
        }
    }
}
