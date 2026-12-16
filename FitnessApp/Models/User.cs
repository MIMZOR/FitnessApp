using System.ComponentModel.DataAnnotations;

namespace FitnessApp.Models
{
    /// <summary>
    /// Зарегистрированный пользователь системы «Фитнес-дневник».
    /// </summary>
    public class User
    {
        public int UserId { get; set; }

        [MaxLength(255)]
        public string Login { get; set; } = string.Empty;

        [MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [MaxLength(255)]
        public string FirstName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public ICollection<WeekPlan> WeekPlans { get; set; } = new List<WeekPlan>();

        public ICollection<WorkoutSession> WorkoutSessions { get; set; } = new List<WorkoutSession>();
    }
}
