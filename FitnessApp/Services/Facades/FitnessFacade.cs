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

        /// <summary>
        /// Создаёт фасад с фабрикой короткоживущих контекстов базы данных.
        /// </summary>
        /// <param name="contextFactory">Фабрика контекстов EF Core.</param>
        public FitnessFacade(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        /// <summary>
        /// Возвращает планы дней текущей календарной недели пользователя.
        /// </summary>
        /// <param name="userId">Идентификатор пользователя.</param>
        /// <returns>Список из семи дней недели или пустой список, если неделя ещё не создана.</returns>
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

        /// <summary>
        /// Возвращает упражнения, принадлежащие указанной группе мышц.
        /// </summary>
        /// <param name="muscleGroupId">Идентификатор группы мышц.</param>
        /// <returns>Список упражнений выбранной группы.</returns>
        public List<Exercise> GetExercisesByMuscleGroup(int muscleGroupId)
        {
            using var context = _contextFactory.CreateDbContext();

            return context.Exercises
                .Where(e => e.MuscleGroupId == muscleGroupId)
                .ToList();
        }

        /// <summary>
        /// Находит сессию пользователя на указанный день и дату либо создаёт новую активную сессию.
        /// </summary>
        /// <param name="userId">Идентификатор пользователя.</param>
        /// <param name="dayPlanId">Идентификатор плана дня.</param>
        /// <returns>Существующая или вновь созданная тренировочная сессия.</returns>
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

        /// <summary>
        /// Добавляет подход в активную сессию после проверки её статуса, существования упражнения и параметров подхода.
        /// </summary>
        /// <param name="sessionId">Идентификатор тренировочной сессии.</param>
        /// <param name="exerciseId">Идентификатор упражнения.</param>
        /// <param name="weight">Вес в килограммах; неотрицательное значение.</param>
        /// <param name="reps">Количество повторений; положительное значение.</param>
        /// <param name="setNumber">Порядковый номер подхода.</param>
        /// <returns>Сохранённая запись подхода.</returns>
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

        /// <summary>
        /// Возвращает выполненные подходы указанной сессии с загруженными упражнениями.
        /// </summary>
        /// <param name="sessionId">Идентификатор тренировочной сессии.</param>
        /// <returns>Подходы, упорядоченные по номеру.</returns>
        public List<SetLog> GetSetsForSession(int sessionId)
        {
            using var context = _contextFactory.CreateDbContext();

            return context.SetLogs
                .Include(s => s.Exercise)
                .Where(s => s.WorkoutSessionId == sessionId)
                .OrderBy(s => s.SetNumber)
                .ToList();
        }

        /// <summary>
        /// Завершает активную сессию, фиксируя статус Completed и время окончания; повторное завершение не изменяет запись.
        /// </summary>
        /// <param name="sessionId">Идентификатор тренировочной сессии.</param>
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

        /// <summary>
        /// Загружает все тренировочные сессии пользователя для расчёта статистики.
        /// </summary>
        /// <param name="userId">Идентификатор пользователя.</param>
        /// <returns>Сессии с подходами, упражнениями и группами мышц, упорядоченные по убыванию даты.</returns>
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

        /// <summary>
        /// Возвращает справочник групп мышц.
        /// </summary>
        /// <returns>Все группы мышц из базы данных.</returns>
        public List<MuscleGroup> GetAllMuscleGroups()
        {
            using var context = _contextFactory.CreateDbContext();

            return context.MuscleGroups.ToList();
        }
    }
}
