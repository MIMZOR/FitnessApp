using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessApp.Helpers;
using FitnessApp.Models;
using FitnessApp.Services.Facades;
using FitnessApp.Services.Interfaces;
using FitnessApp.Services.States;

namespace FitnessApp.ViewModels
{
    /// <summary>
    /// Модель представления экрана тренировки: выбор дня, добавление подходов,
    /// завершение сессии. Использует паттерн «Состояние» для управления доступными действиями.
    /// </summary>
    public partial class WorkoutViewModel : ObservableObject
    {
        private readonly IFitnessFacade _facade;
        private readonly IUserDialogService _dialogs;
        private readonly int _userId;

        private WorkoutSession? _currentSession;
        private IWorkoutState _currentState;

        public ObservableCollection<DayPlan> WeekDays { get; } = new();
        public ObservableCollection<Exercise> AvailableExercises { get; } = new();
        public ObservableCollection<SetLog> SetLogs { get; } = new();

        [ObservableProperty] private DayPlan? _selectedDay;
        [ObservableProperty] private Exercise? _selectedExercise;

        [ObservableProperty] private decimal _inputWeight;
        [ObservableProperty] private int _inputReps;
        [ObservableProperty] private string _sessionStatus = "Выберите день для начала тренировки";
        [ObservableProperty] private bool _isWorkoutActive;

        [ObservableProperty] private string _selectedDayTitle = "День не выбран";
        [ObservableProperty] private string _selectedExerciseTitle = "Упражнение не выбрано";

        /// <summary>
        /// Создаёт модель представления тренировки и загружает дни текущей недели.
        /// </summary>
        /// <param name="facade">Фасад операций тренировочных сессий и подходов.</param>
        /// <param name="session">Хранилище текущего пользователя.</param>
        /// <param name="dialogs">Сервис пользовательских сообщений.</param>
        public WorkoutViewModel(IFitnessFacade facade, ISession session, IUserDialogService dialogs)
        {
            _facade = facade;
            _dialogs = dialogs;
            _userId = session.CurrentUser?.UserId ?? 0;

            _currentState = new CompletedWorkoutState();
            UpdateStateUI();
            Refresh();
        }

        /// <summary>
        /// Сбрасывает выбранный день и повторно загружает расписание текущей недели из базы данных.
        /// </summary>
        public void Refresh()
        {
            SelectedDay = null;
            SelectedExercise = null;
            _currentSession = null;
            _currentState = new CompletedWorkoutState();
            UpdateStateUI();

            try
            {
                LoadDays();
            }
            catch (Exception ex)
            {
                _dialogs.ShowError($"Не удалось загрузить расписание тренировки: {ex.Message}", "Ошибка базы данных");
            }
        }

        /// <summary>
        /// Загружает дни текущей недели и предупреждает, если расписание ещё не создано.
        /// </summary>
        private void LoadDays()
        {
            WeekDays.Clear();
            var days = _facade.GetDaysForCurrentWeek(_userId);
            if (!days.Any())
            {
                _dialogs.ShowWarning("У вас нет расписания на эту неделю. Сначала заполните расписание!", "Внимание");
                return;
            }
            foreach (var day in days) WeekDays.Add(day);
        }

        /// <summary>
        /// Применяет текущее состояние тренировки к тексту статуса и доступности команд интерфейса.
        /// </summary>
        private void UpdateStateUI()
        {
            SessionStatus = _currentState.GetStatusMessage();
            IsWorkoutActive = _currentState.CanAddSet;
        }

        /// <summary>
        /// Обрабатывает выбор дня: загружает сессию, подходы и упражнения, переводя экран в допустимое состояние.
        /// </summary>
        /// <param name="value">Выбранный план дня либо null при сбросе выбора.</param>
        partial void OnSelectedDayChanged(DayPlan? value)
        {
            AvailableExercises.Clear();
            SelectedExercise = null;
            SelectedExerciseTitle = "Упражнение не выбрано";
            SetLogs.Clear();
            _currentSession = null;

            if (value == null)
            {
                _currentState = new CompletedWorkoutState();
                UpdateStateUI();
                return;
            }

            SelectedDayTitle = $"{value.DayOfWeek} ({value.MuscleGroup?.Name ?? "Без группы"})";

            if (value.IsRestDay)
            {
                _dialogs.ShowInfo("Это день отдыха. Восстановите силы!", "Отдых");
                _currentState = new CompletedWorkoutState();
                UpdateStateUI();
                return;
            }

            if (value.MuscleGroupId == null)
            {
                _dialogs.ShowWarning("На этот день не назначена группа мышц в расписании!", "Внимание");
                _currentState = new CompletedWorkoutState();
                UpdateStateUI();
                return;
            }

            try
            {
                _currentSession = _facade.GetOrCreateSessionForDay(_userId, value.DayPlanId);

                _currentState = _currentSession.Status == "Active" ? new ActiveWorkoutState() : new CompletedWorkoutState();
                UpdateStateUI();

                var existingSets = _facade.GetSetsForSession(_currentSession.WorkoutSessionId);
                foreach (var set in existingSets) SetLogs.Add(set);

                var exercises = _facade.GetExercisesByMuscleGroup(value.MuscleGroupId.Value);
                if (!exercises.Any())
                {
                    _dialogs.ShowWarning("В справочнике нет упражнений для этой группы мышц!", "Внимание");
                    return;
                }

                foreach (var ex in exercises) AvailableExercises.Add(ex);
            }
            catch (Exception ex)
            {
                _currentSession = null;
                _currentState = new CompletedWorkoutState();
                UpdateStateUI();
                _dialogs.ShowError($"Не удалось открыть тренировку: {ex.Message}", "Ошибка базы данных");
            }
        }

        /// <summary>
        /// Обновляет заголовок панели ввода при выборе упражнения.
        /// </summary>
        /// <param name="value">Выбранное упражнение либо null.</param>
        partial void OnSelectedExerciseChanged(Exercise? value)
        {
            if (value != null)
                SelectedExerciseTitle = value.Name;
        }

        /// <summary>
        /// Проверяет состояние тренировки и введённые значения, после чего сохраняет новый подход.
        /// </summary>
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

                InputWeight = 0;
                InputReps = 0;
            }
            catch (Exception ex)
            {
                _dialogs.ShowError($"Не удалось сохранить подход: {ex.Message}", "Ошибка сохранения");
            }
        }

        /// <summary>
        /// Завершает активную тренировку, переводит экран в состояние Completed и блокирует дальнейшие действия.
        /// </summary>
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
