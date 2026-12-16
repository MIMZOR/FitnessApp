namespace FitnessApp.Helpers
{
    /// <summary>
    /// Предоставляет общие правила работы с календарной неделей тренировочного плана.
    /// </summary>
    public static class WeekDateHelper
    {
        /// <summary>
        /// Возвращает дату понедельника недели, содержащей указанную дату.
        /// </summary>
        /// <param name="date">Любая дата внутри недели.</param>
        /// <returns>Дата понедельника той же недели без компоненты времени.</returns>
        public static DateTime GetMonday(DateTime date)
        {
            int offset = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-offset);
        }
    }
}
