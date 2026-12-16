using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessApp.Models;
using FitnessApp.Services.Interfaces;
using System.Collections.ObjectModel;
using System.Windows;

namespace FitnessApp.ViewModels
{
    /// <summary>
    /// Модель представления экрана «Упражнения»: справочник, добавление и удаление упражнений.
    /// </summary>
    public partial class ExerciseViewModel : ObservableObject
    {
        private readonly IExerciseService _service;

        public ObservableCollection<Exercise> Exercises { get; } = new();

        public ObservableCollection<MuscleGroup> MuscleGroups { get; } = new();

        [ObservableProperty] private string _newExerciseName = string.Empty;
        [ObservableProperty] private string _newExerciseDesc = string.Empty;
        [ObservableProperty] private MuscleGroup? _selectedMuscleGroup;

        public ExerciseViewModel(IExerciseService service)
        {
            _service = service;
            Reload();
        }

        private void Reload()
        {
            MuscleGroups.Clear();
            foreach (var g in _service.GetMuscleGroups()) MuscleGroups.Add(g);

            Exercises.Clear();
            foreach (var e in _service.GetAll()) Exercises.Add(e);
        }

        [RelayCommand]
        private void AddExercise()
        {
            if (string.IsNullOrWhiteSpace(NewExerciseName) || SelectedMuscleGroup == null)
            {
                MessageBox.Show("Введите название упражнения и выберите группу мышц!", "Внимание");
                return;
            }

            var created = _service.Add(NewExerciseName.Trim(), NewExerciseDesc.Trim(), SelectedMuscleGroup);
            Exercises.Add(created);

            NewExerciseName = string.Empty;
            NewExerciseDesc = string.Empty;
            SelectedMuscleGroup = null;
        }

        [RelayCommand]
        private void DeleteExercise(Exercise exercise)
        {
            if (exercise == null || !exercise.IsCustom) return;

            if (MessageBox.Show($"Удалить упражнение '{exercise.Name}'?", "Подтверждение",
                    MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            _service.Delete(exercise);
            Exercises.Remove(exercise);
        }
    }
}