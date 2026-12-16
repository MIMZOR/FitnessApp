using FitnessApp.Models;

namespace FitnessApp.Services.Interfaces
{
    /// <summary>
    /// Контракт сервиса аутентификации пользователей.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Проверяет активность пользователя и соответствие пароля сохранённому хешу.
        /// </summary>
        /// <param name="login">Логин пользователя.</param>
        /// <param name="password">Открытый пароль.</param>
        /// <returns>Пользователь при успешной проверке либо null.</returns>
        User? Login(string login, string password);

        /// <summary>
        /// Регистрирует нового активного пользователя с уникальным логином и защищённым хешем пароля.
        /// </summary>
        /// <param name="login">Логин нового пользователя.</param>
        /// <param name="firstName">Имя пользователя.</param>
        /// <param name="password">Открытый пароль.</param>
        /// <returns>true, если пользователь создан; false при невалидных данных или занятом логине.</returns>
        bool Register(string login, string firstName, string password);
    }
}
