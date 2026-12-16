namespace FitnessApp.Services.States
{
    /// <summary>
    /// Интерфейс состояния тренировки. Определяет, какие действия доступны.
    /// </summary>
    public interface IWorkoutState
    {
        /// <summary>
        /// Признак возможности добавить подход в текущем состоянии.
        /// </summary>
        bool CanAddSet { get; }

        /// <summary>
        /// Признак возможности завершить тренировку в текущем состоянии.
        /// </summary>
        bool CanFinish { get; }

        /// <summary>
        /// Возвращает текст статуса для отображения пользователю.
        /// </summary>
        /// <returns>Локализованное описание состояния тренировки.</returns>
        string GetStatusMessage();
    }
}
