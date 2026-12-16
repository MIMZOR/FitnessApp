using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessApp.Helpers;
using FitnessApp.Models;
using FitnessApp.Services.Interfaces;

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
        private readonly IUserDialogService _dialogs;
        private DateTime _currentWeekStart;
        private readonly DateTime _firstWeekStart;

        public ObservableCollection<DayPlan> WeekDays { get; } = new();
        public ObservableCollection<MuscleGroup> MuscleGroups { get; } = new();

        [ObservableProperty] private DayPlan? _selectedDay;
        [ObservableProperty] private int _displayNumber;

        public string WeekTitle => $"Неделя {DisplayNumber} · {_currentWeekStart:dd.MM}–{_currentWeekStart.AddDays(6):dd.MM.yyyy}";

        public bool IsCurrentWeek => _currentWeekStart.Date == WeekDateHelper.GetMonday(DateTime.Today).Date;

        public bool IsFirstWeek => _currentWeekStart.Date <= _firstWeekStart.Date;

        public ScheduleViewModel(IScheduleService scheduleService, ISession session, IUserDialogService dialogs)
        {
            _scheduleService = scheduleService;
            _session = session;
            _dialogs = dialogs;
            _currentWeekStart = WeekDateHelper.GetMonday(DateTime.Today);
            _firstWeekStart = WeekDateHelper.GetMonday(session.CurrentUser?.CreatedAt ?? DateTime.Today);

            try
            {
                LoadMuscleGroups();
                LoadWeek(_currentWeekStart);
            }
            catch (Exception ex)
            {
                _dialogs.ShowError($"Не удалось загрузить расписание: {ex.Message}", "Ошибка базы данных");
            }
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
            OnPropertyChanged(nameof(IsFirstWeek));
        }

        [RelayCommand]
        private void PreviousWeek()
        {
            if (IsFirstWeek) return;
            LoadWeekSafe(_currentWeekStart.AddDays(-7));
        }

        [RelayCommand]
        private void NextWeek()
        {
            LoadWeekSafe(_currentWeekStart.AddDays(7));
        }

        [RelayCommand]
        private void GoToCurrentWeek()
        {
            LoadWeekSafe(WeekDateHelper.GetMonday(DateTime.Today));
        }

        private void LoadWeekSafe(DateTime newWeekStart)
        {
            try
            {
                _currentWeekStart = newWeekStart;
                LoadWeek(_currentWeekStart);
            }
            catch (Exception ex)
            {
                _dialogs.ShowError($"Не удалось загрузить выбранную неделю: {ex.Message}", "Ошибка базы данных");
            }
        }

        [RelayCommand]
        private void SaveDayPlan()
        {
            if (SelectedDay == null) return;

            SelectedDay.Title = (SelectedDay.Title ?? string.Empty).Trim();
            SelectedDay.Notes = (SelectedDay.Notes ?? string.Empty).Trim();
            if (!ValidationHelper.ValidateDayPlan(SelectedDay, out string error))
            {
                _dialogs.ShowWarning(error, "Проверьте данные расписания");
                return;
            }

            try
            {
                int savedDayId = SelectedDay.DayPlanId;
                _scheduleService.SaveDayPlan(SelectedDay);

                LoadWeek(_currentWeekStart);

                SelectedDay = WeekDays.FirstOrDefault(d => d.DayPlanId == savedDayId)
                              ?? WeekDays.FirstOrDefault();

                _dialogs.ShowInfo("План на день сохранён!", "Успех");
            }
            catch (Exception ex)
            {
                _dialogs.ShowError($"Ошибка сохранения: {ex.Message}", "Ошибка базы данных");
            }
        }
    }
}
