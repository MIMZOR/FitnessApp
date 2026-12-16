using FitnessApp.Models;
using FitnessApp.Services.Interfaces;
using FitnessApp.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace FitnessApp.Views
{
    /// <summary>
    /// Главное окно приложения: боковое меню навигации и рабочая область,
    /// в которую загружаются страницы.
    /// </summary>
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
            MainContent.Content = new WorkoutView
            {
                DataContext = _provider.GetRequiredService<WorkoutViewModel>()
            };
        }

        private void Schedule_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Моё расписание";
            MainContent.Content = new ScheduleView
            {
                DataContext = _provider.GetRequiredService<ScheduleViewModel>()
            };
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

        public void NavigateToStatistics()
        {
            PageTitle.Text = "Статистика";
            MainContent.Content = new StatisticsView
            {
                DataContext = _provider.GetRequiredService<StatisticsViewModel>()
            };
        }

        public void NavigateToWorkout()
        {
            PageTitle.Text = "Тренировка";
            MainContent.Content = new WorkoutView
            {
                DataContext = _provider.GetRequiredService<WorkoutViewModel>()
            };
        }

        public void NavigateToExercises()
        {
            PageTitle.Text = "Справочник упражнений";
            MainContent.Content = new ExercisesView
            {
                DataContext = _provider.GetRequiredService<ExerciseViewModel>()
            };
        }

        private void Statistics_Click(object sender, RoutedEventArgs e)
        {
            NavigateToStatistics();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            new AboutWindow { Owner = this }.ShowDialog();
        }
    }
}