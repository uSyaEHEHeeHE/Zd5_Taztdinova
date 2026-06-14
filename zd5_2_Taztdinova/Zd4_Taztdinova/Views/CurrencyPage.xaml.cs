using System;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Zd4_Taztdinova.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CurrencyPage : ContentPage
    {
        public CurrencyPage()
        {
            InitializeComponent();
            DatePicker.Date = DateTime.Today;
            LoadRates();
        }

        // Устанавливает фамилию пользователя в плашку вверху экрана.
        public void SetUserLastName(string lastName)
        {
            // Если фамилия не передана, показываем нейтральную подпись.
            if (string.IsNullOrWhiteSpace(lastName))
            {
                UserLastNameLabel.Text = "Пользователь";
            }
            else
            {
                UserLastNameLabel.Text = "Пользователь: " + lastName;
            }
        }

        // Запрещаем выбор будущей даты и перезагружаем курсы.
        private void OnDateSelected(object sender, DateChangedEventArgs e)
        {
            if (e.NewDate > DateTime.Today)
            {
                DisplayAlert("Ошибка", "Нельзя выбрать будущую дату", "OK");
                DatePicker.Date = DateTime.Today;
                return;
            }
            LoadRates();
        }

        // Генерация демонстрационных курсов валют на выбранную дату.
        private void LoadRates()
        {
            Random random = new Random(DatePicker.Date.DayOfYear);
            UsdRateLabel.Text = $"{72 + random.NextDouble() * 10:F2} ₽";
            EurRateLabel.Text = $"{83 + random.NextDouble() * 12:F2} ₽";
        }
    }
}
