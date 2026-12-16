using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using FitnessApp.Models;
using FitnessApp.Services;
using FitnessApp.Services.Interfaces;

namespace FitnessApp.ViewModels
{
    /// <summary>
    /// Модель представления экрана статистики завершённых тренировок.
    /// </summary>
    public partial class StatisticsViewModel : ObservableObject
    {
        private readonly IFitnessFacade _facade;
        private readonly IUserDialogService _dialogs;
        private readonly int _userId;

        public ObservableCollection<WorkoutSession> RecentSessions { get; } = new();
        public ObservableCollection<MuscleGroupStat> MuscleStats { get; } = new();

        [ObservableProperty] private int _totalWorkouts;
        [ObservableProperty] private int _totalSets;
        [ObservableProperty] private int _totalReps;
        [ObservableProperty] private decimal _totalVolume;

        /// <summary>
        /// Создаёт модель представления статистики и выполняет первую загрузку данных.
        /// </summary>
        /// <param name="facade">Фасад операций статистики и тренировок.</param>
        /// <param name="session">Хранилище текущего пользователя.</param>
        /// <param name="dialogs">Сервис пользовательских сообщений.</param>
        public StatisticsViewModel(IFitnessFacade facade, ISession session, IUserDialogService dialogs)
        {
            _facade = facade;
            _dialogs = dialogs;
            _userId = session.CurrentUser?.UserId ?? 0;
            LoadStatistics();
        }

        /// <summary>
        /// Повторно загружает статистику, например после завершения новой тренировки.
        /// </summary>
        public void Refresh()
        {
            LoadStatistics();
        }

        /// <summary>
        /// Загружает сессии и справочник групп, рассчитывает итоги по завершённым тренировкам и обновляет коллекции.
        /// </summary>
        private void LoadStatistics()
        {
            try
            {
                var sessions = _facade.GetUserSessionsForStatistics(_userId);
                var groups = _facade.GetAllMuscleGroups();
                var statistics = WorkoutStatisticsCalculator.Calculate(sessions, groups);

                TotalWorkouts = statistics.TotalWorkouts;
                TotalSets = statistics.TotalSets;
                TotalReps = statistics.TotalReps;
                TotalVolume = statistics.TotalVolume;

                RecentSessions.Clear();
                foreach (var session in sessions.Take(10))
                {
                    RecentSessions.Add(session);
                }

                MuscleStats.Clear();
                foreach (var muscle in statistics.MuscleGroups)
                {
                    MuscleStats.Add(new MuscleGroupStat
                    {
                        GroupName = muscle.GroupName,
                        SetsCount = muscle.SetsCount,
                        Volume = muscle.Volume
                    });
                }
            }
            catch (Exception ex)
            {
                _dialogs.ShowError($"Не удалось рассчитать статистику: {ex.Message}", "Ошибка базы данных");
            }
        }
    }

    /// <summary>
    /// Строка статистики одной группы мышц для отображения в интерфейсе.
    /// </summary>
    public class MuscleGroupStat
    {
        public string GroupName { get; set; } = string.Empty;
        public int SetsCount { get; set; }
        public decimal Volume { get; set; }
    }
}
