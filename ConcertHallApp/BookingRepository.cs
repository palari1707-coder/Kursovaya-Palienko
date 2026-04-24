using MySqlConnector;

namespace ConcertHallApp;

public sealed class BookingRepository
{
    public List<BookingView> GetAll()
    {
        using var conn = Db.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(@"
SELECT b.BookingID, b.UserID,
       CONCAT(u.Name, ' (', u.Login, ')') AS Client,
       b.EventName, b.StartTime, b.EndTime, b.Description, b.Status, b.CreatedAt, b.ApprovedBy
FROM Bookings b
JOIN Users u ON u.UserID = b.UserID
ORDER BY b.StartTime DESC;", conn);

        using var r = cmd.ExecuteReader();
        return ReadBookings(r);
    }

    public List<BookingView> GetByUser(int userId)
    {
        using var conn = Db.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(@"
SELECT b.BookingID, b.UserID,
       CONCAT(u.Name, ' (', u.Login, ')') AS Client,
       b.EventName, b.StartTime, b.EndTime, b.Description, b.Status, b.CreatedAt, b.ApprovedBy
FROM Bookings b
JOIN Users u ON u.UserID = b.UserID
WHERE b.UserID=@uid
ORDER BY b.StartTime DESC;", conn);
        cmd.Parameters.AddWithValue("@uid", userId);

        using var r = cmd.ExecuteReader();
        return ReadBookings(r);
    }

    public int Create(int userId, string eventName, DateTime start, DateTime end, string description, string status, int? approvedBy)
    {
        using var conn = Db.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(@"
INSERT INTO Bookings (UserID, EventName, StartTime, EndTime, Description, Status, ApprovedBy)
VALUES (@uid, @event, @start, @end, @desc, @status, @approvedBy);
SELECT LAST_INSERT_ID();", conn);

        cmd.Parameters.AddWithValue("@uid", userId);
        cmd.Parameters.AddWithValue("@event", eventName);
        cmd.Parameters.AddWithValue("@start", start);
        cmd.Parameters.AddWithValue("@end", end);
        cmd.Parameters.AddWithValue("@desc", string.IsNullOrWhiteSpace(description) ? DBNull.Value : description);
        cmd.Parameters.AddWithValue("@status", status);
        cmd.Parameters.AddWithValue("@approvedBy", approvedBy.HasValue ? approvedBy.Value : DBNull.Value);

        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Update(int bookingId, int userId, string eventName, DateTime start, DateTime end, string description, string status, int? approvedBy)
    {
        using var conn = Db.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(@"
UPDATE Bookings
SET UserID=@uid, EventName=@event, StartTime=@start, EndTime=@end,
    Description=@desc, Status=@status, ApprovedBy=@approvedBy
WHERE BookingID=@id;", conn);

        cmd.Parameters.AddWithValue("@id", bookingId);
        cmd.Parameters.AddWithValue("@uid", userId);
        cmd.Parameters.AddWithValue("@event", eventName);
        cmd.Parameters.AddWithValue("@start", start);
        cmd.Parameters.AddWithValue("@end", end);
        cmd.Parameters.AddWithValue("@desc", string.IsNullOrWhiteSpace(description) ? DBNull.Value : description);
        cmd.Parameters.AddWithValue("@status", status);
        cmd.Parameters.AddWithValue("@approvedBy", approvedBy.HasValue ? approvedBy.Value : DBNull.Value);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int bookingId)
    {
        using var conn = Db.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand("DELETE FROM Bookings WHERE BookingID=@id;", conn);
        cmd.Parameters.AddWithValue("@id", bookingId);
        cmd.ExecuteNonQuery();
    }

    public bool HasConfirmedConflict(DateTime newStart, DateTime newEnd, int? excludeBookingId = null)
    {
        using var conn = Db.CreateConnection();
        conn.Open();

        using var cmd = new MySqlCommand(@"
SELECT COUNT(*) FROM Bookings
WHERE Status='confirmed'
  AND (@excludeId IS NULL OR BookingID <> @excludeId)
  AND NOT (EndTime <= @newStart OR StartTime >= @newEnd);", conn);

        cmd.Parameters.AddWithValue("@excludeId", excludeBookingId.HasValue ? excludeBookingId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@newStart", newStart);
        cmd.Parameters.AddWithValue("@newEnd", newEnd);

        var count = Convert.ToInt32(cmd.ExecuteScalar());
        return count > 0;
    }

    private static List<BookingView> ReadBookings(MySqlDataReader r)
    {
        var list = new List<BookingView>();
        while (r.Read())
        {
            list.Add(new BookingView
            {
                BookingID = r.GetInt32("BookingID"),
                UserID = r.GetInt32("UserID"),
                Client = r.GetString("Client"),
                EventName = r.GetString("EventName"),
                StartTime = r.GetDateTime("StartTime"),
                EndTime = r.GetDateTime("EndTime"),
                Description = r.IsDBNull(r.GetOrdinal("Description")) ? "" : r.GetString("Description"),
                Status = r.GetString("Status"),
                CreatedAt = r.GetDateTime("CreatedAt"),
                ApprovedBy = r.IsDBNull(r.GetOrdinal("ApprovedBy")) ? null : r.GetInt32("ApprovedBy")
            });
        }
        return list;
    }
}
