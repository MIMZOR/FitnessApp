namespace FitnessApp.Services.States
{
    /// <summary>
    /// Интерфейс состояния тренировки. Определяет, какие действия доступны.
    /// </summary>
    public interface IWorkoutState
    {
        bool CanAddSet { get; }

        bool CanFinish { get; }

        string GetStatusMessage();
    }
}
