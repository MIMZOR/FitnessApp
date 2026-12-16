using System.ComponentModel.DataAnnotations;

namespace FitnessApp.Models
{
    /// <summary>
    /// План тренировок пользователя на одну неделю.
    /// </summary>
    public class WeekPlan
    {
        public int WeekPlanId { get; set; }

        public int UserId { get; set; }

        public DateTime WeekStartDate { get; set; }

        public int WeekNumber { get; set; }

        [MaxLength(255)]
        public string Notes { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public User User { get; set; } = null!;
        public ICollection<DayPlan> DayPlans { get; set; } = new List<DayPlan>();
    }
}