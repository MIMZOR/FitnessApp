using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessApp.Helpers;
using FitnessApp.Models;
using FitnessApp.Services.Interfaces;
using FitnessApp.Services.States;

namespace FitnessApp.ViewModels
{
    /// <summary>
    /// Модель представления экрана тренировки: выбор дня, поиск упражнения, удобный ввод подхода,
    /// завершение сессии и управление доступными действиями по паттерну «Состояние».
    /// </summary>
    public partial class WorkoutViewModel : ObservableObject
    {
        private readonly IFitnessFacade _facade;
        private readonly IUserDialogService _dialogs;
        private readonly int _userId;
        private readonly List<Exercise> _allAvailableExercises = new();

        private WorkoutSession? _currentSession;
        private IWorkoutState _currentState;

        public ObservableCollection<DayPlan> WeekDays { get; } = new();
        public ObservableCollection<Exercise> AvailableExercises { get; } = new();
        public ObservableCollection<SetLog> SetLogs { get; } = new();

        [ObservableProperty] private DayPlan? _selectedDay;
        [ObservableProperty] private Exercise? _selectedExercise;
        [ObservableProperty] private decimal _inputWeight;
        [ObservableProperty] private int _inputReps = 10;
        [ObservableProperty] private string _exerciseSearch = string.Empty;
        [ObservableProperty] private string _sessionStatus = "Выберите день для начала тренировки";
        [ObservableProperty] private bool _isWorkoutActive;
        [ObservableProperty] private bool _isScheduleEmpty;
        [ObservableProperty] private bool _hasSets;
        [ObservableProperty] private int _sessionSetsCount;
        [ObservableProperty] private decimal _sessionVolume;
        [ObservableProperty] private string _selectedDayTitle = "День не выбран";
        [ObservableProperty] private string _selectedExerciseTitle = "Упражнение не выбрано";

        public WorkoutViewModel(IFitnessFacade facade, ISession session, IUserDialogService dialogs)
        {
            _facade = facade;
            _dialogs = dialogs;
            _userId = session.CurrentUser?.UserId ?? 0;
            _currentState = new CompletedWorkoutState();
            SessionStatus = "Выберите день для начала тренировки";
        }

        public void Refresh()
        {
            SelectedDay = null;
            SelectedExercise = null;
            _currentSession = null;
            _currentState = new CompletedWorkoutState();
            SessionStatus = "Выберите день для начала тренировки";
            IsWorkoutActive = false;
            IsScheduleEmpty = false;

            try
            {
                LoadDays();
            }
            catch (Exception ex)
            {
                _dialogs.ShowError($"Не удалось загрузить расписание тренировки: {ex.Message}", "Ошибка базы данных");
            }
        }

        private void LoadDays()
        {
            WeekDays.Clear();
            var days = _facade.GetDaysForCurrentWeek(_userId);
            IsScheduleEmpty = !days.Any();
            if (IsScheduleEmpty)
            {
                SessionStatus = "Расписание на эту неделю пока не заполнено";
                return;
            }

            foreach (var day in days) WeekDays.Add(day);

            var preferred = days.FirstOrDefault(d => d.PlanDate.Date == DateTime.Today.Date && !d.IsRestDay && d.MuscleGroupId.HasValue)
                ?? days.FirstOrDefault(d => !d.IsRestDay && d.MuscleGroupId.HasValue);
            if (preferred != null) SelectedDay = preferred;
        }

        private void UpdateStateUI()
        {
            SessionStatus = _currentState.GetStatusMessage();
            IsWorkoutActive = _currentState.CanAddSet;
        }

        private void ApplyExerciseFilter()
        {
            string query = (ExerciseSearch ?? string.Empty).Trim();
            var filtered = _allAvailableExercises.Where(e =>
                query.Length == 0
                || e.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                || (e.Description?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();

            AvailableExercises.Clear();
            foreach (var exercise in filtered) AvailableExercises.Add(exercise);

            if (SelectedExercise != null && !AvailableExercises.Contains(SelectedExercise))
            {
                SelectedExercise = null;
            }
        }

        private void RecalculateSessionTotals()
        {
            SessionSetsCount = SetLogs.Count;
            SessionVolume = SetLogs.Sum(s => s.Weight * s.Reps);
            HasSets = SetLogs.Count > 0;
        }

        partial void OnExerciseSearchChanged(string value)
        {
            ApplyExerciseFilter();
        }

        partial void OnSelectedDayChanged(DayPlan? value)
        {
            _allAvailableExercises.Clear();
            AvailableExercises.Clear();
            ExerciseSearch = string.Empty;
            SelectedExercise = null;
            SelectedExerciseTitle = "Упражнение не выбрано";
            SetLogs.Clear();
            RecalculateSessionTotals();
            InputWeight = 0;
            InputReps = 10;
            _currentSession = null;

            if (value == null)
            {
                SelectedDayTitle = "День не выбран";
                SetIdleState("Выберите день для начала тренировки");
                return;
            }

            SelectedDayTitle = $"{value.DayOfWeek} · {value.MuscleGroup?.Name ?? "Без группы"}";

            if (value.IsRestDay)
            {
                _dialogs.ShowInfo("Это день отдыха. Восстановите силы!", "Отдых");
                SetIdleState("Это день отдыха — восстановите силы перед следующей тренировкой");
                return;
            }

            if (value.MuscleGroupId == null)
            {
                _dialogs.ShowWarning("На этот день не назначена группа мышц в расписании!", "Внимание");
                SetIdleState("Назначьте группу мышц для этого дня в расписании");
                return;
            }

            try
            {
                _currentSession = _facade.GetOrCreateSessionForDay(_userId, value.DayPlanId);
                _currentState = _currentSession.Status == "Active" ? new ActiveWorkoutState() : new CompletedWorkoutState();
                UpdateStateUI();

                var existingSets = _facade.GetSetsForSession(_currentSession.WorkoutSessionId);
                foreach (var set in existingSets) SetLogs.Add(set);
                RecalculateSessionTotals();

                _allAvailableExercises.AddRange(_facade.GetExercisesByMuscleGroup(value.MuscleGroupId.Value));
                ApplyExerciseFilter();
            }
            catch (Exception ex)
            {
                _currentSession = null;
                SetIdleState("Не удалось открыть тренировку. Проверьте доступность базы данных");
                _dialogs.ShowError($"Не удалось открыть тренировку: {ex.Message}", "Ошибка базы данных");
            }
        }

        private void SetIdleState(string message)
        {
            _currentState = new CompletedWorkoutState();
            IsWorkoutActive = false;
            SessionStatus = message;
        }

        partial void OnSelectedExerciseChanged(Exercise? value)
        {
            if (value == null)
            {
                SelectedExerciseTitle = "Упражнение не выбрано";
                return;
            }

            SelectedExerciseTitle = value.Name;
            var previous = SetLogs.LastOrDefault(s => s.ExerciseId == value.ExerciseId);
            if (previous != null)
            {
                InputWeight = previous.Weight;
                InputReps = previous.Reps;
            }
            else
            {
                InputWeight = 0;
                InputReps = 10;
            }
        }

        [RelayCommand]
        private void IncreaseWeight()
        {
            InputWeight = Math.Min(10_000m, InputWeight + 2.5m);
        }

        [RelayCommand]
        private void DecreaseWeight()
        {
            InputWeight = Math.Max(0m, InputWeight - 2.5m);
        }

        [RelayCommand]
        private void IncreaseReps()
        {
            InputReps = Math.Min(10_000, InputReps + 1);
        }

        [RelayCommand]
        private void DecreaseReps()
        {
            InputReps = Math.Max(1, InputReps - 1);
        }

        [RelayCommand]
        private void ResetInput()
        {
            InputWeight = 0;
            InputReps = 10;
        }

        [RelayCommand]
        private void AddSet()
        {
            if (!_currentState.CanAddSet || _currentSession == null)
            {
                _dialogs.ShowWarning("Тренировка недоступна или уже завершена!", "Внимание");
                return;
            }

            if (SelectedExercise == null)
            {
                _dialogs.ShowWarning("Сначала выберите упражнение!", "Внимание");
                return;
            }

            if (!ValidationHelper.ValidateWorkoutSet(InputWeight, InputReps, out string error))
            {
                _dialogs.ShowWarning(error, "Проверьте данные подхода");
                return;
            }

            try
            {
                var newSet = _facade.AddSet(_currentSession.WorkoutSessionId, SelectedExercise.ExerciseId, InputWeight, InputReps, SetLogs.Count + 1);
                newSet.Exercise = SelectedExercise;
                SetLogs.Add(newSet);
                RecalculateSessionTotals();
            }
            catch (Exception ex)
            {
                _dialogs.ShowError($"Не удалось сохранить подход: {ex.Message}", "Ошибка сохранения");
            }
        }

        [RelayCommand]
        private void FinishWorkout()
        {
            if (!_currentState.CanFinish || _currentSession == null) return;

            try
            {
                _facade.CompleteSession(_currentSession.WorkoutSessionId);
                _currentState = new CompletedWorkoutState();
                UpdateStateUI();
                _dialogs.ShowInfo("Тренировка успешно завершена! Так держать.", "Успех");
            }
            catch (Exception ex)
            {
                _dialogs.ShowError($"Не удалось завершить тренировку: {ex.Message}", "Ошибка сохранения");
            }
        }
    }
}
