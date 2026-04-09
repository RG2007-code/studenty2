using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace studenty2
{
    public class DatabaseService
    {
        private readonly AppDbContext _context;

        public DatabaseService()
        {
            _context = new AppDbContext();
        }

        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }

        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            var hash = HashPassword(password);
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == hash);
        }

        public async Task<(bool Success, string Message)> RegisterUserAsync(string username, string password, string fullName)
        {
            if (await _context.Users.AnyAsync(u => u.Username == username))
                return (false, "Пользователь с таким именем уже существует");

            try
            {
                var user = new User
                {
                    Username = username,
                    PasswordHash = HashPassword(password),
                    FullName = fullName,
                    Role = "User",
                    CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return (true, "Регистрация успешна!");
            }
            catch (Exception ex)
            {
                return (false, $"Ошибка: {ex.Message}");
            }
        }
    }
}