using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessApp.Models;
using FitnessApp.Services;

namespace FitnessApp.ViewModels
{
    public partial class ScheduleViewModel : ObservableObject
    {
        private readonly IScheduleService _service;
        private readonly ISession _session;
        private DateTime _weekStart;

        public ObservableCollection<DayPlan> WeekDays { get; } = new();
        public ObservableCollection<MuscleGroup> MuscleGroups { get; } = new();

        [ObservableProperty] private DayPlan? _selectedDay;
        [ObservableProperty] private string _weekTitle = string.Empty;
        [ObservableProperty] private bool _canGoPrevious; // Заблокирует кнопку "Назад" на 1-й неделе
        [ObservableProperty] private bool _isCurrentWeek;

        public ScheduleViewModel(IScheduleService service, ISession session)
        {
            _service = service;
            _session = session;
            _weekStart = GetMonday(DateTime.Today);

            LoadMuscleGroups();
            Load();
        }

        private static DateTime GetMonday(DateTime d)
            => d.Date.AddDays(-(((int)d.DayOfWeek + 6) % 7));

        private void LoadMuscleGroups()
        {
            MuscleGroups.Clear();
            foreach (var g in _service.GetMuscleGroups())
                MuscleGroups.Add(g);
        }

        private void Load(int? preferredDayId = null)
        {
            var userId = _session.CurrentUser?.UserId;
            if (userId == null) return;

            try
            {
                var (week, days, displayNumber) = _service.GetOrCreateWeek(userId.Value, _weekStart);

                WeekTitle = $"Неделя {displayNumber}";
                CanGoPrevious = displayNumber > 1;
                IsCurrentWeek = _weekStart == GetMonday(DateTime.Today);

                WeekDays.Clear();
                foreach (var d in days) WeekDays.Add(d);

                // Пытаемся сохранить выбранный день или выбираем первый
                var today = DateTime.Today;
                SelectedDay = (preferredDayId.HasValue
                        ? WeekDays.FirstOrDefault(d => d.DayPlanId == preferredDayId.Value)
                        : null)
                    ?? WeekDays.FirstOrDefault();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки расписания: {ex.Message}", "Ошибка");
            }
        }

        [RelayCommand]
        private void PreviousWeek()
        {
            if (!CanGoPrevious) return; // Защита
            _weekStart = _weekStart.AddDays(-7);
            Load();
        }

        [RelayCommand]
        private void NextWeek()
        {
            _weekStart = _weekStart.AddDays(7);
            Load();
        }

        [RelayCommand]
        private void GoToCurrentWeek()
        {
            _weekStart = GetMonday(DateTime.Today);
            Load();
        }

        [RelayCommand]
        private void SaveDayPlan()
        {
            if (SelectedDay == null) return;
            var id = SelectedDay.DayPlanId;
            try
            {
                _service.SaveDayPlan(SelectedDay);
                Load(id);
                MessageBox.Show("План сохранён!", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
            }
        }
    }
}