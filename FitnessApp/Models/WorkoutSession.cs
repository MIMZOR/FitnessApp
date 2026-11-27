using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FitnessApp.Models
{
    public class WorkoutSession
    {
        public int WorkoutSessionId { get; set; }
        public int UserId { get; set; }
        public int DayPlanId { get; set; }
        public DateTime SessionDate { get; set; }
        public TimeSpan StartedAt { get; set; }
        public TimeSpan FinishedAt { get; set; }

        [MaxLength(255)]
        public string Status { get; set; } = string.Empty;

        [MaxLength(255)]
        public string Notes { get; set; } = string.Empty;

        public DayPlan DayPlan { get; set; } = null!;
        public ICollection<SetLog> SetLogs { get; set; } = new List<SetLog>();
    }
}