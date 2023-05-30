using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using XNKApp.Models;
using XNKApp.Utils;
using XNKApp.ViewModels;

namespace XNKApp.UserControls
{
    /// <summary>
    /// Interaction logic for SearchTab.xaml
    /// </summary>
    public partial class SearchTab : UserControl
    {
        public SearchTabModels searchTabModels { get; set; }
        public List<ContactCompanyModel> ContactCompany = new List<ContactCompanyModel>();
        public SearchTab()
        {
            InitializeComponent();
        }
        private void listViewItem_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
           
        }

        private void txt_Search_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                var obj = new Dictionary<string, string>
                    {
                       { "company", txt_Search.Text }
                    };
                ContactCompany = HttpClientHelper<List<ContactCompanyModel>>.Post($"/mst/get_comapy/", obj);
                lv_item_card.ItemsSource = ContactCompany;
            }
          
        }
    }
}
