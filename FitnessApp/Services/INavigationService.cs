using FitnessApp.Models;
using FitnessApp.ViewModels;
using FitnessApp.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace FitnessApp.Navigation
{
    public interface INavigationService
    {
        void ShowLogin();
        void ShowDashboard(User user);
    }

    public class NavigationService : INavigationService
    {
        private readonly IServiceProvider _provider;
        public NavigationService(IServiceProvider provider) => _provider = provider;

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
            var view = new DashboardWindow(user, _provider);
            view.Show();
            CloseOthers(view);
        }

        private static void CloseOthers(Window keep)
        {
            foreach (var w in Application.Current.Windows.OfType<Window>().ToList())
                if (w != keep) w.Close();
        }
    }
}