using System.ComponentModel.DataAnnotations;

namespace FitnessApp.Models
{
    /// <summary>
    /// Группа мышц в справочнике (например, «Грудь», «Спина», «Ноги»).
    /// </summary>
    public class MuscleGroup
    {
        public int MuscleGroupId { get; set; }

        [MaxLength(255)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(255)]
        public string Description { get; set; } = string.Empty;

        public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
    }
}