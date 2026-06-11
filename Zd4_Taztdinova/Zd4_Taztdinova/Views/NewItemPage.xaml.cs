using System;
using System.Collections.Generic;
using System.ComponentModel;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

using Zd4_Taztdinova.Models;
using Zd4_Taztdinova.ViewModels;

namespace Zd4_Taztdinova.Views
{
    public partial class NewItemPage :ContentPage
    {
        public Item Item { get; set; }

        public NewItemPage()
        {
            InitializeComponent();
            BindingContext = new NewItemViewModel();
        }
    }
}