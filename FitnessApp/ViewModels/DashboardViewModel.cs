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

        /// <summary>
        /// Создаёт модель представления главного окна с внедрёнными страницами и сервисами навигации.
        /// </summary>
        /// <param name="workout">Модель представления тренировки.</param>
        /// <param name="schedule">Модель представления расписания.</param>
        /// <param name="exercises">Модель представления справочника упражнений.</param>
        /// <param name="statistics">Модель представления статистики.</param>
        /// <param name="session">Хранилище текущего пользователя.</param>
        /// <param name="navigation">Сервис перехода между окнами.</param>
        /// <param name="dialogs">Сервис пользовательских сообщений и окна «О проекте».</param>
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

        /// <summary>
        /// Инициализирует главное окно данными вошедшего пользователя и открывает стартовую страницу.
        /// </summary>
        /// <param name="user">Пользователь, успешно прошедший аутентификацию.</param>
        public void Initialize(User user)
        {
            UserName = user.FirstName;
            PageTitle = "Главная";
            CurrentPage = new HomeViewModel();
        }

        /// <summary>
        /// Открывает стартовую страницу главного окна.
        /// </summary>
        [RelayCommand]
        private void ShowHome()
        {
            PageTitle = "Главная";
            CurrentPage = new HomeViewModel();
        }

        /// <summary>
        /// Обновляет расписание и открывает страницу тренировки.
        /// </summary>
        [RelayCommand]
        private void OpenWorkout()
        {
            _workout.Refresh();
            PageTitle = "Тренировка";
            CurrentPage = _workout;
        }

        /// <summary>
        /// Открывает страницу недельного расписания.
        /// </summary>
        [RelayCommand]
        private void OpenSchedule()
        {
            PageTitle = "Моё расписание";
            CurrentPage = _schedule;
        }

        /// <summary>
        /// Обновляет показатели и открывает страницу статистики.
        /// </summary>
        [RelayCommand]
        private void OpenStatistics()
        {
            _statistics.Refresh();
            PageTitle = "Статистика";
            CurrentPage = _statistics;
        }

        /// <summary>
        /// Открывает страницу справочника упражнений.
        /// </summary>
        [RelayCommand]
        private void OpenExercises()
        {
            PageTitle = "Справочник упражнений";
            CurrentPage = _exercises;
        }

        /// <summary>
        /// Открывает модальное окно со сведениями о курсовом проекте.
        /// </summary>
        [RelayCommand]
        private void ShowAbout()
        {
            _dialogs.ShowAbout();
        }

        /// <summary>
        /// Завершает сеанс пользователя и возвращает окно входа.
        /// </summary>
        [RelayCommand]
        private void Logout()
        {
            _session.CurrentUser = null;
            _navigation.ShowLogin();
        }
    }
}
