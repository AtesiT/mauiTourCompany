using mauiTourCompany.Services;
using mauiTourCompany.Models;

namespace mauiTourCompany.Pages
{
    public partial class EditTourPage : ContentPage
    {
        private readonly DatabaseService _dbService;
        private readonly Tour _tour;

        public EditTourPage(Tour tour)
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            _tour = tour;
            LoadTourData();
        }

        private void LoadTourData()
        {
            TourNameEntry.Text = _tour.TourName;
            DescriptionEditor.Text = _tour.Description;
            RouteEntry.Text = _tour.Route;
            DurationEntry.Text = _tour.DurationDays.ToString();
            PriceEntry.Text = _tour.Price.ToString();
            StartDatePicker.Date = _tour.StartDate;
            EndDatePicker.Date = _tour.EndDate;
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            ErrorLabel.IsVisible = false;

            // Валидация
            if (string.IsNullOrWhiteSpace(TourNameEntry.Text) ||
                string.IsNullOrWhiteSpace(RouteEntry.Text) ||
                string.IsNullOrWhiteSpace(DurationEntry.Text) ||
                string.IsNullOrWhiteSpace(PriceEntry.Text))
            {
                ErrorLabel.Text = "Заполните все обязательные поля";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (!int.TryParse(DurationEntry.Text, out int duration) || duration <= 0)
            {
                ErrorLabel.Text = "Неверная длительность тура";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (!decimal.TryParse(PriceEntry.Text, out decimal price) || price <= 0)
            {
                ErrorLabel.Text = "Неверная цена";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (EndDatePicker.Date <= StartDatePicker.Date)
            {
                ErrorLabel.Text = "Дата окончания должна быть позже даты начала";
                ErrorLabel.IsVisible = true;
                return;
            }

            try
            {
                _tour.TourName = TourNameEntry.Text.Trim();
                _tour.Description = DescriptionEditor.Text?.Trim() ?? "";
                _tour.Route = RouteEntry.Text.Trim();
                _tour.DurationDays = duration;
                _tour.Price = price;
                _tour.StartDate = StartDatePicker.Date;
                _tour.EndDate = EndDatePicker.Date;

                bool success = await _dbService.UpdateTour(_tour, App.CurrentUser.UserId);

                if (success)
                {
                    await DisplayAlert("Успех", "Тур успешно обновлен!", "OK");
                    await Navigation.PopAsync();
                }
            }
            catch (Exception ex)
            {
                ErrorLabel.Text = ex.Message;
                ErrorLabel.IsVisible = true;
            }
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}