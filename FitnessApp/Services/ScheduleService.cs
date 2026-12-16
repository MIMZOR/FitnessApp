using FitnessApp.Data;
using FitnessApp.Models;
using FitnessApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace FitnessApp.Services
{
    /// <summary>
    /// Сервис планирования тренировок: недельные планы, дневные планы и справочник групп мышц.
    /// </summary>
    public class ScheduleService : IScheduleService
    {
        private readonly AppDbContext _context;

        public ScheduleService(AppDbContext context)
        {
            _context = context;
        }

        public List<MuscleGroup> GetMuscleGroups()
        {
            var groups = _context.MuscleGroups.ToList();
            if (!groups.Any())
            {
                _context.MuscleGroups.AddRange(
                    new MuscleGroup { Name = "Грудь", Description = "Грудные мышцы" },
                    new MuscleGroup { Name = "Спина", Description = "Мышцы спины" },
                    new MuscleGroup { Name = "Ноги", Description = "Мышцы ног" },
                    new MuscleGroup { Name = "Руки", Description = "Бицепс и трицепс" }
                );
                _context.SaveChanges();
                groups = _context.MuscleGroups.ToList();
            }
            return groups;
        }

        public (WeekPlan Week, List<DayPlan> Days, int DisplayNumber) GetOrCreateWeek(int userId, DateTime weekStartDate)
        {
            var start = GetMonday(weekStartDate);

            var weekPlan = _context.WeekPlans
                .FirstOrDefault(w => w.UserId == userId && w.WeekStartDate == start);

            if (weekPlan == null)
            {
                weekPlan = new WeekPlan
                {
                    UserId = userId,
                    WeekStartDate = start,
                    WeekNumber = ISOWeek.GetWeekOfYear(start),
                    CreatedAt = DateTime.Now
                };
                _context.WeekPlans.Add(weekPlan);
                _context.SaveChanges();

                string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };
                for (int i = 0; i < 7; i++)
                {
                    _context.DayPlans.Add(new DayPlan
                    {
                        WeekPlanId = weekPlan.WeekPlanId,
                        DayOfWeek = days[i],
                        PlanDate = start.AddDays(i),
                        MuscleGroupId = null,
                        IsRestDay = i >= 5
                    });
                }
                _context.SaveChanges();
            }

            var daysList = _context.DayPlans
                .Include(d => d.MuscleGroup)
                .Where(d => d.WeekPlanId == weekPlan.WeekPlanId)
                .OrderBy(d => d.PlanDate)
                .ToList();

            int displayNumber = (int)((start - GetMonday(DateTime.Today)).TotalDays / 7);

            return (weekPlan, daysList, displayNumber);
        }

        public void SaveDayPlan(DayPlan dayPlan)
        {
            var existing = _context.DayPlans.FirstOrDefault(d => d.DayPlanId == dayPlan.DayPlanId);
            if (existing == null) return;

            existing.Title = dayPlan.Title;
            existing.MuscleGroupId = dayPlan.MuscleGroupId;
            existing.Notes = dayPlan.Notes;
            existing.IsRestDay = dayPlan.IsRestDay;

            _context.SaveChanges();
        }

        private static DateTime GetMonday(DateTime date)
        {
            int diff = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-diff);
        }
    }
}