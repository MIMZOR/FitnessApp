using FitnessApp.Models;

namespace FitnessApp.Services
{
    /// <summary>
    /// Агрегированные показатели завершённых тренировок пользователя.
    /// </summary>
    public sealed class WorkoutStatistics
    {
        /// <summary>
        /// Количество завершённых тренировочных сессий.
        /// </summary>
        public int TotalWorkouts { get; init; }

        /// <summary>
        /// Общее количество подходов в завершённых тренировках.
        /// </summary>
        public int TotalSets { get; init; }

        /// <summary>
        /// Общее количество повторений в завершённых тренировках.
        /// </summary>
        public int TotalReps { get; init; }

        /// <summary>
        /// Суммарный тоннаж (вес, умноженный на повторения) в килограммах.
        /// </summary>
        public decimal TotalVolume { get; init; }

        /// <summary>
        /// Показатели по группам мышц, в которых есть хотя бы один выполненный подход.
        /// </summary>
        public IReadOnlyList<MuscleGroupVolume> MuscleGroups { get; init; } = Array.Empty<MuscleGroupVolume>();
    }

    /// <summary>
    /// Количество подходов и суммарный тоннаж одной группы мышц.
    /// </summary>
    public sealed class MuscleGroupVolume
    {
        /// <summary>
        /// Название группы мышц.
        /// </summary>
        public string GroupName { get; init; } = string.Empty;

        /// <summary>
        /// Количество выполненных подходов группы.
        /// </summary>
        public int SetsCount { get; init; }

        /// <summary>
        /// Суммарный тоннаж группы в килограммах.
        /// </summary>
        public decimal Volume { get; init; }
    }

    /// <summary>
    /// Вычисляет статистику только по завершённым тренировочным сессиям.
    /// </summary>
    public static class WorkoutStatisticsCalculator
    {
        /// <summary>
        /// Рассчитывает итоговые показатели и распределение объёма по группам мышц.
        /// </summary>
        /// <param name="sessions">Все сессии пользователя, включая активные.</param>
        /// <param name="groups">Справочник групп мышц для формирования строк статистики.</param>
        /// <returns>Агрегированные показатели завершённых тренировок.</returns>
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
