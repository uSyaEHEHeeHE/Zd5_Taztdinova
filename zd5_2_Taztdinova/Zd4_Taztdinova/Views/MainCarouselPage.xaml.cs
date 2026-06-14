using System;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Zd4_Taztdinova.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MainCarouselPage : CarouselPage
    {
        // Принимает фамилию пользователя, переданную с экрана входа.
        public MainCarouselPage(string lastName)
        {
            InitializeComponent();

            // Второй экран - курсы валют. Сюда передаём фамилию пользователя.
            CurrencyPage currencyPage = new CurrencyPage();
            currencyPage.SetUserLastName(lastName);

            // Третий экран - кредитный калькулятор с кнопкой Static.
            CreditCalculatorPage creditPage = new CreditCalculatorPage();

            // Добавляем экраны в карусель в нужном порядке.
            Children.Add(currencyPage);
            Children.Add(creditPage);
        }
    }
}
