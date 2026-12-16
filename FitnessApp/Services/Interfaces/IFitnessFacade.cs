using FitnessApp.Models;

namespace FitnessApp.Services.Interfaces
{
    /// <summary>
    /// Контракт фасада операций расписания, тренировочных сессий, подходов и статистики.
    /// </summary>
    public interface IFitnessFacade
    {
        /// <summary>
        /// Возвращает планы дней текущей календарной недели пользователя.
        /// </summary>
        /// <param name="userId">Идентификатор пользователя.</param>
        /// <returns>Список из семи дней недели или пустой список, если неделя ещё не создана.</returns>
        List<DayPlan> GetDaysForCurrentWeek(int userId);

        /// <summary>
        /// Возвращает упражнения, принадлежащие указанной группе мышц.
        /// </summary>
        /// <param name="muscleGroupId">Идентификатор группы мышц.</param>
        /// <returns>Список упражнений выбранной группы.</returns>
        List<Exercise> GetExercisesByMuscleGroup(int muscleGroupId);

        /// <summary>
        /// Находит активную или завершённую сессию пользователя на указанный день и дату либо создаёт новую активную сессию.
        /// </summary>
        /// <param name="userId">Идентификатор пользователя.</param>
        /// <param name="dayPlanId">Идентификатор плана дня.</param>
        /// <returns>Существующая или вновь созданная тренировочная сессия.</returns>
        WorkoutSession GetOrCreateSessionForDay(int userId, int dayPlanId);

        /// <summary>
        /// Добавляет подход в активную тренировочную сессию после проверки состояния сессии и параметров подхода.
        /// </summary>
        /// <param name="sessionId">Идентификатор тренировочной сессии.</param>
        /// <param name="exerciseId">Идентификатор упражнения.</param>
        /// <param name="weight">Вес в килограммах; неотрицательное значение.</param>
        /// <param name="reps">Количество повторений; положительное значение.</param>
        /// <param name="setNumber">Порядковый номер подхода.</param>
        /// <returns>Сохранённая запись подхода.</returns>
        SetLog AddSet(int sessionId, int exerciseId, decimal weight, int reps, int setNumber);

        /// <summary>
        /// Возвращает выполненные подходы указанной сессии с загруженными упражнениями.
        /// </summary>
        /// <param name="sessionId">Идентификатор тренировочной сессии.</param>
        /// <returns>Подходы, упорядоченные по номеру.</returns>
        List<SetLog> GetSetsForSession(int sessionId);

        /// <summary>
        /// Завершает активную сессию, фиксируя статус Completed и время окончания.
        /// </summary>
        /// <param name="sessionId">Идентификатор тренировочной сессии.</param>
        void CompleteSession(int sessionId);

        /// <summary>
        /// Загружает все тренировочные сессии пользователя для расчёта статистики.
        /// </summary>
        /// <param name="userId">Идентификатор пользователя.</param>
        /// <returns>Сессии с подходами, упражнениями и группами мышц, упорядоченные по убыванию даты.</returns>
        List<WorkoutSession> GetUserSessionsForStatistics(int userId);

        /// <summary>
        /// Возвращает справочник групп мышц.
        /// </summary>
        /// <returns>Все группы мышц из базы данных.</returns>
        List<MuscleGroup> GetAllMuscleGroups();
    }
}
