using MySqlConnector;

namespace ConcertHallApp;

public sealed class UserRepository
{
    public User? GetByLogin(string login)
    {
        using var conn = Db.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(
            "SELECT UserID, Login, Name, Role FROM Users WHERE Login=@login LIMIT 1;", conn);
        cmd.Parameters.AddWithValue("@login", login);

        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        return new User
        {
            UserID = r.GetInt32("UserID"),
            Login = r.GetString("Login"),
            Name = r.IsDBNull(r.GetOrdinal("Name")) ? "" : r.GetString("Name"),
            Role = ParseRole(r.GetString("Role"))
        };
    }

    public bool LoginExists(string login)
    {
        using var conn = Db.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(
            "SELECT 1 FROM Users WHERE Login=@login LIMIT 1;", conn);
        cmd.Parameters.AddWithValue("@login", login);

        var obj = cmd.ExecuteScalar();
        return obj != null;
    }

    public User? ValidateCredentials(string login, string password)
    {
        using var conn = Db.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(
            "SELECT UserID, Login, Name, Role, PasswordHash FROM Users WHERE Login=@login LIMIT 1;", conn);
        cmd.Parameters.AddWithValue("@login", login);

        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        var hash = r.GetString("PasswordHash");
        var inputHash = PasswordHasher.Sha256Hex(password);

        if (!string.Equals(hash, inputHash, StringComparison.OrdinalIgnoreCase))
            return null;

        return new User
        {
            UserID = r.GetInt32("UserID"),
            Login = r.GetString("Login"),
            Name = r.IsDBNull(r.GetOrdinal("Name")) ? "" : r.GetString("Name"),
            Role = ParseRole(r.GetString("Role"))
        };
    }

    public User CreateClient(string login, string password, string name)
    {
        using var conn = Db.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(
            "INSERT INTO Users (Login, PasswordHash, Name, Role) VALUES (@login, @hash, @name, 'client'); SELECT LAST_INSERT_ID();",
            conn);
        cmd.Parameters.AddWithValue("@login", login);
        cmd.Parameters.AddWithValue("@hash", PasswordHasher.Sha256Hex(password));
        cmd.Parameters.AddWithValue("@name", string.IsNullOrWhiteSpace(name) ? DBNull.Value : name);

        var id = Convert.ToInt32(cmd.ExecuteScalar());

        return new User
        {
            UserID = id,
            Login = login,
            Name = name,
            Role = UserRole.Client
        };
    }

    private static UserRole ParseRole(string role) =>
        role.Equals("manager", StringComparison.OrdinalIgnoreCase)
            ? UserRole.Manager
            : UserRole.Client;
}
