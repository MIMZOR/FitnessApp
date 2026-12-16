using FitnessApp.Models;
using FitnessApp.ViewModels;
using FitnessApp.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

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