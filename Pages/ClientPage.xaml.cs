using mauiTourCompany.Services;
using mauiTourCompany.Models;

namespace mauiTourCompany.Pages
{
    public partial class ClientPage : ContentPage
    {
        private readonly DatabaseService _dbService;

        public ClientPage()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            LoadUserInfo();
            LoadAvailableTours();
        }

        private void LoadUserInfo()
        {
            if (App.CurrentUser != null)
            {
                WelcomeLabel.Text = $"Добро пожаловать, {App.CurrentUser.FullName}!";
                EmailLabel.Text = App.CurrentUser.Email;
            }
        }

        private async void LoadAvailableTours()
        {
            try
            {
                var tours = await _dbService.GetActiveTours();
                ToursCollectionView.ItemsSource = tours;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }

        private async void LoadMyOrders()
        {
            try
            {
                var orders = await _dbService.GetUserOrders(App.CurrentUser.UserId);
                OrdersCollectionView.ItemsSource = orders;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }
        private void OnShowAvailableToursClicked(object sender, EventArgs e)
        {
            AvailableToursButton.BackgroundColor = Color.FromArgb("#4CAF50");
            MyToursButton.BackgroundColor = Color.FromArgb("#757575");

            ToursCollectionView.IsVisible = true;
            OrdersCollectionView.IsVisible = false;

            LoadAvailableTours();
        }

        private void OnShowMyToursClicked(object sender, EventArgs e)
        {
            AvailableToursButton.BackgroundColor = Color.FromArgb("#757575");
            MyToursButton.BackgroundColor = Color.FromArgb("#4CAF50");

            ToursCollectionView.IsVisible = false;
            OrdersCollectionView.IsVisible = true;

            LoadMyOrders();
        }

        private async void OnBuyTourClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var tour = button?.CommandParameter as Tour;

            if (tour == null) return;

            await Navigation.PushAsync(new PurchasePage(tour));
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            bool answer = await DisplayAlert("Выход", "Вы уверены, что хотите выйти?", "Да", "Нет");
            if (answer)
            {
                App.CurrentUser = null;
                await Navigation.PushAsync(new LoginPage());
                Navigation.RemovePage(this);
            }
        }
    }
}