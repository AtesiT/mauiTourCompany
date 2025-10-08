using mauiTourCompany.Services;
using mauiTourCompany.Models;

namespace mauiTourCompany.Pages
{
    public partial class CreateTourPage : ContentPage
    {
        private readonly DatabaseService _dbService;

        public CreateTourPage()
        {
            InitializeComponent();
            _dbService = new DatabaseService();

            // Устанавливаем дефолтные даты
            StartDatePicker.Date = DateTime.Now.AddDays(7);
            EndDatePicker.Date = DateTime.Now.AddDays(14);
        }

        private async void OnCreateClicked(object sender, EventArgs e)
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
                var tour = new Tour
                {
                    TourName = TourNameEntry.Text.Trim(),
                    Description = DescriptionEditor.Text?.Trim() ?? "",
                    Route = RouteEntry.Text.Trim(),
                    DurationDays = duration,
                    Price = price,
                    StartDate = StartDatePicker.Date,
                    EndDate = EndDatePicker.Date,
                    CreatedBy = App.CurrentUser.UserId
                };

                bool success = await _dbService.CreateTour(tour);

                if (success)
                {
                    await DisplayAlert("Успех", "Тур успешно создан!", "OK");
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