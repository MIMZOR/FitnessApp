using FitnessApp.Models;

namespace FitnessApp.Services.Interfaces
{
    /// <summary>
    /// Контракт сервиса навигации между окнами приложения.
    /// </summary>
    public interface INavigationService
    {
        /// <summary>
        /// Открывает окно входа и закрывает остальные окна приложения.
        /// </summary>
        void ShowLogin();

        /// <summary>
        /// Открывает главное окно для указанного пользователя и закрывает остальные окна.
        /// </summary>
        /// <param name="user">Успешно аутентифицированный пользователь.</param>
        void ShowDashboard(User user);
    }
}
