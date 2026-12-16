using FitnessApp.Data;
using FitnessApp.Helpers;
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

        /// <summary>
        /// Создаёт сервис расписания с внедрённым контекстом базы данных.
        /// </summary>
        /// <param name="context">Контекст EF Core для работы с планами тренировок.</param>
        public ScheduleService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Возвращает справочник групп мышц, при необходимости заполняя его начальными значениями.
        /// </summary>
        /// <returns>Список групп мышц.</returns>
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

        /// <summary>
        /// Находит недельный план пользователя или создаёт его вместе с семью планами дней.
        /// </summary>
        /// <param name="userId">Идентификатор пользователя.</param>
        /// <param name="weekStartDate">Любая дата выбранной недели; нормализуется к понедельнику.</param>
        /// <returns>Недельный план, список его дней и смещение номера недели относительно текущей.</returns>
        public (WeekPlan Week, List<DayPlan> Days, int DisplayNumber) GetOrCreateWeek(int userId, DateTime weekStartDate)
        {
            var start = WeekDateHelper.GetMonday(weekStartDate);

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

            int displayNumber = (int)((start - WeekDateHelper.GetMonday(DateTime.Today)).TotalDays / 7);

            return (weekPlan, daysList, displayNumber);
        }

        /// <summary>
        /// Сохраняет название, группу мышц, заметки и признак отдыха существующего плана дня.
        /// </summary>
        /// <param name="dayPlan">План дня с изменёнными значениями.</param>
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
    }
}
