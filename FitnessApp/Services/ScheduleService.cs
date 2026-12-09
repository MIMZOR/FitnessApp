using FitnessApp.Data;
using FitnessApp.Models;
using FitnessApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly IDbContextFactory<AppDbContext> _factory;
        public ScheduleService(IDbContextFactory<AppDbContext> factory) => _factory = factory;

        public List<MuscleGroup> GetMuscleGroups()
        {
            using var context = _factory.CreateDbContext();
            return context.MuscleGroups.ToList();
        }

        public (WeekPlan Week, List<DayPlan> Days, int DisplayNumber) GetOrCreateWeek(int userId, DateTime weekStartDate)
        {
            using var context = _factory.CreateDbContext();

            var firstWeek = context.WeekPlans
                .Where(w => w.UserId == userId)
                .OrderBy(w => w.WeekStartDate)
                .FirstOrDefault();

            if (firstWeek == null)
            {
                firstWeek = CreateWeek(context, userId, weekStartDate);
            }

            var week = context.WeekPlans
                .FirstOrDefault(w => w.UserId == userId && w.WeekStartDate == weekStartDate);

            if (week == null)
            {
                week = CreateWeek(context, userId, weekStartDate);
            }

            int daysDiff = (weekStartDate - firstWeek.WeekStartDate).Days;
            int displayNumber = Math.Max(1, daysDiff / 7 + 1);

            var days = context.DayPlans
                .Include(d => d.MuscleGroup)
                .Where(d => d.WeekPlanId == week.WeekPlanId)
                .OrderBy(d => d.PlanDate)
                .ToList();

            return (week, days, displayNumber);
        }

        public void SaveDayPlan(DayPlan dayPlan)
        {
            using var context = _factory.CreateDbContext();
            var existing = context.DayPlans.FirstOrDefault(d => d.DayPlanId == dayPlan.DayPlanId);
            if (existing == null) return;

            existing.Title = dayPlan.Title;
            existing.MuscleGroupId = dayPlan.MuscleGroupId;
            existing.IsRestDay = dayPlan.IsRestDay;
            existing.Notes = dayPlan.Notes;
            context.SaveChanges();
        }

        private WeekPlan CreateWeek(AppDbContext context, int userId, DateTime weekStartDate)
        {
            var week = new WeekPlan
            {
                UserId = userId,
                WeekStartDate = weekStartDate,
                WeekNumber = 1
            };
            context.WeekPlans.Add(week);
            context.SaveChanges();

            string[] dayNames = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };
            for (int i = 0; i < 7; i++)
            {
                context.DayPlans.Add(new DayPlan
                {
                    WeekPlanId = week.WeekPlanId,
                    DayOfWeek = dayNames[i],
                    PlanDate = weekStartDate.AddDays(i)
                });
            }
            context.SaveChanges();
            return week;
        }
    }
}
