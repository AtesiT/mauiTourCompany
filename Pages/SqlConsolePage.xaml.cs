using mauiTourCompany.Services;
using System.Text;

namespace mauiTourCompany.Pages
{
    public partial class SqlConsolePage : ContentPage
    {
        private readonly DatabaseService _dbService;

        public SqlConsolePage()
        {
            InitializeComponent();
            _dbService = new DatabaseService();

            // Добавляем подсказку
            ResultEditor.Text = "Здесь будет отображен результат выполнения SQL запроса...\n\n" +
                               "💡 Совет: Нажмите 'Примеры' чтобы увидеть готовые запросы!";
        }

        private async void OnExecuteQueryClicked(object sender, EventArgs e)
        {
            string query = SqlQueryEditor.Text?.Trim();

            if (string.IsNullOrWhiteSpace(query))
            {
                await DisplayAlert("⚠ Ошибка", "Введите SQL запрос для выполнения", "OK");
                return;
            }

            // Показываем индикатор загрузки
            StatusLabel.Text = "⏳ Выполнение запроса...";
            StatusLabel.TextColor = Color.FromArgb("#FF9800");
            StatusLabel.IsVisible = true;
            ResultEditor.Text = "Выполнение...";
            RowCountLabel.IsVisible = false;

            try
            {
                var result = await _dbService.ExecuteCustomQuery(query);

                if (result.IsSuccess)
                {
                    ResultEditor.Text = result.Message;
                    StatusLabel.Text = $"✅ Запрос выполнен успешно! ({DateTime.Now:HH:mm:ss})";
                    StatusLabel.TextColor = Color.FromArgb("#4CAF50");

                    if (result.RowsAffected > 0)
                    {
                        RowCountLabel.Text = $"📌 Затронуто строк: {result.RowsAffected}";
                        RowCountLabel.IsVisible = true;
                    }
                }
                else
                {
                    ResultEditor.Text = result.Message;
                    StatusLabel.Text = "❌ Ошибка выполнения запроса";
                    StatusLabel.TextColor = Color.FromArgb("#F44336");
                }
            }
            catch (Exception ex)
            {
                ResultEditor.Text = $"❌ ИСКЛЮЧЕНИЕ:\n\n{ex.Message}\n\n{ex.StackTrace}";
                StatusLabel.Text = "❌ Критическая ошибка при выполнении";
                StatusLabel.TextColor = Color.FromArgb("#F44336");
            }
        }

        private void OnClearClicked(object sender, EventArgs e)
        {
            SqlQueryEditor.Text = "";
            ResultEditor.Text = "Ожидание запроса...";
            StatusLabel.IsVisible = false;
            RowCountLabel.IsVisible = false;
        }

        private async void OnShowExamplesClicked(object sender, EventArgs e)
        {
            string examples = @"📚 ПРИМЕРЫ SQL ЗАПРОСОВ:

═══════════════════════════════════════════
📖 ВЫБОРКА ДАННЫХ (SELECT)
═══════════════════════════════════════════

SELECT * FROM Users;

SELECT * FROM Tours WHERE IsActive = TRUE;

SELECT * FROM Orders ORDER BY OrderDate DESC LIMIT 10;

SELECT u.FullName, r.RoleName, u.Email 
FROM Users u 
JOIN Roles r ON u.RoleId = r.RoleId;

SELECT t.TourName, COUNT(o.OrderId) as OrderCount, SUM(o.TotalPrice) as Revenue
FROM Tours t
LEFT JOIN Orders o ON t.TourId = o.TourId
GROUP BY t.TourId
ORDER BY Revenue DESC;

═══════════════════════════════════════════
➕ ВСТАВКА ДАННЫХ (INSERT)
═══════════════════════════════════════════

INSERT INTO Tours (TourName, Route, DurationDays, Price, StartDate, EndDate, CreatedBy) 
VALUES ('Тестовый тур', 'Москва-Казань', 3, 15000, '2024-12-01', '2024-12-03', 1);

═══════════════════════════════════════════
✏ ОБНОВЛЕНИЕ ДАННЫХ (UPDATE)
═══════════════════════════════════════════

UPDATE Users SET IsBlocked = FALSE WHERE UserId = 1;

UPDATE Tours SET Price = Price * 1.1 WHERE TourId = 1;

═══════════════════════════════════════════
🗑 УДАЛЕНИЕ ДАННЫХ (DELETE)
═══════════════════════════════════════════

DELETE FROM Logs WHERE LogDate < DATE_SUB(NOW(), INTERVAL 30 DAY);

═══════════════════════════════════════════
📊 СТАТИСТИКА
═══════════════════════════════════════════

SELECT COUNT(*) as TotalUsers FROM Users;

SELECT SUM(TotalPrice) as TotalRevenue FROM Orders WHERE Status = 'Confirmed';

SELECT 
    (SELECT COUNT(*) FROM Users WHERE RoleId = 3) as Clients,
    (SELECT COUNT(*) FROM Tours WHERE IsActive = TRUE) as ActiveTours,
    (SELECT COUNT(*) FROM Orders) as TotalOrders;";

            bool copy = await DisplayAlert("📚 Примеры SQL запросов",
                "Посмотрите примеры в консоли результатов",
                "Показать", "Отмена");

            if (copy)
            {
                ResultEditor.Text = examples;
                StatusLabel.Text = "📚 Показаны примеры SQL запросов";
                StatusLabel.TextColor = Color.FromArgb("#2196F3");
                StatusLabel.IsVisible = true;
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}