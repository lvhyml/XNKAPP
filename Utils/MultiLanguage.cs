using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace XNKApp.Utils
{
    public class MultiLanguage
    {
        public static void Change(string cultureName)
        {
            ResourceDictionary dict = new ResourceDictionary();
            switch (cultureName)
            {
                case "EN":
                    dict.Source = new Uri("..\\..\\Language\\EN.xaml", UriKind.Relative);
                    break;
                // ...
                default:
                    dict.Source = new Uri("..\\..\\Language\\VN.xaml", UriKind.Relative);
                    break;
            }
            Application.Current.Resources.MergedDictionaries.Add(dict);
        }
    }
}
