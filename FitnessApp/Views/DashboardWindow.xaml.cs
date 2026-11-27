using System;
using System.Windows;
using FitnessApp.Models;
using FitnessApp.Navigation;
using FitnessApp.ViewModels;
using FitnessApp.Views;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessApp.Views
{
    public partial class DashboardWindow : Window
    {
        private readonly IServiceProvider _provider;

        public DashboardWindow(User user, IServiceProvider provider)
        {
            InitializeComponent();
            _provider = provider;
            DataContext = user;
            PageTitle.Text = "Главная";
            MainContent.Content = new HomeView();
        }

        private void Nav_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Главная";
            MainContent.Content = new HomeView();
        }

        private void StartWorkout_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Тренировка";
            MessageBox.Show("Тренировка в разработке");
        }

        private void Schedule_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Моё расписание";
            MainContent.Content = new ScheduleView
            {
                DataContext = _provider.GetRequiredService<ScheduleViewModel>()
            };
        }

        private void Statistics_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Статистика";
            MessageBox.Show("Статистика в разработке");
        }

        private void Exercises_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Справочник упражнений";
            MainContent.Content = new ExercisesView
            {
                DataContext = _provider.GetRequiredService<ExerciseViewModel>()
            };
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            _provider.GetRequiredService<INavigationService>().ShowLogin();
        }
    }
}