namespace FitnessApp.Models
{
    /// <summary>
    /// Упражнение из справочника, привязанное к группе мышц.
    /// </summary>
    public class Exercise
    {
        public int ExerciseId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int MuscleGroupId { get; set; }

        public bool IsCustom { get; set; } = true;

        public MuscleGroup? MuscleGroup { get; set; }
    }
}