using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Services.Interfaces
{
    /// <summary>
    /// Контракт сервиса работы со справочником упражнений и групп мышц.
    /// </summary>
    public interface IExerciseService
    {
        List<Exercise> GetAll();

        List<MuscleGroup> GetMuscleGroups();

        Exercise Add(string name, string description, MuscleGroup group);

        void Delete(Exercise exercise);
    }
}