using System.Security.Cryptography;
using System.Text;

namespace ConcertHallApp;

public static class PasswordHasher
{
    public static string Sha256Hex(string input)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        var sb = new StringBuilder(bytes.Length * 2);
        foreach (var b in bytes)
            sb.Append(b.ToString("x2")); // lower-hex
        return sb.ToString();
    }
}
