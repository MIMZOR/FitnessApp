using FitnessApp.Models;

namespace FitnessApp.Services.Interfaces
{
    /// <summary>
    /// Контракт сервиса навигации между окнами приложения.
    /// </summary>
    public interface INavigationService
    {
        void ShowLogin();

        void ShowDashboard(User user);
    }
}
