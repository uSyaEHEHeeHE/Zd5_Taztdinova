using System.ComponentModel;
using Xamarin.Forms;
using Zd4_Taztdinova.ViewModels;

namespace Zd4_Taztdinova.Views
{
    public partial class ItemDetailPage :ContentPage
    {
        public ItemDetailPage()
        {
            InitializeComponent();
            BindingContext = new ItemDetailViewModel();
        }
    }
}