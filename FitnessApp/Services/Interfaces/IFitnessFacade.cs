using FitnessApp.Models;

namespace FitnessApp.Services.Interfaces
{
    /// <summary>
    /// Контракт фасада операций расписания, тренировочных сессий, подходов и статистики.
    /// </summary>
    public interface IFitnessFacade
    {
        List<DayPlan> GetDaysForCurrentWeek(int userId);

        List<Exercise> GetExercisesByMuscleGroup(int muscleGroupId);

        WorkoutSession GetOrCreateSessionForDay(int userId, int dayPlanId);

        SetLog AddSet(int sessionId, int exerciseId, decimal weight, int reps, int setNumber);

        List<SetLog> GetSetsForSession(int sessionId);

        void CompleteSession(int sessionId);

        List<WorkoutSession> GetUserSessionsForStatistics(int userId);

        List<MuscleGroup> GetAllMuscleGroups();
    }
}
