using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace FitnessApp.Services
{
    public interface IScheduleService
    {
        List<MuscleGroup> GetMuscleGroups();
        (WeekPlan Week, List<DayPlan> Days, int DisplayNumber) GetOrCreateWeek(int userId, DateTime weekStartDate);
        void SaveDayPlan(DayPlan dayPlan);
    }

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

            // 1. Ищем самую первую неделю пользователя (это будет "Неделя 1")
            var firstWeek = context.WeekPlans
                .Where(w => w.UserId == userId)
                .OrderBy(w => w.WeekStartDate)
                .FirstOrDefault();

            if (firstWeek == null)
            {
                // Если это первый запуск — текущая неделя становится Первой
                firstWeek = CreateWeek(context, userId, weekStartDate);
            }

            // 2. Ищем запрашиваемую неделю, если нет — создаем
            var week = context.WeekPlans
                .FirstOrDefault(w => w.UserId == userId && w.WeekStartDate == weekStartDate);

            if (week == null)
            {
                week = CreateWeek(context, userId, weekStartDate);
            }

            // 3. Вычисляем номер недели (разница в днях делить на 7 + 1)
            int daysDiff = (weekStartDate - firstWeek.WeekStartDate).Days;
            int displayNumber = Math.Max(1, (daysDiff / 7) + 1);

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

        // Вынесено для чистоты кода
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