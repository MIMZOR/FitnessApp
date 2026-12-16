using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessApp.Models;
using FitnessApp.Services.Facades;
using FitnessApp.Services.Interfaces;
using FitnessApp.Services.States;
using System.Windows;

namespace FitnessApp.ViewModels
{
    /// <summary>
    /// Модель представления экрана тренировки: выбор дня, добавление подходов,
    /// завершение сессии. Использует паттерн «Состояние» для управления доступными действиями.
    /// </summary>
    public partial class WorkoutViewModel : ObservableObject
    {
        private readonly FitnessFacade _facade;
        private readonly int _userId;

        private WorkoutSession? _currentSession;
        private IWorkoutState _currentState;

        public ObservableCollection<DayPlan> WeekDays { get; } = new();
        public ObservableCollection<Exercise> AvailableExercises { get; } = new();
        public ObservableCollection<SetLog> SetLogs { get; } = new();

        [ObservableProperty] private DayPlan? _selectedDay;
        [ObservableProperty] private Exercise? _selectedExercise;

        [ObservableProperty] private int _inputWeight;
        [ObservableProperty] private int _inputReps;
        [ObservableProperty] private string _sessionStatus = "Выберите день для начала тренировки";
        [ObservableProperty] private bool _isWorkoutActive;

        [ObservableProperty] private string _selectedDayTitle = "День не выбран";
        [ObservableProperty] private string _selectedExerciseTitle = "Упражнение не выбрано";

        public WorkoutViewModel(FitnessFacade facade, ISession session)
        {
            _facade = facade;
            _userId = session.CurrentUser?.UserId ?? 0;

            _currentState = new CompletedWorkoutState();
            UpdateStateUI();

            LoadDays();
        }

        private void LoadDays()
        {
            var days = _facade.GetDaysForCurrentWeek(_userId);
            if (!days.Any())
            {
                MessageBox.Show("У вас нет расписания на эту неделю. Сначала заполните расписание!", "Внимание");
                return;
            }
            foreach (var day in days) WeekDays.Add(day);
        }

        private void UpdateStateUI()
        {
            SessionStatus = _currentState.GetStatusMessage();
            IsWorkoutActive = _currentState.CanAddSet;
        }

        partial void OnSelectedDayChanged(DayPlan? value)
        {
            AvailableExercises.Clear();
            SelectedExercise = null;
            SelectedExerciseTitle = "Упражнение не выбрано";
            SetLogs.Clear();

            if (value == null) return;

            SelectedDayTitle = $"{value.DayOfWeek} ({value.MuscleGroup?.Name ?? "Без группы"})";

            if (value.IsRestDay)
            {
                MessageBox.Show("Это день отдыха. Восстановите силы!", "Отдых");
                _currentState = new CompletedWorkoutState();
                UpdateStateUI();
                return;
            }

            if (value.MuscleGroupId == null)
            {
                MessageBox.Show("На этот день не назначена группа мышц в расписании!", "Внимание");
                _currentState = new CompletedWorkoutState();
                UpdateStateUI();
                return;
            }

            _currentSession = _facade.GetOrCreateSessionForDay(_userId, value.DayPlanId);

            _currentState = _currentSession.Status == "Active" ? new ActiveWorkoutState() : new CompletedWorkoutState();
            UpdateStateUI();

            var existingSets = _facade.GetSetsForSession(_currentSession.WorkoutSessionId);
            foreach (var set in existingSets) SetLogs.Add(set);

            var exercises = _facade.GetExercisesByMuscleGroup(value.MuscleGroupId.Value);
            if (!exercises.Any())
            {
                MessageBox.Show("В справочнике нет упражнений для этой группы мышц!", "Внимание");
                return;
            }

            foreach (var ex in exercises) AvailableExercises.Add(ex);
        }

        partial void OnSelectedExerciseChanged(Exercise? value)
        {
            if (value != null)
                SelectedExerciseTitle = value.Name;
        }

        [RelayCommand]
        private void AddSet()
        {
            if (!_currentState.CanAddSet || _currentSession == null)
            {
                MessageBox.Show("Тренировка недоступна или уже завершена!", "Внимание");
                return;
            }

            if (SelectedExercise == null)
            {
                MessageBox.Show("Сначала выберите упражнение!", "Внимание");
                return;
            }

            if (InputWeight < 0 || InputReps <= 0)
            {
                MessageBox.Show("Введите корректный вес (0 если без веса) и повторения!", "Внимание");
                return;
            }

            var newSet = _facade.AddSet(_currentSession.WorkoutSessionId, SelectedExercise.ExerciseId, InputWeight, InputReps, SetLogs.Count + 1);
            SetLogs.Add(newSet);

            InputWeight = 0;
            InputReps = 0;
        }

        [RelayCommand]
        private void FinishWorkout()
        {
            if (!_currentState.CanFinish || _currentSession == null) return;

            _facade.CompleteSession(_currentSession.WorkoutSessionId);

            _currentState = new CompletedWorkoutState();
            UpdateStateUI();
            MessageBox.Show("Тренировка успешно завершена! Так держать.", "Успех");
        }
    }
}