namespace ConcertHallApp;

public sealed class AuthService
{
    private readonly UserRepository _users = new();

    public User? Login(string login, string password) =>
        _users.ValidateCredentials(login.Trim(), password);

    public User RegisterClient(string login, string password, string name)
    {
        login = login.Trim();
        if (_users.LoginExists(login))
            throw new InvalidOperationException("Логин уже существует.");

        if (password.Length < 6)
            throw new InvalidOperationException("Пароль должен быть не короче 6 символов.");

        return _users.CreateClient(login, password, name.Trim());
    }
}

public sealed class BookingService
{
    private readonly BookingRepository _bookings = new();

    public List<BookingView> GetAll() => _bookings.GetAll();
    public List<BookingView> GetByUser(int userId) => _bookings.GetByUser(userId);

    public int CreateClientRequest(int userId, string eventName, DateTime start, DateTime end, string description)
    {
        ValidateDates(start, end);

        // Клиенту запрещаем создавать заявку, если уже есть подтвержденная бронь
        if (_bookings.HasConfirmedConflict(start, end))
            throw new InvalidOperationException("Зал уже занят на выбранное время.");

        return _bookings.Create(userId, eventName, start, end, description, status: "pending", approvedBy: null);
    }

    public int CreateManagerBooking(int userId, string eventName, DateTime start, DateTime end, string description, string status, int managerId)
    {
        ValidateDates(start, end);

        if (status == "confirmed" && _bookings.HasConfirmedConflict(start, end))
            throw new InvalidOperationException("Конфликт: уже есть подтвержденная бронь на это время.");

        var approvedBy = status == "confirmed" ? managerId : (int?)null;
        return _bookings.Create(userId, eventName, start, end, description, status, approvedBy);
    }

    public void UpdateManagerBooking(int bookingId, int userId, string eventName, DateTime start, DateTime end, string description, string status, int managerId)
    {
        ValidateDates(start, end);

        if (status == "confirmed" && _bookings.HasConfirmedConflict(start, end, excludeBookingId: bookingId))
            throw new InvalidOperationException("Конфликт: уже есть подтвержденная бронь на это время.");

        var approvedBy = status == "confirmed" ? managerId : (int?)null;
        _bookings.Update(bookingId, userId, eventName, start, end, description, status, approvedBy);
    }

    public void Approve(int bookingId, DateTime start, DateTime end, int managerId)
    {
        if (_bookings.HasConfirmedConflict(start, end, excludeBookingId: bookingId))
            throw new InvalidOperationException("Нельзя подтвердить: конфликт с другой подтвержденной бронью.");

        // Update only status/approvedBy. For simplicity reuse UpdateManagerBooking requires full fields.
        // We'll do a small direct update in repository-free way here (still safe).
        using var conn = Db.CreateConnection();
        conn.Open();
        using var cmd = new MySqlConnector.MySqlCommand(
            "UPDATE Bookings SET Status='confirmed', ApprovedBy=@mid WHERE BookingID=@id;", conn);
        cmd.Parameters.AddWithValue("@mid", managerId);
        cmd.Parameters.AddWithValue("@id", bookingId);
        cmd.ExecuteNonQuery();
    }

    public void Reject(int bookingId, int managerId, string reason)
    {
        using var conn = Db.CreateConnection();
        conn.Open();
        using var cmd = new MySqlConnector.MySqlCommand(@"
UPDATE Bookings
SET Status='rejected', ApprovedBy=@mid,
    Description = CASE
        WHEN Description IS NULL OR Description='' THEN @reason
        ELSE CONCAT(Description, '\n', @reason)
    END
WHERE BookingID=@id;", conn);
        cmd.Parameters.AddWithValue("@mid", managerId);
        cmd.Parameters.AddWithValue("@id", bookingId);
        cmd.Parameters.AddWithValue("@reason", $"Отказано: {reason}");
        cmd.ExecuteNonQuery();
    }

    public void Delete(int bookingId) => _bookings.Delete(bookingId);

    public void CancelByClient(int bookingId, int userId)
    {
        using var conn = Db.CreateConnection();
        conn.Open();

        // Разрешаем отмену только своих pending-заявок
        using var cmd = new MySqlConnector.MySqlCommand(@"
UPDATE Bookings
SET Status='canceled'
WHERE BookingID=@id AND UserID=@uid AND Status='pending';", conn);
        cmd.Parameters.AddWithValue("@id", bookingId);
        cmd.Parameters.AddWithValue("@uid", userId);

        var rows = cmd.ExecuteNonQuery();
        if (rows == 0)
            throw new InvalidOperationException("Можно отменить только свою заявку со статусом 'pending'.");
    }

    private static void ValidateDates(DateTime start, DateTime end)
    {
        if (end <= start)
            throw new InvalidOperationException("Время окончания должно быть позже времени начала.");
        if (start < DateTime.Now.AddMinutes(-1))
            throw new InvalidOperationException("Нельзя бронировать время в прошлом.");
        if (end - start > TimeSpan.FromHours(24))
            throw new InvalidOperationException("Слишком большая длительность (максимум 24 часа).");
    }
}
