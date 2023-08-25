using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XNKApp.UserControls;
using XNKApp.ViewModels.Commands;

namespace XNKApp.ViewModels
{
    public class SearchTabModels : BaseViewModel
    {
        private string _searchString = String.Empty;
        public SearchTab SearchTab { get; set; }
        public string SearchString
        {
            get { return _searchString; }
            set
            {
                if (value == _searchString)
                    return;

                _searchString = value;
                OnPropertyChanged("SearchString");
                //  ApplyFilter();
            }
        }
    }
}
