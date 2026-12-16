using FitnessApp.Data;
using FitnessApp.Helpers;
using FitnessApp.Models;
using FitnessApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Services.Facades
{
    /// <summary>
    /// Фасад, объединяющий операции работы с расписанием, упражнениями, тренировками и статистикой.
    /// Скрывает от моделей представления детали доступа к базе данных (паттерн «Фасад»).
    /// </summary>
    public class FitnessFacade : IFitnessFacade
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;

        public FitnessFacade(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public List<DayPlan> GetDaysForCurrentWeek(int userId)
        {
            using var context = _contextFactory.CreateDbContext();

            var startOfWeek = WeekDateHelper.GetMonday(DateTime.Today);
            var weekPlan = context.WeekPlans.FirstOrDefault(w => w.UserId == userId && w.WeekStartDate == startOfWeek);

            if (weekPlan == null) return new List<DayPlan>();

            return context.DayPlans
                .Include(d => d.MuscleGroup)
                .Where(d => d.WeekPlanId == weekPlan.WeekPlanId)
                .OrderBy(d => d.PlanDate)
                .ToList();
        }

        public List<Exercise> GetExercisesByMuscleGroup(int muscleGroupId)
        {
            using var context = _contextFactory.CreateDbContext();

            return context.Exercises
                .Where(e => e.MuscleGroupId == muscleGroupId)
                .ToList();
        }

        public WorkoutSession GetOrCreateSessionForDay(int userId, int dayPlanId)
        {
            using var context = _contextFactory.CreateDbContext();

            var session = context.WorkoutSessions
                .FirstOrDefault(s => s.UserId == userId && s.DayPlanId == dayPlanId && s.SessionDate.Date == DateTime.Today);

            if (session == null)
            {
                session = new WorkoutSession
                {
                    UserId = userId,
                    DayPlanId = dayPlanId,
                    SessionDate = DateTime.Today,
                    StartedAt = DateTime.Now.TimeOfDay,
                    Status = "Active"
                };
                context.WorkoutSessions.Add(session);
                context.SaveChanges();
            }
            return session;
        }

        public SetLog AddSet(int sessionId, int exerciseId, decimal weight, int reps, int setNumber)
        {
            if (!ValidationHelper.ValidateWorkoutSet(weight, reps, out string error))
            {
                throw new ArgumentException(error);
            }
            if (setNumber <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(setNumber), "Номер подхода должен быть положительным.");
            }

            using var context = _contextFactory.CreateDbContext();
            var session = context.WorkoutSessions.FirstOrDefault(s => s.WorkoutSessionId == sessionId)
                ?? throw new InvalidOperationException("Тренировочная сессия не найдена.");
            if (!string.Equals(session.Status, "Active", StringComparison.Ordinal))
            {
                throw new InvalidOperationException("Нельзя добавить подход в завершённую тренировку.");
            }
            if (!context.Exercises.Any(e => e.ExerciseId == exerciseId))
            {
                throw new InvalidOperationException("Выбранное упражнение не найдено в справочнике.");
            }

            var newSet = new SetLog
            {
                WorkoutSessionId = sessionId,
                ExerciseId = exerciseId,
                SetNumber = setNumber,
                Weight = weight,
                Reps = reps,
                CompletedAt = DateTime.Now.TimeOfDay
            };
            context.SetLogs.Add(newSet);
            context.SaveChanges();
            return newSet;
        }

        public List<SetLog> GetSetsForSession(int sessionId)
        {
            using var context = _contextFactory.CreateDbContext();

            return context.SetLogs
                .Include(s => s.Exercise)
                .Where(s => s.WorkoutSessionId == sessionId)
                .OrderBy(s => s.SetNumber)
                .ToList();
        }

        public void CompleteSession(int sessionId)
        {
            using var context = _contextFactory.CreateDbContext();

            var session = context.WorkoutSessions.Find(sessionId)
                ?? throw new InvalidOperationException("Тренировочная сессия не найдена.");
            if (string.Equals(session.Status, "Completed", StringComparison.Ordinal))
            {
                return;
            }

            session.Status = "Completed";
            session.FinishedAt = DateTime.Now.TimeOfDay;
            context.SaveChanges();
        }

        public List<WorkoutSession> GetUserSessionsForStatistics(int userId)
        {
            using var context = _contextFactory.CreateDbContext();

            return context.WorkoutSessions
                .Include(s => s.SetLogs)
                    .ThenInclude(sl => sl.Exercise)
                        .ThenInclude(e => e!.MuscleGroup)
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.SessionDate)
                .ToList();
        }

        public List<MuscleGroup> GetAllMuscleGroups()
        {
            using var context = _contextFactory.CreateDbContext();

            return context.MuscleGroups.ToList();
        }
    }
}
