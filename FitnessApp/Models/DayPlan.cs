using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessApp.Models
{
    /// <summary>
    /// План тренировки на один день недели в рамках недельного плана.
    /// </summary>
    public partial class DayPlan : ObservableObject
    {
        private int _dayPlanId;
        public int DayPlanId { get => _dayPlanId; set => SetProperty(ref _dayPlanId, value); }

        private int _weekPlanId;
        public int WeekPlanId { get => _weekPlanId; set => SetProperty(ref _weekPlanId, value); }

        private string _dayOfWeek = string.Empty;
        public string DayOfWeek { get => _dayOfWeek; set => SetProperty(ref _dayOfWeek, value); }

        private DateTime _planDate;
        public DateTime PlanDate { get => _planDate; set => SetProperty(ref _planDate, value); }

        private int? _muscleGroupId;
        public int? MuscleGroupId
        {
            get => _muscleGroupId;
            set
            {
                if (SetProperty(ref _muscleGroupId, value))
                    OnPropertyChanged(nameof(IsEmpty));
            }
        }

        private string _title = string.Empty;
        [MaxLength(100)]
        public string Title
        {
            get => _title;
            set
            {
                if (SetProperty(ref _title, value))
                    OnPropertyChanged(nameof(IsEmpty));
            }
        }

        private string _notes = string.Empty;
        [MaxLength(1000)]
        public string Notes { get => _notes; set => SetProperty(ref _notes, value); }

        private bool _isRestDay;
        public bool IsRestDay
        {
            get => _isRestDay;
            set
            {
                if (SetProperty(ref _isRestDay, value))
                    OnPropertyChanged(nameof(IsEmpty));
            }
        }

        private MuscleGroup? _muscleGroup;
        public MuscleGroup? MuscleGroup
        {
            get => _muscleGroup;
            set
            {
                if (SetProperty(ref _muscleGroup, value))
                {
                    MuscleGroupId = value?.MuscleGroupId;
                }
            }
        }

        public WeekPlan? WeekPlan { get; set; }
        public ICollection<WorkoutSession> WorkoutSessions { get; set; } = new List<WorkoutSession>();

        [NotMapped]
        public string FullDayOfWeek => DayOfWeek switch
        {
            "Пн" => "Понедельник",
            "Вт" => "Вторник",
            "Ср" => "Среда",
            "Чт" => "Четверг",
            "Пт" => "Пятница",
            "Сб" => "Суббота",
            "Вс" => "Воскресенье",
            _ => DayOfWeek
        };

        [NotMapped]
        public bool IsEmpty => !IsRestDay && string.IsNullOrWhiteSpace(Title) && !MuscleGroupId.HasValue;

        [NotMapped]
        public bool IsToday => PlanDate.Date == DateTime.Today;
    }
}
