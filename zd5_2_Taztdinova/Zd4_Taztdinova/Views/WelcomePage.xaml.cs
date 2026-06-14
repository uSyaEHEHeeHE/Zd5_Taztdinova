using System;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Zd4_Taztdinova.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class WelcomePage : ContentPage
    {
        public WelcomePage()
        {
            InitializeComponent();
        }

        // Обработчик кнопки Sign In: проверяет поля и переходит на второй экран.
        private async void OnSignInClicked(object sender, EventArgs e)
        {
            try
            {
                // Проверка заполнения поля имени пользователя.
                if (string.IsNullOrWhiteSpace(UsernameEntry.Text))
                {
                    await DisplayAlert("Ошибка", "Введите имя пользователя", "OK");
                    return;
                }

                // Проверка заполнения поля пароля.
                if (string.IsNullOrWhiteSpace(PasswordEntry.Text))
                {
                    await DisplayAlert("Ошибка", "Введите пароль", "OK");
                    return;
                }

                // Фамилию берём из поля имени пользователя и передаём на второй экран.
                string lastName = UsernameEntry.Text.Trim();

                // Переход на карусель экранов с передачей фамилии пользователя.
                await Navigation.PushAsync(new MainCarouselPage(lastName));
            }
            catch (Exception ex)
            {
                // На случай непредвиденной ошибки при переходе.
                await DisplayAlert("Ошибка", "Не удалось выполнить вход: " + ex.Message, "OK");
            }
        }

        // Обработчик нажатия на надпись "I forgot!".
        private async void OnForgotTapped(object sender, EventArgs e)
        {
            await DisplayAlert("Напоминание", "Обратитесь к администратору", "OK");
        }
    }
}
