using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Zd4_Taztdinova.Services;
using Zd4_Taztdinova.Views;

namespace Zd4_Taztdinova
{
    public partial class App :Application
    {

        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Views.WelcomePage());

        }

        protected override void OnStart() { }
        protected override void OnSleep() { }
        protected override void OnResume() { }
    }
}
