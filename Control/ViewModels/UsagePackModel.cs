using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XNKApp.Control.ViewModels
{
    public class UsagePackModel
    {
        public string Name { get; }
        public string Time { get; }
        public string Limited { get; }
        public string NumberHS { get; }
        public string Support { get; }


        public UsagePackModel(string name, string time, string limited, string numberHS, string Sspport)
        {
            Name = name;
            Time = time;
            Limited = limited;
            NumberHS = numberHS;
            Support = Sspport;

        }

    }
}
