using mauiTourCompany.Services;

namespace mauiTourCompany.Pages
{
    public partial class RegisterPage : ContentPage
    {
        private readonly DatabaseService _dbService;

        public RegisterPage()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            ErrorLabel.IsVisible = false;

            // Валидация
            if (string.IsNullOrWhiteSpace(FullNameEntry.Text) ||
                string.IsNullOrWhiteSpace(EmailEntry.Text) ||
                string.IsNullOrWhiteSpace(PasswordEntry.Text))
            {
                ErrorLabel.Text = "Заполните все обязательные поля";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (PasswordEntry.Text.Length < 6)
            {
                ErrorLabel.Text = "Пароль должен содержать минимум 6 символов";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (PasswordEntry.Text != ConfirmPasswordEntry.Text)
            {
                ErrorLabel.Text = "Пароли не совпадают";
                ErrorLabel.IsVisible = true;
                return;
            }

            try
            {
                bool success = await _dbService.RegisterUser(
                    EmailEntry.Text.Trim(),
                    PasswordEntry.Text,
                    FullNameEntry.Text.Trim(),
                    PhoneEntry.Text?.Trim()
                );

                if (success)
                {
                    await DisplayAlert("Успех", "Регистрация прошла успешно!", "OK");
                    await Navigation.PopAsync();
                }
            }
            catch (Exception ex)
            {
                ErrorLabel.Text = ex.Message;
                ErrorLabel.IsVisible = true;
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}