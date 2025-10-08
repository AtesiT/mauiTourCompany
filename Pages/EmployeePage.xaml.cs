using mauiTourCompany.Services;
using mauiTourCompany.Models;

namespace mauiTourCompany.Pages
{
    public partial class EmployeePage : ContentPage
    {
        private readonly DatabaseService _dbService;

        public EmployeePage()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            LoadUserInfo();
            LoadTours();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadTours();
        }

        private void LoadUserInfo()
        {
            if (App.CurrentUser != null)
            {
                EmployeeNameLabel.Text = App.CurrentUser.FullName;
            }
        }

        private async void LoadTours()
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

        private async void OnCreateTourClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CreateTourPage());
        }

        private async void OnEditTourClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var tour = button?.CommandParameter as Tour;
            if (tour == null) return;

            await Navigation.PushAsync(new EditTourPage(tour));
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