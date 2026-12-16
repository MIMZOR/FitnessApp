using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessApp.Helpers;
using FitnessApp.Models;
using FitnessApp.Services.Interfaces;
using System.Collections.ObjectModel;

namespace FitnessApp.ViewModels
{
    /// <summary>
    /// Модель представления экрана «Упражнения»: справочник, добавление и безопасное удаление упражнений.
    /// </summary>
    public partial class ExerciseViewModel : ObservableObject
    {
        private readonly IExerciseService _service;
        private readonly IUserDialogService _dialogs;

        public ObservableCollection<Exercise> Exercises { get; } = new();

        public ObservableCollection<MuscleGroup> MuscleGroups { get; } = new();

        [ObservableProperty] private string _newExerciseName = string.Empty;
        [ObservableProperty] private string _newExerciseDesc = string.Empty;
        [ObservableProperty] private MuscleGroup? _selectedMuscleGroup;

        /// <summary>
        /// Создаёт модель представления справочника и загружает упражнения с группами мышц.
        /// </summary>
        /// <param name="service">Сервис справочника упражнений.</param>
        /// <param name="dialogs">Сервис пользовательских сообщений.</param>
        public ExerciseViewModel(IExerciseService service, IUserDialogService dialogs)
        {
            _service = service;
            _dialogs = dialogs;
            Reload();
        }

        /// <summary>
        /// Повторно загружает группы мышц и упражнения из базы данных, перехватывая ошибки доступа.
        /// </summary>
        private void Reload()
        {
            try
            {
                MuscleGroups.Clear();
                foreach (var g in _service.GetMuscleGroups()) MuscleGroups.Add(g);

                Exercises.Clear();
                foreach (var e in _service.GetAll()) Exercises.Add(e);
            }
            catch (Exception ex)
            {
                _dialogs.ShowError($"Не удалось загрузить справочник упражнений: {ex.Message}", "Ошибка базы данных");
            }
        }

        /// <summary>
        /// Проверяет и добавляет новое пользовательское упражнение в справочник.
        /// </summary>
        [RelayCommand]
        private void AddExercise()
        {
            if (string.IsNullOrWhiteSpace(NewExerciseName) || SelectedMuscleGroup == null)
            {
                _dialogs.ShowWarning("Введите название упражнения и выберите группу мышц!", "Внимание");
                return;
            }

            if (!ValidationHelper.ValidateExercise(NewExerciseName, NewExerciseDesc, Exercises, out string error))
            {
                _dialogs.ShowWarning(error, "Проверьте данные упражнения");
                return;
            }

            try
            {
                var created = _service.Add(NewExerciseName.Trim(), NewExerciseDesc.Trim(), SelectedMuscleGroup);
                Exercises.Add(created);

                NewExerciseName = string.Empty;
                NewExerciseDesc = string.Empty;
                SelectedMuscleGroup = null;
                _dialogs.ShowInfo("Упражнение добавлено в справочник.", "Успех");
            }
            catch (Exception ex)
            {
                _dialogs.ShowError($"Не удалось добавить упражнение: {ex.Message}", "Ошибка сохранения");
            }
        }

        /// <summary>
        /// Запрашивает подтверждение и удаляет пользовательское упражнение, если оно не используется в подходах.
        /// </summary>
        /// <param name="exercise">Упражнение, выбранное для удаления.</param>
        [RelayCommand]
        private void DeleteExercise(Exercise exercise)
        {
            if (exercise == null || !exercise.IsCustom) return;

            if (!_dialogs.Confirm($"Удалить упражнение \"{exercise.Name}\"?", "Подтверждение"))
            {
                return;
            }

            try
            {
                if (!_service.Delete(exercise))
                {
                    _dialogs.ShowWarning("Упражнение уже используется в сохранённых подходах или является встроенным, поэтому его нельзя удалить. История тренировок сохранена.", "Удаление запрещено");
                    return;
                }
                Exercises.Remove(exercise);
                _dialogs.ShowInfo("Упражнение удалено.", "Успех");
            }
            catch (Exception ex)
            {
                _dialogs.ShowError($"Не удалось удалить упражнение: {ex.Message}", "Ошибка удаления");
            }
        }
    }
}
