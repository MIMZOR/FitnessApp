using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Services.Interfaces
{
    /// <summary>
    /// Контракт сервиса планирования тренировок.
    /// </summary>
    public interface IScheduleService
    {
        List<MuscleGroup> GetMuscleGroups();

        (WeekPlan Week, List<DayPlan> Days, int DisplayNumber) GetOrCreateWeek(int userId, DateTime weekStartDate);

        void SaveDayPlan(DayPlan dayPlan);
    }
}