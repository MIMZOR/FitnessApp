using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessApp.Models;
using FitnessApp.Services.Interfaces;
using System.Windows;

namespace FitnessApp.ViewModels
{
    /// <summary>
    /// Модель представления экрана «Моё расписание»:
    /// загрузка плана тренировок на неделю, навигация по неделям и сохранение плана дня.
    /// </summary>
    public partial class ScheduleViewModel : ObservableObject
    {
        private readonly IScheduleService _scheduleService;
        private readonly ISession _session;
        private DateTime _currentWeekStart;

        public ObservableCollection<DayPlan> WeekDays { get; } = new();
        public ObservableCollection<MuscleGroup> MuscleGroups { get; } = new();

        [ObservableProperty] private DayPlan? _selectedDay;
        [ObservableProperty] private int _displayNumber;

        public string WeekTitle => $"Неделя {ISOWeek.GetWeekOfYear(_currentWeekStart)}, {_currentWeekStart:yyyy}";

        public bool IsCurrentWeek => _currentWeekStart.Date == GetMonday(DateTime.Today).Date;

        public ScheduleViewModel(IScheduleService scheduleService, ISession session)
        {
            _scheduleService = scheduleService;
            _session = session;

            LoadMuscleGroups();
            _currentWeekStart = GetMonday(DateTime.Today);
            LoadWeek(_currentWeekStart);
        }

        private static DateTime GetMonday(DateTime date)
        {
            int diff = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-diff);
        }

        private void LoadMuscleGroups()
        {
            MuscleGroups.Clear();
            foreach (var group in _scheduleService.GetMuscleGroups())
            {
                MuscleGroups.Add(group);
            }
        }

        private void LoadWeek(DateTime weekDate)
        {
            int userId = _session.CurrentUser?.UserId ?? 0;
            if (userId == 0) return;

            var (_, days, displayNumber) = _scheduleService.GetOrCreateWeek(userId, weekDate);
            DisplayNumber = displayNumber;

            WeekDays.Clear();
            foreach (var day in days)
            {
                WeekDays.Add(day);
            }

            SelectedDay = WeekDays.FirstOrDefault(d => d.PlanDate.Date == DateTime.Today.Date)
                          ?? WeekDays.FirstOrDefault();

            OnPropertyChanged(nameof(WeekTitle));
            OnPropertyChanged(nameof(IsCurrentWeek));
        }

        [RelayCommand]
        private void PreviousWeek()
        {
            _currentWeekStart = _currentWeekStart.AddDays(-7);
            LoadWeek(_currentWeekStart);
        }

        [RelayCommand]
        private void NextWeek()
        {
            _currentWeekStart = _currentWeekStart.AddDays(7);
            LoadWeek(_currentWeekStart);
        }

        [RelayCommand]
        private void GoToCurrentWeek()
        {
            _currentWeekStart = GetMonday(DateTime.Today);
            LoadWeek(_currentWeekStart);
        }

        [RelayCommand]
        private void SaveDayPlan()
        {
            if (SelectedDay == null) return;

            try
            {
                int savedDayId = SelectedDay.DayPlanId;
                _scheduleService.SaveDayPlan(SelectedDay);

                LoadWeek(_currentWeekStart);

                SelectedDay = WeekDays.FirstOrDefault(d => d.DayPlanId == savedDayId)
                              ?? WeekDays.FirstOrDefault();

                MessageBox.Show("План на день сохранен!", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
            }
        }
    }
}