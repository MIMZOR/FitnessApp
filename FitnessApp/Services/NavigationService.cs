using FitnessApp.Models;
using FitnessApp.Services.Interfaces;
using FitnessApp.ViewModels;
using FitnessApp.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace FitnessApp.Services
{
    /// <summary>
    /// Сервис навигации между окнами приложения: экран входа и главная панель.
    /// </summary>
    public class NavigationService : INavigationService
    {
        private readonly IServiceProvider _provider;

        /// <summary>
        /// Создаёт сервис навигации с контейнером внедрения зависимостей.
        /// </summary>
        /// <param name="provider">Контейнер, из которого разрешаются модели представления окон.</param>
        public NavigationService(IServiceProvider provider)
        {
            _provider = provider;
        }

        /// <summary>
        /// Создаёт окно входа с новой моделью представления и закрывает остальные окна приложения.
        /// </summary>
        public void ShowLogin()
        {
            var view = new LoginView
            {
                DataContext = _provider.GetRequiredService<AuthViewModel>()
            };
            view.Show();
            CloseOthers(view);
        }

        /// <summary>
        /// Создаёт главное окно, инициализирует его модель представления пользователем и закрывает остальные окна.
        /// </summary>
        /// <param name="user">Успешно аутентифицированный пользователь.</param>
        public void ShowDashboard(User user)
        {
            var viewModel = _provider.GetRequiredService<DashboardViewModel>();
            viewModel.Initialize(user);
            var dashboard = new DashboardWindow
            {
                DataContext = viewModel
            };
            dashboard.Show();
            CloseOthers(dashboard);
        }

        /// <summary>
        /// Закрывает все открытые окна приложения, кроме указанного.
        /// </summary>
        /// <param name="keep">Окно, которое должно остаться открытым.</param>
        private static void CloseOthers(Window keep)
        {
            foreach (var w in Application.Current.Windows.OfType<Window>().ToList())
                if (w != keep) w.Close();
        }
    }
}
