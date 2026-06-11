using System;
using System.Collections.Generic;
using Xamarin.Forms;
using Zd4_Taztdinova.ViewModels;
using Zd4_Taztdinova.Views;

namespace Zd4_Taztdinova
{
    public partial class AppShell :Xamarin.Forms.Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(ItemDetailPage), typeof(ItemDetailPage));
            Routing.RegisterRoute(nameof(NewItemPage), typeof(NewItemPage));
        }

    }
}
