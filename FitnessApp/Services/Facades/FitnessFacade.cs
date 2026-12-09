using System;
using System.Collections.Generic;
using System.Linq;
using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Services.Facades
{
    public class FitnessFacade
    {
        private readonly AppDbContext _context;

        public FitnessFacade()
        {
            _context = new AppDbContext();
        }

        // --- ЛОГИКА РАСПИСАНИЯ ---
        public List<DayPlan> GetDaysForCurrentWeek(int userId)
        {
            var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + (int)DayOfWeek.Monday);
            var weekPlan = _context.WeekPlans.FirstOrDefault(w => w.UserId == userId && w.WeekStartDate == startOfWeek);

            if (weekPlan == null) return new List<DayPlan>();

            return _context.DayPlans
                .Include(d => d.MuscleGroup)
                .Where(d => d.WeekPlanId == weekPlan.WeekPlanId)
                .OrderBy(d => d.PlanDate)
                .ToList();
        }

        // --- ЛОГИКА УПРАЖНЕНИЙ ---
        public List<Exercise> GetExercisesByMuscleGroup(int muscleGroupId)
        {
            return _context.Exercises
                .Where(e => e.MuscleGroupId == muscleGroupId)
                .ToList();
        }

        // --- ЛОГИКА ТРЕНИРОВКИ ---
        public WorkoutSession GetOrCreateSessionForDay(int userId, int dayPlanId)
        {
            var session = _context.WorkoutSessions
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
                _context.WorkoutSessions.Add(session);
                _context.SaveChanges();
            }
            return session;
        }

        public SetLog AddSet(int sessionId, int exerciseId, int weight, int reps, int setNumber)
        {
            var newSet = new SetLog
            {
                WorkoutSessionId = sessionId,
                ExerciseId = exerciseId,
                SetNumber = setNumber,
                Weight = weight,
                Reps = reps,
                CompletedAt = DateTime.Now.TimeOfDay
            };
            _context.SetLogs.Add(newSet);
            _context.SaveChanges();
            return newSet;
        }

        public List<SetLog> GetSetsForSession(int sessionId)
        {
            return _context.SetLogs
                .Include(s => s.Exercise)
                .Where(s => s.WorkoutSessionId == sessionId)
                .OrderBy(s => s.SetNumber)
                .ToList();
        }

        public void CompleteSession(int sessionId)
        {
            var session = _context.WorkoutSessions.Find(sessionId);
            if (session != null)
            {
                session.Status = "Completed";
                session.FinishedAt = DateTime.Now.TimeOfDay;
                _context.SaveChanges();
            }
        }
    }
}