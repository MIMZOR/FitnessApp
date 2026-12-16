using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessApp.Models;
using FitnessApp.Services.Interfaces;

namespace FitnessApp.ViewModels
{
    /// <summary>
    /// Модель представления главного окна: хранит пользователя, заголовок и текущую страницу,
    /// управляет пунктами бокового меню через команды.
    /// </summary>
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly WorkoutViewModel _workout;
        private readonly ScheduleViewModel _schedule;
        private readonly ExerciseViewModel _exercises;
        private readonly StatisticsViewModel _statistics;
        private readonly ISession _session;
        private readonly INavigationService _navigation;
        private readonly IUserDialogService _dialogs;

        [ObservableProperty] private object? _currentPage;
        [ObservableProperty] private string _pageTitle = "Главная";
        [ObservableProperty] private string _userName = string.Empty;

        public DashboardViewModel(
            WorkoutViewModel workout,
            ScheduleViewModel schedule,
            ExerciseViewModel exercises,
            StatisticsViewModel statistics,
            ISession session,
            INavigationService navigation,
            IUserDialogService dialogs)
        {
            _workout = workout;
            _schedule = schedule;
            _exercises = exercises;
            _statistics = statistics;
            _session = session;
            _navigation = navigation;
            _dialogs = dialogs;
        }

        public void Initialize(User user)
        {
            UserName = user.FirstName;
            PageTitle = "Главная";
            CurrentPage = CreateHome();
        }

        private HomeViewModel CreateHome()
        {
            return new HomeViewModel(UserName, OpenScheduleCommand, OpenWorkoutCommand, OpenExercisesCommand, OpenStatisticsCommand);
        }

        [RelayCommand]
        private void ShowHome()
        {
            PageTitle = "Главная";
            CurrentPage = CreateHome();
        }

        [RelayCommand]
        private void OpenWorkout()
        {
            _workout.Refresh();
            PageTitle = "Тренировка";
            CurrentPage = _workout;
        }

        [RelayCommand]
        private void OpenSchedule()
        {
            PageTitle = "Моё расписание";
            CurrentPage = _schedule;
        }

        [RelayCommand]
        private void OpenStatistics()
        {
            _statistics.Refresh();
            PageTitle = "Статистика";
            CurrentPage = _statistics;
        }

        [RelayCommand]
        private void OpenExercises()
        {
            PageTitle = "Справочник упражнений";
            CurrentPage = _exercises;
        }

        [RelayCommand]
        private void ShowAbout()
        {
            _dialogs.ShowAbout();
        }

        [RelayCommand]
        private void Logout()
        {
            _session.CurrentUser = null;
            _navigation.ShowLogin();
        }
    }
}
