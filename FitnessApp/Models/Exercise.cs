using System.ComponentModel.DataAnnotations;

namespace FitnessApp.Models
{
    /// <summary>
    /// Упражнение из справочника, привязанное к группе мышц.
    /// </summary>
    public class Exercise
    {
        public int ExerciseId { get; set; }

        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        public int MuscleGroupId { get; set; }

        public bool IsCustom { get; set; } = true;

        public MuscleGroup? MuscleGroup { get; set; }
    }
}
