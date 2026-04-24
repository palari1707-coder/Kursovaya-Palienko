namespace ConcertHallApp;

public enum UserRole
{
    Manager,
    Client
}

public sealed class User
{
    public int UserID { get; init; }
    public string Login { get; init; } = "";
    public string Name { get; init; } = "";
    public UserRole Role { get; init; }
}

public sealed class BookingView
{
    public int BookingID { get; set; }
    public int UserID { get; set; }
    public string Client { get; set; } = "";
    public string EventName { get; set; } = "";
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Status { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public int? ApprovedBy { get; set; }
}
