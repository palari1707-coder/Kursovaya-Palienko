using MySqlConnector;

namespace ConcertHallApp;

public static class Db
{
    // Можно переопределить через переменную окружения CONCERT_HALL_CS
    public static string ConnectionString =>
        Environment.GetEnvironmentVariable("CONCERT_HALL_CS")
        ?? "Server=localhost;Port=3306;Database=concert_hall_db;User ID=root;Password=root;CharSet=utf8mb4;";

    public static MySqlConnection CreateConnection() => new(ConnectionString);
}
