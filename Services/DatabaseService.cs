using mauiTourCompany.Models;
using MySql.Data.MySqlClient;
using System.Data;
using System.Text;

namespace mauiTourCompany.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService()
        {
            // MySQL на порту 3307
            _connectionString = "Server=localhost;Port=3307;Database=TourCompany;User=root;Password=toor;";
        }

        private MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        // Тест подключения
        public async Task<bool> TestConnection()
        {
            try
            {
                using var connection = GetConnection();
                await connection.OpenAsync();
                Console.WriteLine("✅ Подключение к MySQL успешно!");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка подключения: {ex.Message}");
                return false;
            }
        }

        // ПОЛЬЗОВАТЕЛИ
        public async Task<User> AuthenticateUser(string email, string password)
        {
            try
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                string query = @"SELECT u.*, r.RoleName 
                               FROM Users u 
                               JOIN Roles r ON u.RoleId = r.RoleId 
                               WHERE u.Email = @Email AND u.PasswordHash = @Password";

                using var cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password); // Без хеширования

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    var user = new User
                    {
                        UserId = reader.GetInt32("UserId"),
                        Email = reader.GetString("Email"),
                        PasswordHash = reader.GetString("PasswordHash"),
                        FullName = reader.GetString("FullName"),
                        Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? "" : reader.GetString("Phone"),
                        RoleId = reader.GetInt32("RoleId"),
                        RoleName = reader.GetString("RoleName"),
                        IsBlocked = reader.GetBoolean("IsBlocked")
                    };

                    if (!user.IsBlocked)
                    {
                        await LogAction(user.UserId, "Вход в систему", $"Пользователь {user.Email} вошел в систему");
                        return user;
                    }
                    throw new Exception("Аккаунт заблокирован");
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка аутентификации: {ex.Message}");
            }
        }

        public async Task<bool> RegisterUser(string email, string password, string fullName, string phone)
        {
            try
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                string query = @"INSERT INTO Users (Email, PasswordHash, FullName, Phone, RoleId) 
                               VALUES (@Email, @Password, @FullName, @Phone, 3)";

                using var cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password); // Без хеширования
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Phone", phone ?? "");

                await cmd.ExecuteNonQueryAsync();
                await LogAction(null, "Регистрация", $"Зарегистрирован новый пользователь: {email}");
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка регистрации: {ex.Message}");
            }
        }

        public async Task<List<User>> GetAllUsers()
        {
            var users = new List<User>();
            try
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                string query = @"SELECT u.*, r.RoleName 
                               FROM Users u 
                               JOIN Roles r ON u.RoleId = r.RoleId 
                               ORDER BY u.CreatedAt DESC";

                using var cmd = new MySqlCommand(query, connection);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    users.Add(new User
                    {
                        UserId = reader.GetInt32("UserId"),
                        Email = reader.GetString("Email"),
                        FullName = reader.GetString("FullName"),
                        Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? "" : reader.GetString("Phone"),
                        RoleId = reader.GetInt32("RoleId"),
                        RoleName = reader.GetString("RoleName"),
                        IsBlocked = reader.GetBoolean("IsBlocked"),
                        CreatedAt = reader.GetDateTime("CreatedAt")
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения пользователей: {ex.Message}");
            }
            return users;
        }

        public async Task<bool> BlockUser(int userId, bool block, int adminId)
        {
            try
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                string query = "UPDATE Users SET IsBlocked = @IsBlocked WHERE UserId = @UserId";
                using var cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@IsBlocked", block);
                cmd.Parameters.AddWithValue("@UserId", userId);

                await cmd.ExecuteNonQueryAsync();
                await LogAction(adminId, block ? "Блокировка пользователя" : "Разблокировка пользователя",
                    $"UserId: {userId}");
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка блокировки: {ex.Message}");
            }
        }

        public async Task<bool> SetUserRole(int userId, int roleId, int adminId)
        {
            try
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                string query = "UPDATE Users SET RoleId = @RoleId WHERE UserId = @UserId";
                using var cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@RoleId", roleId);
                cmd.Parameters.AddWithValue("@UserId", userId);

                await cmd.ExecuteNonQueryAsync();
                await LogAction(adminId, "Изменение роли пользователя",
                    $"UserId: {userId}, новая роль: {roleId}");
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка изменения роли: {ex.Message}");
            }
        }

        // ТУРЫ
        public async Task<bool> CreateTour(Tour tour)
        {
            try
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                string query = @"INSERT INTO Tours (TourName, Description, Route, DurationDays, Price, 
                               StartDate, EndDate, CreatedBy) 
                               VALUES (@TourName, @Description, @Route, @DurationDays, @Price, 
                               @StartDate, @EndDate, @CreatedBy)";

                using var cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@TourName", tour.TourName);
                cmd.Parameters.AddWithValue("@Description", tour.Description);
                cmd.Parameters.AddWithValue("@Route", tour.Route);
                cmd.Parameters.AddWithValue("@DurationDays", tour.DurationDays);
                cmd.Parameters.AddWithValue("@Price", tour.Price);
                cmd.Parameters.AddWithValue("@StartDate", tour.StartDate);
                cmd.Parameters.AddWithValue("@EndDate", tour.EndDate);
                cmd.Parameters.AddWithValue("@CreatedBy", tour.CreatedBy);

                await cmd.ExecuteNonQueryAsync();
                await LogAction(tour.CreatedBy, "Создание тура", $"Создан тур: {tour.TourName}");
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания тура: {ex.Message}");
            }
        }

        public async Task<List<Tour>> GetActiveTours()
        {
            var tours = new List<Tour>();
            try
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                string query = @"SELECT * FROM Tours 
                               WHERE IsActive = TRUE AND IsArchived = FALSE 
                               ORDER BY StartDate ASC";

                using var cmd = new MySqlCommand(query, connection);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    tours.Add(ReadTour((MySqlDataReader)reader));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения туров: {ex.Message}");
            }
            return tours;
        }

        public async Task<List<Tour>> GetPurchasedTours(int userId)
        {
            var tours = new List<Tour>();
            try
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                string query = @"SELECT DISTINCT t.* FROM Tours t
                               JOIN Orders o ON t.TourId = o.TourId
                               WHERE o.UserId = @UserId
                               ORDER BY o.OrderDate DESC";

                using var cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@UserId", userId);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    tours.Add(ReadTour((MySqlDataReader)reader));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения купленных туров: {ex.Message}");
            }
            return tours;
        }

        public async Task<List<Tour>> GetArchivedTours()
        {
            var tours = new List<Tour>();
            try
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                string query = @"SELECT * FROM Tours 
                               WHERE IsArchived = TRUE 
                               ORDER BY CreatedAt DESC";

                using var cmd = new MySqlCommand(query, connection);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    tours.Add(ReadTour((MySqlDataReader)reader));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения архивных туров: {ex.Message}");
            }
            return tours;
        }

        public async Task<bool> UpdateTour(Tour tour, int userId)
        {
            try
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                string query = @"UPDATE Tours SET 
                               TourName = @TourName, 
                               Description = @Description, 
                               Route = @Route, 
                               DurationDays = @DurationDays, 
                               Price = @Price, 
                               StartDate = @StartDate, 
                               EndDate = @EndDate
                               WHERE TourId = @TourId";

                using var cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@TourName", tour.TourName);
                cmd.Parameters.AddWithValue("@Description", tour.Description);
                cmd.Parameters.AddWithValue("@Route", tour.Route);
                cmd.Parameters.AddWithValue("@DurationDays", tour.DurationDays);
                cmd.Parameters.AddWithValue("@Price", tour.Price);
                cmd.Parameters.AddWithValue("@StartDate", tour.StartDate);
                cmd.Parameters.AddWithValue("@EndDate", tour.EndDate);
                cmd.Parameters.AddWithValue("@TourId", tour.TourId);

                await cmd.ExecuteNonQueryAsync();
                await LogAction(userId, "Обновление тура", $"Обновлен тур ID: {tour.TourId}");
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка обновления тура: {ex.Message}");
            }
        }

        public async Task<bool> DeleteTour(int tourId, int userId)
        {
            try
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                string query = "UPDATE Tours SET IsActive = FALSE, IsArchived = TRUE WHERE TourId = @TourId";
                using var cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@TourId", tourId);

                await cmd.ExecuteNonQueryAsync();
                await LogAction(userId, "Удаление тура", $"Тур ID {tourId} перемещен в архив");
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка удаления тура: {ex.Message}");
            }
        }

        // ЗАКАЗЫ
        public async Task<bool> CreateOrder(int userId, int tourId, string cardNumber, decimal totalPrice)
        {
            try
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                string lastFourDigits = cardNumber.Length >= 4 ? cardNumber.Substring(cardNumber.Length - 4) : cardNumber;

                string query = @"INSERT INTO Orders (UserId, TourId, CardNumber, TotalPrice, Status) 
                               VALUES (@UserId, @TourId, @CardNumber, @TotalPrice, 'Confirmed')";

                using var cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@TourId", tourId);
                cmd.Parameters.AddWithValue("@CardNumber", lastFourDigits);
                cmd.Parameters.AddWithValue("@TotalPrice", totalPrice);

                await cmd.ExecuteNonQueryAsync();
                await LogAction(userId, "Покупка тура", $"Куплен тур ID: {tourId}, цена: {totalPrice}");
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания заказа: {ex.Message}");
            }
        }

        public async Task<List<Order>> GetAllOrders()
        {
            var orders = new List<Order>();
            try
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                string query = @"SELECT o.*, t.TourName, u.FullName as UserName 
                               FROM Orders o
                               JOIN Tours t ON o.TourId = t.TourId
                               JOIN Users u ON o.UserId = u.UserId
                               ORDER BY o.OrderDate DESC";

                using var cmd = new MySqlCommand(query, connection);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    orders.Add(new Order
                    {
                        OrderId = reader.GetInt32("OrderId"),
                        UserId = reader.GetInt32("UserId"),
                        TourId = reader.GetInt32("TourId"),
                        OrderDate = reader.GetDateTime("OrderDate"),
                        CardNumber = reader.GetString("CardNumber"),
                        TotalPrice = reader.GetDecimal("TotalPrice"),
                        Status = reader.GetString("Status"),
                        TourName = reader.GetString("TourName"),
                        UserName = reader.GetString("UserName")
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения заказов: {ex.Message}");
            }
            return orders;
        }

        public async Task<List<Order>> GetUserOrders(int userId)
        {
            var orders = new List<Order>();
            try
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                string query = @"SELECT o.*, t.TourName 
                               FROM Orders o
                               JOIN Tours t ON o.TourId = t.TourId
                               WHERE o.UserId = @UserId
                               ORDER BY o.OrderDate DESC";

                using var cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@UserId", userId);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    orders.Add(new Order
                    {
                        OrderId = reader.GetInt32("OrderId"),
                        UserId = reader.GetInt32("UserId"),
                        TourId = reader.GetInt32("TourId"),
                        OrderDate = reader.GetDateTime("OrderDate"),
                        CardNumber = reader.GetString("CardNumber"),
                        TotalPrice = reader.GetDecimal("TotalPrice"),
                        Status = reader.GetString("Status"),
                        TourName = reader.GetString("TourName")
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения заказов пользователя: {ex.Message}");
            }
            return orders;
        }

        // ЛОГИ
        public async Task LogAction(int? userId, string action, string details)
        {
            try
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                string query = @"INSERT INTO Logs (UserId, Action, Details) 
                               VALUES (@UserId, @Action, @Details)";

                using var cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@UserId", userId.HasValue ? (object)userId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@Action", action);
                cmd.Parameters.AddWithValue("@Details", details);

                await cmd.ExecuteNonQueryAsync();
            }
            catch
            {
                // Игнорируем ошибки логирования
            }
        }

        public async Task<List<Log>> GetLogs()
        {
            var logs = new List<Log>();
            try
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                string query = @"SELECT l.*, u.FullName as UserName 
                               FROM Logs l
                               LEFT JOIN Users u ON l.UserId = u.UserId
                               ORDER BY l.LogDate DESC
                               LIMIT 1000";

                using var cmd = new MySqlCommand(query, connection);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    logs.Add(new Log
                    {
                        LogId = reader.GetInt32("LogId"),
                        UserId = reader.IsDBNull(reader.GetOrdinal("UserId")) ? null : reader.GetInt32("UserId"),
                        Action = reader.GetString("Action"),
                        Details = reader.IsDBNull(reader.GetOrdinal("Details")) ? "" : reader.GetString("Details"),
                        LogDate = reader.GetDateTime("LogDate"),
                        UserName = reader.IsDBNull(reader.GetOrdinal("UserName")) ? "Система" : reader.GetString("UserName")
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения логов: {ex.Message}");
            }
            return logs;
        }

        // Вспомогательный метод
        private Tour ReadTour(MySqlDataReader reader)
        {
            return new Tour
            {
                TourId = reader.GetInt32(reader.GetOrdinal("TourId")),
                TourName = reader.GetString(reader.GetOrdinal("TourName")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? "" : reader.GetString(reader.GetOrdinal("Description")),
                Route = reader.GetString(reader.GetOrdinal("Route")),
                DurationDays = reader.GetInt32(reader.GetOrdinal("DurationDays")),
                Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                StartDate = reader.GetDateTime(reader.GetOrdinal("StartDate")),
                EndDate = reader.GetDateTime(reader.GetOrdinal("EndDate")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                IsArchived = reader.GetBoolean(reader.GetOrdinal("IsArchived")),
                CreatedBy = reader.GetInt32(reader.GetOrdinal("CreatedBy")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
            };
        }
        public class QueryResult
        {
            public bool IsSuccess { get; set; }
            public string Message { get; set; }
            public int RowsAffected { get; set; }
        }

        public async Task<QueryResult> ExecuteCustomQuery(string query)
        {
            try
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                // Определяем тип запроса
                string queryUpper = query.Trim().ToUpper();
                bool isSelect = queryUpper.StartsWith("SELECT") || queryUpper.StartsWith("SHOW") || queryUpper.StartsWith("DESCRIBE");

                if (isSelect)
                {
                    // SELECT запросы - возвращаем данные
                    using var cmd = new MySqlCommand(query, connection);
                    using var reader = await cmd.ExecuteReaderAsync();

                    var result = new StringBuilder();

                    // Заголовки столбцов
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        result.Append(reader.GetName(i).PadRight(20));
                        if (i < reader.FieldCount - 1) result.Append(" | ");
                    }
                    result.AppendLine();
                    result.AppendLine(new string('-', reader.FieldCount * 23));

                    // Данные
                    int rowCount = 0;
                    while (await reader.ReadAsync())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            string value = reader.IsDBNull(i) ? "NULL" : reader.GetValue(i).ToString();
                            if (value.Length > 20) value = value.Substring(0, 17) + "...";
                            result.Append(value.PadRight(20));
                            if (i < reader.FieldCount - 1) result.Append(" | ");
                        }
                        result.AppendLine();
                        rowCount++;
                    }

                    result.AppendLine();
                    result.AppendLine($"Всего строк: {rowCount}");

                    return new QueryResult
                    {
                        IsSuccess = true,
                        Message = result.ToString(),
                        RowsAffected = rowCount
                    };
                }
                else
                {
                    // INSERT, UPDATE, DELETE запросы
                    using var cmd = new MySqlCommand(query, connection);
                    int affectedRows = await cmd.ExecuteNonQueryAsync();

                    // Логируем действие
                    await LogAction(App.CurrentUser?.UserId, "SQL Консоль", $"Выполнен запрос: {query.Substring(0, Math.Min(100, query.Length))}...");

                    return new QueryResult
                    {
                        IsSuccess = true,
                        Message = $"Запрос выполнен успешно!\n\nЗатронуто строк: {affectedRows}\n\nВремя: {DateTime.Now:HH:mm:ss}",
                        RowsAffected = affectedRows
                    };
                }
            }
            catch (Exception ex)
            {
                return new QueryResult
                {
                    IsSuccess = false,
                    Message = $"ОШИБКА:\n\n{ex.Message}\n\nЗапрос:\n{query}",
                    RowsAffected = 0
                };
            }
        }
    }
}