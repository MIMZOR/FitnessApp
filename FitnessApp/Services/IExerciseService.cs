using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace FitnessApp.Services
{
    public interface IExerciseService
    {
        List<Exercise> GetAll();
        List<MuscleGroup> GetMuscleGroups();
        Exercise Add(string name, string description, MuscleGroup group);
        void Delete(Exercise exercise);
    }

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
            exercise.MuscleGroup = group; // только для UI-биндинга, context уже закрыт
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