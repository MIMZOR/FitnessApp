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

        /// <summary>
        /// Создаёт сервис аутентификации с фабрикой контекстов базы данных.
        /// </summary>
        /// <param name="factory">Фабрика короткоживущих контекстов EF Core.</param>
        public AuthService(IDbContextFactory<AppDbContext> factory)
        {
            _factory = factory;
        }

        /// <summary>
        /// Проверяет активность пользователя и соответствие пароля сохранённому хешу;
        /// при успешном входе обновляет устаревший SHA-256 хеш на PBKDF2.
        /// </summary>
        /// <param name="login">Логин пользователя.</param>
        /// <param name="password">Открытый пароль.</param>
        /// <returns>Пользователь при успешной проверке либо null.</returns>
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

        /// <summary>
        /// Регистрирует активного пользователя с валидированными данными и хешем PBKDF2.
        /// </summary>
        /// <param name="login">Логин нового пользователя.</param>
        /// <param name="firstName">Имя пользователя.</param>
        /// <param name="password">Открытый пароль.</param>
        /// <returns>true, если пользователь создан; false при невалидных данных или занятом логине.</returns>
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
