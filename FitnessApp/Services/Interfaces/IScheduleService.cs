using FitnessApp.Models;

namespace FitnessApp.Services.Interfaces
{
    /// <summary>
    /// Контракт сервиса планирования тренировок.
    /// </summary>
    public interface IScheduleService
    {
        /// <summary>
        /// Возвращает справочник групп мышц, при необходимости заполняя его начальными значениями.
        /// </summary>
        /// <returns>Список групп мышц.</returns>
        List<MuscleGroup> GetMuscleGroups();

        /// <summary>
        /// Находит недельный план пользователя или создаёт его вместе с семью планами дней.
        /// </summary>
        /// <param name="userId">Идентификатор пользователя.</param>
        /// <param name="weekStartDate">Любая дата выбранной недели; будет нормализована к понедельнику.</param>
        /// <returns>Недельный план, список его дней и смещение номера недели относительно текущей.</returns>
        (WeekPlan Week, List<DayPlan> Days, int DisplayNumber) GetOrCreateWeek(int userId, DateTime weekStartDate);

        /// <summary>
        /// Сохраняет название, группу мышц, заметки и признак отдыха для существующего плана дня.
        /// </summary>
        /// <param name="dayPlan">План дня с изменёнными значениями.</param>
        void SaveDayPlan(DayPlan dayPlan);
    }
}
