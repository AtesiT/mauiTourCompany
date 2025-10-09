using mauiTourCompany.Services;
using mauiTourCompany.Models;

namespace mauiTourCompany.Pages
{
    public partial class AdminPage : ContentPage
    {
        private readonly DatabaseService _dbService;

        public AdminPage()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            LoadUserInfo();
            LoadLogs();
        }

        private void LoadUserInfo()
        {
            if (App.CurrentUser != null)
            {
                AdminNameLabel.Text = App.CurrentUser.FullName;
            }
        }

        // ПЕРЕКЛЮЧЕНИЕ ВКЛАДОК
        private void OnShowLogsClicked(object sender, EventArgs e)
        {
            SetActiveButton(LogsButton);
            LogsLayout.IsVisible = true;
            UsersLayout.IsVisible = false;
            ToursLayout.IsVisible = false;
            LoadLogs();
        }

        private void OnShowUsersClicked(object sender, EventArgs e)
        {
            SetActiveButton(UsersButton);
            LogsLayout.IsVisible = false;
            UsersLayout.IsVisible = true;
            ToursLayout.IsVisible = false;
            LoadUsers();
        }

        private void OnShowToursClicked(object sender, EventArgs e)
        {
            SetActiveButton(ToursButton);
            LogsLayout.IsVisible = false;
            UsersLayout.IsVisible = false;
            ToursLayout.IsVisible = true;
            LoadActiveTours();
        }

        private void SetActiveButton(Button activeButton)
        {
            LogsButton.BackgroundColor = Color.FromArgb("#757575");
            UsersButton.BackgroundColor = Color.FromArgb("#757575");
            ToursButton.BackgroundColor = Color.FromArgb("#757575");
            activeButton.BackgroundColor = Color.FromArgb("#673AB7");
        }

        // ЛОГИ
        private async void LoadLogs()
        {
            try
            {
                var logs = await _dbService.GetLogs();
                LogsCollectionView.ItemsSource = logs;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }

        // ПОЛЬЗОВАТЕЛИ
        private async void LoadUsers()
        {
            try
            {
                var users = await _dbService.GetAllUsers();
                UsersCollectionView.ItemsSource = users;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }

        private async void OnBlockUserClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var user = button?.CommandParameter as User;
            if (user == null) return;

            bool answer = await DisplayAlert("Подтверждение",
                $"Заблокировать пользователя {user.FullName}?", "Да", "Нет");

            if (answer)
            {
                try
                {
                    await _dbService.BlockUser(user.UserId, true, App.CurrentUser.UserId);
                    await DisplayAlert("Успех", "Пользователь заблокирован", "OK");
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Ошибка", ex.Message, "OK");
                }
            }
        }

        private async void OnUnblockUserClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var user = button?.CommandParameter as User;
            if (user == null) return;

            try
            {
                await _dbService.BlockUser(user.UserId, false, App.CurrentUser.UserId);
                await DisplayAlert("Успех", "Пользователь разблокирован", "OK");
                LoadUsers();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }

        private async void OnSetEmployeeClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var user = button?.CommandParameter as User;
            if (user == null) return;

            bool answer = await DisplayAlert("Подтверждение",
                $"Назначить {user.FullName} сотрудником?", "Да", "Нет");

            if (answer)
            {
                try
                {
                    await _dbService.SetUserRole(user.UserId, (int)UserRole.Employee, App.CurrentUser.UserId);
                    await DisplayAlert("Успех", "Роль изменена на Сотрудник", "OK");
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Ошибка", ex.Message, "OK");
                }
            }
        }

        private async void OnShowUserOrdersClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var user = button?.CommandParameter as User;
            if (user == null) return;

            try
            {
                var orders = await _dbService.GetUserOrders(user.UserId);

                if (orders.Count == 0)
                {
                    await DisplayAlert("Заявки", "У пользователя нет заявок", "OK");
                    return;
                }

                string ordersList = $"Заявки пользователя {user.FullName}:\n\n";
                foreach (var order in orders)
                {
                    ordersList += $"• {order.TourName}\n";
                    ordersList += $"  Дата: {order.OrderDate:dd.MM.yyyy}\n";
                    ordersList += $"  Сумма: {order.TotalPrice:N2} ₽\n";
                    ordersList += $"  Статус: {order.Status}\n\n";
                }

                await DisplayAlert("Заявки", ordersList, "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }

        // ТУРЫ
        private void OnShowActiveToursClicked(object sender, EventArgs e)
        {
            ActiveToursButton.BackgroundColor = Color.FromArgb("#4CAF50");
            PurchasedToursButton.BackgroundColor = Color.FromArgb("#757575");
            ArchivedToursButton.BackgroundColor = Color.FromArgb("#757575");
            LoadActiveTours();
        }

        private void OnShowPurchasedToursClicked(object sender, EventArgs e)
        {
            ActiveToursButton.BackgroundColor = Color.FromArgb("#757575");
            PurchasedToursButton.BackgroundColor = Color.FromArgb("#4CAF50");
            ArchivedToursButton.BackgroundColor = Color.FromArgb("#757575");
            LoadPurchasedTours();
        }

        private void OnShowArchivedToursClicked(object sender, EventArgs e)
        {
            ActiveToursButton.BackgroundColor = Color.FromArgb("#757575");
            PurchasedToursButton.BackgroundColor = Color.FromArgb("#757575");
            ArchivedToursButton.BackgroundColor = Color.FromArgb("#4CAF50");
            LoadArchivedTours();
        }

        private async void LoadActiveTours()
        {
            try
            {
                var tours = await _dbService.GetActiveTours();
                AdminToursCollectionView.ItemsSource = tours;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }

        private async void LoadPurchasedTours()
        {
            try
            {
                var orders = await _dbService.GetAllOrders();

                // Группируем по турам
                var tourIds = orders.Select(o => o.TourId).Distinct();
                var tours = new List<Tour>();

                foreach (var tourId in tourIds)
                {
                    var activeTours = await _dbService.GetActiveTours();
                    var tour = activeTours.FirstOrDefault(t => t.TourId == tourId);
                    if (tour != null)
                        tours.Add(tour);
                }
                AdminToursCollectionView.ItemsSource = tours;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }

        private async void LoadArchivedTours()
        {
            try
            {
                var tours = await _dbService.GetArchivedTours();
                AdminToursCollectionView.ItemsSource = tours;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }

        private async void OnEditTourClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var tour = button?.CommandParameter as Tour;
            if (tour == null) return;

            await Navigation.PushAsync(new EditTourPage(tour));
        }

        private async void OnDeleteTourClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var tour = button?.CommandParameter as Tour;
            if (tour == null) return;

            bool answer = await DisplayAlert("Подтверждение",
                $"Удалить тур '{tour.TourName}'?", "Да", "Нет");

            if (answer)
            {
                try
                {
                    await _dbService.DeleteTour(tour.TourId, App.CurrentUser.UserId);
                    await DisplayAlert("Успех", "Тур перемещен в архив", "OK");
                    LoadActiveTours();
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Ошибка", ex.Message, "OK");
                }
            }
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
        private async void OnShowSqlConsoleClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SqlConsolePage());
        }
    }
}