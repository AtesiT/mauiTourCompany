using mauiTourCompany.Services;
using mauiTourCompany.Models;

namespace mauiTourCompany.Pages
{
    public partial class PurchasePage : ContentPage
    {
        private readonly DatabaseService _dbService;
        private readonly Tour _tour;

        public PurchasePage(Tour tour)
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            _tour = tour;
            LoadTourInfo();
        }

        private void LoadTourInfo()
        {
            TourNameLabel.Text = _tour.TourName;
            RouteLabel.Text = $"📍 Маршрут: {_tour.Route}";
            DurationLabel.Text = $"⏱ Длительность: {_tour.DurationDays} дней";
            DatesLabel.Text = $"📅 {_tour.StartDate:dd.MM.yyyy} - {_tour.EndDate:dd.MM.yyyy}";
            PriceLabel.Text = $"💰 Итого к оплате: {_tour.Price:N2} ₽";
        }

        private void OnCardNumberTextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(e.NewTextValue)) return;

            // Форматирование номера карты (добавление пробелов)
            var value = e.NewTextValue.Replace(" ", "");
            if (value.Length > 16) value = value.Substring(0, 16);

            var formatted = "";
            for (int i = 0; i < value.Length; i++)
            {
                if (i > 0 && i % 4 == 0) formatted += " ";
                formatted += value[i];
            }

            if (formatted != e.NewTextValue)
            {
                CardNumberEntry.Text = formatted;
            }
        }

        private void OnExpiryTextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(e.NewTextValue)) return;

            var value = e.NewTextValue.Replace("/", "");
            if (value.Length > 4) value = value.Substring(0, 4);

            if (value.Length >= 2)
            {
                var formatted = value.Substring(0, 2) + "/" + value.Substring(2);
                if (formatted != e.NewTextValue)
                {
                    ExpiryEntry.Text = formatted;
                }
            }
        }

        private async void OnPayClicked(object sender, EventArgs e)
        {
            ErrorLabel.IsVisible = false;

            // Валидация
            if (string.IsNullOrWhiteSpace(CardNumberEntry.Text) ||
                string.IsNullOrWhiteSpace(ExpiryEntry.Text) ||
                string.IsNullOrWhiteSpace(CvvEntry.Text) ||
                string.IsNullOrWhiteSpace(CardHolderEntry.Text))
            {
                ErrorLabel.Text = "Заполните все поля";
                ErrorLabel.IsVisible = true;
                return;
            }

            var cardNumber = CardNumberEntry.Text.Replace(" ", "");
            if (cardNumber.Length != 16)
            {
                ErrorLabel.Text = "Неверный номер карты";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (CvvEntry.Text.Length != 3)
            {
                ErrorLabel.Text = "Неверный CVV код";
                ErrorLabel.IsVisible = true;
                return;
            }

            try
            {
                bool success = await _dbService.CreateOrder(
                    App.CurrentUser.UserId,
                    _tour.TourId,
                    cardNumber,
                    _tour.Price
                );

                if (success)
                {
                    await DisplayAlert("Успех", "Оплата прошла успешно! Приятного путешествия!", "OK");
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