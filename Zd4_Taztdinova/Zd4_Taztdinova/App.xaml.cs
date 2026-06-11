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

            var tabbedPage = new TabbedPage();
            tabbedPage.Children.Add(new Views.CreditCalculatorPage() { Title = "Кредитный калькулятор" });
            tabbedPage.Children.Add(new Views.CurrencyPage() { Title = "Курсы валют" });

            MainPage = tabbedPage;
        }

        protected override void OnStart() { }
        protected override void OnSleep() { }
        protected override void OnResume() { }
    }
}
