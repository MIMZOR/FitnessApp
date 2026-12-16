using FitnessApp.Converters;
using FitnessApp.Data;
using FitnessApp.Helpers;
using FitnessApp.Models;
using FitnessApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Services
{
    /// <summary>
    /// Сервис аутентификации: проверка логина и пароля, регистрация новых пользователей
    /// и однократное обновление устаревших хешей паролей при успешном входе.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IDbContextFactory<AppDbContext> _factory;

        public AuthService(IDbContextFactory<AppDbContext> factory)
        {
            _factory = factory;
        }

        public User? Login(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            using var context = _factory.CreateDbContext();
            var user = context.Users.FirstOrDefault(u => u.Login == login && u.IsActive);
            if (user == null || !PasswordHasher.VerifyPassword(password, user.PasswordHash))
            {
                return null;
            }

            if (PasswordHasher.IsLegacyHash(user.PasswordHash))
            {
                user.PasswordHash = PasswordHasher.HashPassword(password);
                user.UpdatedAt = DateTime.Now;
                context.SaveChanges();
            }
            return user;
        }

        public bool Register(string login, string firstName, string password)
        {
            if (!ValidationHelper.ValidateRegistration(firstName, login, password, out _))
            {
                return false;
            }

            using var context = _factory.CreateDbContext();
            if (context.Users.Any(u => u.Login == login))
            {
                return false;
            }

            context.Users.Add(new User
            {
                Login = login,
                FirstName = firstName,
                PasswordHash = PasswordHasher.HashPassword(password),
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                IsActive = true
            });
            context.SaveChanges();
            return true;
        }
    }
}
