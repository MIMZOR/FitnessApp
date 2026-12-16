using FitnessApp.Data;
using FitnessApp.Helpers;
using FitnessApp.Models;
using FitnessApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Services
{
    /// <summary>
    /// Сервис работы со справочником упражнений и групп мышц.
    /// </summary>
    public class ExerciseService : IExerciseService
    {
        private readonly IDbContextFactory<AppDbContext> _factory;

        public ExerciseService(IDbContextFactory<AppDbContext> factory)
        {
            _factory = factory;
        }

        public List<Exercise> GetAll()
        {
            using var context = _factory.CreateDbContext();
            return context.Exercises.Include(e => e.MuscleGroup).ToList();
        }

        public List<MuscleGroup> GetMuscleGroups()
        {
            using var context = _factory.CreateDbContext();
            return context.MuscleGroups.ToList();
        }

        public Exercise Add(string name, string description, MuscleGroup group)
        {
            using var context = _factory.CreateDbContext();
            var existing = context.Exercises.AsNoTracking().ToList();
            if (!ValidationHelper.ValidateExercise(name, description, existing, out string error))
            {
                throw new ArgumentException(error);
            }
            if (group == null || !context.MuscleGroups.Any(g => g.MuscleGroupId == group.MuscleGroupId))
            {
                throw new ArgumentException("Выберите существующую группу мышц.", nameof(group));
            }

            var exercise = new Exercise
            {
                Name = name.Trim(),
                Description = (description ?? string.Empty).Trim(),
                MuscleGroupId = group.MuscleGroupId,
                IsCustom = true
            };
            context.Exercises.Add(exercise);
            context.SaveChanges();
            exercise.MuscleGroup = group;
            return exercise;
        }

        public bool Delete(Exercise exercise)
        {
            using var context = _factory.CreateDbContext();
            var existing = context.Exercises.FirstOrDefault(e => e.ExerciseId == exercise.ExerciseId);
            if (existing == null)
            {
                return true;
            }
            if (!existing.IsCustom || context.SetLogs.Any(s => s.ExerciseId == existing.ExerciseId))
            {
                return false;
            }

            context.Exercises.Remove(existing);
            context.SaveChanges();
            return true;
        }
    }
}
