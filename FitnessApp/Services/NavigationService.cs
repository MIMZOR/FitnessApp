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

        public NavigationService(IServiceProvider provider)
        {
            _provider = provider;
        }

        public void ShowLogin()
        {
            var view = new LoginView
            {
                DataContext = _provider.GetRequiredService<AuthViewModel>()
            };
            view.Show();
            CloseOthers(view);
        }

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

        private static void CloseOthers(Window keep)
        {
            foreach (var w in Application.Current.Windows.OfType<Window>().ToList())
                if (w != keep) w.Close();
        }
    }
}
