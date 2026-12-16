namespace FitnessApp.Helpers
{
    /// <summary>
    /// Предоставляет общие правила работы с календарной неделей тренировочного плана.
    /// </summary>
    public static class WeekDateHelper
    {
        public static DateTime GetMonday(DateTime date)
        {
            int offset = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-offset);
        }

        public static int GetWeekNumber(DateTime registrationDate, DateTime weekDate)
        {
            DateTime firstWeekStart = GetMonday(registrationDate);
            DateTime targetWeekStart = GetMonday(weekDate);
            int number = (int)((targetWeekStart - firstWeekStart).TotalDays / 7) + 1;
            if (number < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(weekDate), "Неделя не может предшествовать неделе регистрации пользователя.");
            }
            return number;
        }
    }
}
