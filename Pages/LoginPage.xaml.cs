using mauiTourCompany.Services;
using mauiTourCompany.Models;

namespace mauiTourCompany.Pages
{
    public partial class LoginPage : ContentPage
    {
        private readonly DatabaseService _dbService;

        public LoginPage()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            ErrorLabel.IsVisible = false;

            if (string.IsNullOrWhiteSpace(EmailEntry.Text) || string.IsNullOrWhiteSpace(PasswordEntry.Text))
            {
                ErrorLabel.Text = "Заполните все поля";
                ErrorLabel.IsVisible = true;
                return;
            }

            try
            {
                var user = await _dbService.AuthenticateUser(EmailEntry.Text.Trim(), PasswordEntry.Text);

                if (user != null)
                {
                    // Сохраняем текущего пользователя
                    App.CurrentUser = user;

                    // Переход на соответствующую страницу
                    switch (user.RoleId)
                    {
                        case (int)UserRole.Admin:
                            await Navigation.PushAsync(new AdminPage());
                            break;
                        case (int)UserRole.Employee:
                            await Navigation.PushAsync(new EmployeePage());
                            break;
                        case (int)UserRole.Client:
                            await Navigation.PushAsync(new ClientPage());
                            break;
                    }

                    // Очистка стека навигации
                    Navigation.RemovePage(this);
                }
                else
                {
                    ErrorLabel.Text = "Неверный email или пароль";
                    ErrorLabel.IsVisible = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLabel.Text = ex.Message;
                ErrorLabel.IsVisible = true;
            }
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RegisterPage());
        }
    }
}