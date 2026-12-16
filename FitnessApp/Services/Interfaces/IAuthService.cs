using FitnessApp.Models;

namespace FitnessApp.Services.Interfaces
{
    /// <summary>
    /// Контракт сервиса аутентификации пользователей.
    /// </summary>
    public interface IAuthService
    {
        User? Login(string login, string password);

        bool Register(string login, string firstName, string password);
    }
}
