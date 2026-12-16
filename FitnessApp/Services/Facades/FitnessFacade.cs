using System;
using System.Collections.Generic;
using System.Linq;
using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Services.Facades
{
    /// <summary>
    /// Фасад, объединяющий операции работы с расписанием, упражнениями и тренировками.
    /// Скрывает от моделей представления детали доступа к базе данных (паттерн «Фасад»).
    /// </summary>
    public class FitnessFacade
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;

        public FitnessFacade(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public List<DayPlan> GetDaysForCurrentWeek(int userId)
        {
            using var context = _contextFactory.CreateDbContext();

            var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + (int)DayOfWeek.Monday);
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

        public SetLog AddSet(int sessionId, int exerciseId, int weight, int reps, int setNumber)
        {
            using var context = _contextFactory.CreateDbContext();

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

            var session = context.WorkoutSessions.Find(sessionId);
            if (session != null)
            {
                session.Status = "Completed";
                session.FinishedAt = DateTime.Now.TimeOfDay;
                context.SaveChanges();
            }
        }

        public List<WorkoutSession> GetUserSessionsForStatistics(int userId)
        {
            using var context = _contextFactory.CreateDbContext();

            return context.WorkoutSessions
                .Include(s => s.SetLogs)
                    .ThenInclude(sl => sl.Exercise)
                        .ThenInclude(e => e.MuscleGroup)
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