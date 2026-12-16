using FitnessApp.Models;

namespace FitnessApp.Services
{
    /// <summary>
    /// Агрегированные показатели завершённых тренировок пользователя.
    /// </summary>
    public sealed class WorkoutStatistics
    {
        public int TotalWorkouts { get; set; }

        public int TotalSets { get; set; }

        public int TotalReps { get; set; }

        public decimal TotalVolume { get; set; }

        public List<MuscleGroupVolume> MuscleGroups { get; set; } = new();
    }

    /// <summary>
    /// Количество подходов и суммарный тоннаж одной группы мышц.
    /// </summary>
    public sealed class MuscleGroupVolume
    {
        public string GroupName { get; set; } = string.Empty;

        public int SetsCount { get; set; }

        public decimal Volume { get; set; }
    }

    /// <summary>
    /// Вычисляет статистику только по завершённым тренировочным сессиям.
    /// </summary>
    public static class WorkoutStatisticsCalculator
    {
        public static WorkoutStatistics Calculate(IEnumerable<WorkoutSession> sessions, IEnumerable<MuscleGroup> groups)
        {
            ArgumentNullException.ThrowIfNull(sessions);
            ArgumentNullException.ThrowIfNull(groups);

            var completed = sessions
                .Where(s => string.Equals(s.Status, "Completed", StringComparison.Ordinal))
                .ToList();
            var allSets = completed.SelectMany(s => s.SetLogs).ToList();
            var muscleGroups = new List<MuscleGroupVolume>();

            foreach (var group in groups)
            {
                var groupSets = allSets
                    .Where(sl => sl.Exercise != null && sl.Exercise.MuscleGroupId == group.MuscleGroupId)
                    .ToList();
                if (groupSets.Count == 0)
                {
                    continue;
                }

                muscleGroups.Add(new MuscleGroupVolume
                {
                    GroupName = group.Name,
                    SetsCount = groupSets.Count,
                    Volume = groupSets.Sum(sl => sl.Weight * sl.Reps)
                });
            }

            return new WorkoutStatistics
            {
                TotalWorkouts = completed.Count,
                TotalSets = allSets.Count,
                TotalReps = allSets.Sum(sl => sl.Reps),
                TotalVolume = allSets.Sum(sl => sl.Weight * sl.Reps),
                MuscleGroups = muscleGroups
            };
        }
    }
}
