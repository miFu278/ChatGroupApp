using System.Security.Cryptography;
using System.Text;
using ChatGroupApp.Server.Data;

namespace ChatGroupApp.Server;

public class AuthManager(string connectionString)
{
    public bool Validate(string username, string password)
    {
        using var ctx = new ChatDbContext(connectionString);
        var user = ctx.Users.FirstOrDefault(u => u.Username == username);
        if (user == null) return false;

        return user.PasswordHash == HashPassword(password);
    }

    public bool Register(string username, string password, out string error)
    {
        error = "";
        if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
        {
            error = "Username must be at least 3 characters.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(password) || password.Length < 3)
        {
            error = "Password must be at least 3 characters.";
            return false;
        }

        using var ctx = new ChatDbContext(connectionString);
        if (ctx.Users.Any(u => u.Username == username))
        {
            error = $"Username '{username}' is already taken.";
            return false;
        }

        ctx.Users.Add(new UserEntity
        {
            Username = username,
            PasswordHash = HashPassword(password)
        });
        
        ctx.SaveChanges();
        return true;
    }

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
