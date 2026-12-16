using System.Globalization;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;

namespace FitnessApp.ViewModels
{
    /// <summary>
    /// Модель представления презентационной стартовой страницы с приветствием и быстрыми действиями.
    /// </summary>
    public partial class HomeViewModel : ObservableObject
    {
        public string UserName { get; }
        public string WelcomeTitle => $"Здравствуйте, {UserName}!";
        public string TodayText => DateTime.Now.ToString("dddd, d MMMM", CultureInfo.GetCultureInfo("ru-RU")).ToUpper(CultureInfo.GetCultureInfo("ru-RU"));
        public ICommand? OpenWorkoutCommand { get; }
        public ICommand? OpenScheduleCommand { get; }
        public ICommand? OpenExercisesCommand { get; }
        public ICommand? OpenStatisticsCommand { get; }

        public HomeViewModel(
            string userName = "",
            ICommand? openScheduleCommand = null,
            ICommand? openWorkoutCommand = null,
            ICommand? openExercisesCommand = null,
            ICommand? openStatisticsCommand = null)
        {
            UserName = userName;
            OpenScheduleCommand = openScheduleCommand;
            OpenWorkoutCommand = openWorkoutCommand;
            OpenExercisesCommand = openExercisesCommand;
            OpenStatisticsCommand = openStatisticsCommand;
        }
    }
}
