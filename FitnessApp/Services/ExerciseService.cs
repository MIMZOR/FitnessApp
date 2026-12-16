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

        /// <summary>
        /// Создаёт сервис справочника упражнений с фабрикой контекстов базы данных.
        /// </summary>
        /// <param name="factory">Фабрика короткоживущих контекстов EF Core.</param>
        public ExerciseService(IDbContextFactory<AppDbContext> factory)
        {
            _factory = factory;
        }

        /// <summary>
        /// Возвращает все упражнения справочника с загруженными группами мышц.
        /// </summary>
        /// <returns>Список упражнений.</returns>
        public List<Exercise> GetAll()
        {
            using var context = _factory.CreateDbContext();
            return context.Exercises.Include(e => e.MuscleGroup).ToList();
        }

        /// <summary>
        /// Возвращает все группы мышц.
        /// </summary>
        /// <returns>Список групп мышц.</returns>
        public List<MuscleGroup> GetMuscleGroups()
        {
            using var context = _factory.CreateDbContext();
            return context.MuscleGroups.ToList();
        }

        /// <summary>
        /// Добавляет пользовательское упражнение после проверки длины, непустоты и уникальности названия.
        /// </summary>
        /// <param name="name">Название упражнения.</param>
        /// <param name="description">Описание техники выполнения.</param>
        /// <param name="group">Группа мышц, к которой относится упражнение.</param>
        /// <returns>Созданная запись упражнения.</returns>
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

        /// <summary>
        /// Удаляет пользовательское упражнение, только если на него не ссылаются исторические подходы.
        /// </summary>
        /// <param name="exercise">Удаляемое упражнение.</param>
        /// <returns>true, если упражнение удалено или уже отсутствует; false для встроенного или используемого упражнения.</returns>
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
