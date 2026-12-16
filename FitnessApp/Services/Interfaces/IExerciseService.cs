using FitnessApp.Models;

namespace FitnessApp.Services.Interfaces
{
    /// <summary>
    /// Контракт сервиса работы со справочником упражнений и групп мышц.
    /// </summary>
    public interface IExerciseService
    {
        /// <summary>
        /// Возвращает все упражнения справочника с загруженными группами мышц.
        /// </summary>
        /// <returns>Список упражнений.</returns>
        List<Exercise> GetAll();

        /// <summary>
        /// Возвращает все группы мышц.
        /// </summary>
        /// <returns>Список групп мышц.</returns>
        List<MuscleGroup> GetMuscleGroups();

        /// <summary>
        /// Добавляет пользовательское упражнение после проверки входных данных.
        /// </summary>
        /// <param name="name">Название упражнения.</param>
        /// <param name="description">Описание техники выполнения.</param>
        /// <param name="group">Группа мышц, к которой относится упражнение.</param>
        /// <returns>Созданная запись упражнения.</returns>
        Exercise Add(string name, string description, MuscleGroup group);

        /// <summary>
        /// Удаляет пользовательское упражнение, если оно не используется в исторических подходах.
        /// </summary>
        /// <param name="exercise">Удаляемое упражнение.</param>
        /// <returns>true, если упражнение удалено или уже отсутствует; false для встроенного или используемого упражнения.</returns>
        bool Delete(Exercise exercise);
    }
}
