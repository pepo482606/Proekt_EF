using HotelApp.Data;
using HotelApp.Data.Models;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

public class UserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    public User Login(string username, string password)
    {
        var hashedPassword = HashPassword(password);

        return _context.Users
            .FirstOrDefault(u => u.username == username && u.password == hashedPassword);
    }

    public void Register(User user)
    {
        if (_context.Users.Any(u => u.username == user.username))
        {
            throw new InvalidOperationException("Username already exists.");
        }

        user.password = HashPassword(user.password);
        _context.Users.Add(user);
        _context.SaveChanges();
    }

    private static string HashPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            return string.Empty;
        }

        var passwordBytes = Encoding.UTF8.GetBytes(password);
        var hashBytes = SHA256.HashData(passwordBytes);

        return Convert.ToHexString(hashBytes);
    }
}
