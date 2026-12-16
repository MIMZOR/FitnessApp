using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessApp.Models
{
    /// <summary>
    /// Фактически проведённая пользователем тренировочная сессия.
    /// </summary>
    public class WorkoutSession
    {
        public int WorkoutSessionId { get; set; }

        public int UserId { get; set; }

        public int? DayPlanId { get; set; }

        public DateTime SessionDate { get; set; }

        public TimeSpan StartedAt { get; set; }

        public TimeSpan FinishedAt { get; set; }

        [MaxLength(255)]
        public string Status { get; set; } = string.Empty;

        [MaxLength(255)]
        public string Notes { get; set; } = string.Empty;

        public User User { get; set; } = null!;

        public DayPlan? DayPlan { get; set; }

        public ICollection<SetLog> SetLogs { get; set; } = new List<SetLog>();

        /// <summary>
        /// Локализованное представление статуса тренировки для интерфейса.
        /// </summary>
        [NotMapped]
        public string StatusDisplay => Status switch
        {
            "Active" => "Активна",
            "Completed" => "Завершена",
            _ => Status
        };
    }
}
