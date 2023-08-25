using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XNKApp.Models
{
    public class DefaultModel
    {
        public string Name { get; set; }
        public DefaultModel()
        {
        }
        public DefaultModel(string name)
        {
            Name = name;
        }
    }
}
