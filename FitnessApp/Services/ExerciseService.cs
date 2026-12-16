using FitnessApp.Data;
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

        public ExerciseService(IDbContextFactory<AppDbContext> factory) => _factory = factory;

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
            var exercise = new Exercise
            {
                Name = name,
                Description = description,
                MuscleGroupId = group.MuscleGroupId,
                IsCustom = true
            };
            context.Exercises.Add(exercise);
            context.SaveChanges();
            exercise.MuscleGroup = group;
            return exercise;
        }

        public void Delete(Exercise exercise)
        {
            using var context = _factory.CreateDbContext();
            var existing = context.Exercises.FirstOrDefault(e => e.ExerciseId == exercise.ExerciseId);
            if (existing == null) return;
            context.Exercises.Remove(existing);
            context.SaveChanges();
        }
    }
}
