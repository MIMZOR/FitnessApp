using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessApp.Models
{
    /// <summary>
    /// Запись об одном выполненном подходе в рамках тренировочной сессии.
    /// </summary>
    public class SetLog
    {
        [Key]
        public int SetLogId { get; set; }

        public int WorkoutSessionId { get; set; }

        public int ExerciseId { get; set; }

        public Exercise? Exercise { get; set; }

        public int SetNumber { get; set; }

        public int Reps { get; set; }

        [Column(TypeName = "decimal(19,0)")]
        public decimal Weight { get; set; }

        public int DurationSec { get; set; }

        [Column(TypeName = "decimal(19,0)")]
        public decimal DistanceM { get; set; }

        public TimeSpan CompletedAt { get; set; }

        [MaxLength(255)]
        public string Notes { get; set; } = string.Empty;

        public WorkoutSession? WorkoutSession { get; set; }

        [NotMapped]
        public decimal Volume => Weight * Reps;
    }
}
