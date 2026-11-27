using System;
using System.ComponentModel.DataAnnotations;

namespace FitnessApp.Models
{
    public class SetLog
    {
        public int SetLogId { get; set; }
        public int WorkoutSessionId { get; set; }
        public int SetNumber { get; set; }
        public int Reps { get; set; }
        public decimal Weight { get; set; }
        public int DurationSec { get; set; }
        public decimal DistanceM { get; set; }
        public TimeSpan CompletedAt { get; set; }

        [MaxLength(255)]
        public string Notes { get; set; } = string.Empty;

        public WorkoutSession WorkoutSession { get; set; } = null!;
    }
}