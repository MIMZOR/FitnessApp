using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using FitnessApp.Models;
using FitnessApp.Services.Facades;
using FitnessApp.Services.Interfaces;

namespace FitnessApp.ViewModels
{
    /// <summary>
    /// Модель представления для экрана статистики тренировок.
    /// </summary>
    public partial class StatisticsViewModel : ObservableObject
    {
        private readonly FitnessFacade _facade;
        private readonly int _userId;

        public ObservableCollection<WorkoutSession> RecentSessions { get; } = new();
        public ObservableCollection<MuscleGroupStat> MuscleStats { get; } = new();

        [ObservableProperty] private int _totalWorkouts;
        [ObservableProperty] private int _totalSets;
        [ObservableProperty] private int _totalReps;
        [ObservableProperty] private decimal _totalVolume;

        public StatisticsViewModel(FitnessFacade facade, ISession session)
        {
            _facade = facade;
            _userId = session.CurrentUser?.UserId ?? 0;
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            var sessions = _facade.GetUserSessionsForStatistics(_userId);
            var groups = _facade.GetAllMuscleGroups();

            TotalWorkouts = sessions.Count;
            TotalSets = sessions.Sum(s => s.SetLogs.Count);
            TotalReps = sessions.Sum(s => s.SetLogs.Sum(sl => sl.Reps));
            TotalVolume = sessions.Sum(s => s.SetLogs.Sum(sl => sl.Weight * sl.Reps));

            RecentSessions.Clear();
            foreach (var session in sessions.Take(10))
            {
                RecentSessions.Add(session);
            }

            MuscleStats.Clear();
            var allSets = sessions.SelectMany(s => s.SetLogs).ToList();

            foreach (var group in groups)
            {
                var setsInGroup = allSets
                    .Where(sl => sl.Exercise != null && sl.Exercise.MuscleGroupId == group.MuscleGroupId)
                    .ToList();

                if (setsInGroup.Any())
                {
                    MuscleStats.Add(new MuscleGroupStat
                    {
                        GroupName = group.Name,
                        SetsCount = setsInGroup.Count,
                        Volume = setsInGroup.Sum(sl => sl.Weight * sl.Reps)
                    });
                }
            }
        }
    }

    public class MuscleGroupStat
    {
        public string GroupName { get; set; } = string.Empty;
        public int SetsCount { get; set; }
        public decimal Volume { get; set; }
    }
}