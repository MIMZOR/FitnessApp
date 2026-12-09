using FitnessApp.Models;
using FitnessApp.ViewModels;
using FitnessApp.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace FitnessApp.Services.Interfaces
{
    public interface INavigationService
    {
        void ShowLogin();
        void ShowDashboard(User user);
    }
}