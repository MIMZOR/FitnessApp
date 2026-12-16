using System;
using System.Collections.Generic;
using System.Linq;
using FitnessApp.Converters;
using FitnessApp.Data;
using FitnessApp.Helpers;
using FitnessApp.Models;
using FitnessApp.Services;
using FitnessApp.Services.Interfaces;
using FitnessApp.Services.States;
using FitnessApp.ViewModels;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FitnessApp.Tests
{
    /// <summary>Модульные тесты хеширования и проверки паролей.</summary>
    public class PasswordHasherTests
    {
        [Fact]
        public void HashPassword_SamePassword_ProducesDifferentSaltedHashes()
        {
            string h1 = PasswordHasher.HashPassword("TestPass1");
            string h2 = PasswordHasher.HashPassword("TestPass1");
            Assert.NotEqual(h1, h2);
            Assert.StartsWith("PBKDF2$", h1);
        }

        [Fact]
        public void VerifyPassword_Pbkdf2Hash_AcceptsCorrectPassword()
        {
            string hash = PasswordHasher.HashPassword("TestPass1");
            Assert.True(PasswordHasher.VerifyPassword("TestPass1", hash));
        }

        [Fact]
        public void VerifyPassword_Pbkdf2Hash_RejectsWrongPassword()
        {
            string hash = PasswordHasher.HashPassword("TestPass1");
            Assert.False(PasswordHasher.VerifyPassword("TestPass2", hash));
        }

        [Fact]
        public void VerifyPassword_LegacySha256_AcceptsOnlyCorrectPassword()
        {
            string legacy = PasswordHasher.ComputeSha256Hash("TestPass1");
            Assert.True(PasswordHasher.IsLegacyHash(legacy));
            Assert.True(PasswordHasher.VerifyPassword("TestPass1", legacy));
            Assert.False(PasswordHasher.VerifyPassword("TestPass2", legacy));
        }

        [Theory]
        [InlineData("")]
        [InlineData("not-a-hash")]
        [InlineData("PBKDF2$bad$AA==$AA==")]
        [InlineData("PBKDF2$1000$AA==$AA==")]
        public void VerifyPassword_MalformedHash_ReturnsFalse(string malformed)
        {
            Assert.False(PasswordHasher.VerifyPassword("TestPass1", malformed));
            Assert.False(PasswordHasher.IsLegacyHash(malformed));
        }

        [Fact]
        public void ComputeSha256Hash_ReturnsLowercaseHexOfLength64()
        {
            string hash = PasswordHasher.ComputeSha256Hash("test");
            Assert.Equal(64, hash.Length);
            Assert.Matches("^[0-9a-f]{64}$", hash);
            Assert.Equal(hash, PasswordHasher.ComputeSha256Hash("test"));
        }
    }

    /// <summary>Модульные тесты состояний тренировки и вспомогательных свойств плана дня.</summary>
    public class WorkoutStateAndDayPlanTests
    {
        [Fact]
        public void ActiveState_AllowsAddingSetsAndFinishing()
        {
            var state = new ActiveWorkoutState();
            Assert.True(state.CanAddSet);
            Assert.True(state.CanFinish);
            Assert.Contains("активна", state.GetStatusMessage());
        }

        [Fact]
        public void CompletedState_BlocksAddingSetsAndFinishing()
        {
            var state = new CompletedWorkoutState();
            Assert.False(state.CanAddSet);
            Assert.False(state.CanFinish);
            Assert.Contains("завершена", state.GetStatusMessage());
        }

        [Fact]
        public void DayPlan_EmptyDay_IsEmpty()
        {
            var day = new DayPlan { Title = "", MuscleGroupId = null, IsRestDay = false };
            Assert.True(day.IsEmpty);
        }

        [Fact]
        public void DayPlan_FilledDay_IsNotEmpty()
        {
            var day = new DayPlan { Title = "Грудь", MuscleGroupId = 1, IsRestDay = false };
            Assert.False(day.IsEmpty);
        }

        [Fact]
        public void DayPlan_RestDay_IsNotEmpty()
        {
            var day = new DayPlan { Title = "", MuscleGroupId = null, IsRestDay = true };
            Assert.False(day.IsEmpty);
        }

        [Theory]
        [InlineData("Пн", "Понедельник")]
        [InlineData("Сб", "Суббота")]
        [InlineData("Х", "Х")]
        public void DayPlan_FullDayOfWeek_MapsCorrectly(string shortName, string expected)
        {
            var day = new DayPlan { DayOfWeek = shortName };
            Assert.Equal(expected, day.FullDayOfWeek);
        }
    }

    /// <summary>Модульные тесты календарной нормализации недели.</summary>
    public class WeekDateHelperTests
    {
        [Theory]
        [InlineData("2026-12-14")]
        [InlineData("2026-12-15")]
        [InlineData("2026-12-16")]
        [InlineData("2026-12-17")]
        [InlineData("2026-12-18")]
        [InlineData("2026-12-19")]
        [InlineData("2026-12-20")]
        public void GetMonday_AllDaysOfWeek_ReturnsSameMonday(string date)
        {
            DateTime value = DateTime.Parse(date);
            DateTime monday = WeekDateHelper.GetMonday(value);
            Assert.Equal(new DateTime(2026, 12, 14), monday);
            Assert.Equal(DayOfWeek.Monday, monday.DayOfWeek);
            Assert.Equal(TimeSpan.Zero, monday.TimeOfDay);
        }

        [Theory]
        [InlineData("2026-12-16", "2026-12-14", 1)]
        [InlineData("2026-12-16", "2026-12-16", 1)]
        [InlineData("2026-12-16", "2026-12-20", 1)]
        [InlineData("2026-12-16", "2026-12-21", 2)]
        [InlineData("2026-12-20", "2026-12-14", 1)]
        [InlineData("2026-12-20", "2026-12-21", 2)]
        [InlineData("2026-12-16", "2026-12-28", 3)]
        [InlineData("2026-12-16", "2027-01-04", 4)]
        public void GetWeekNumber_CountsFromUsersRegistrationWeek(string registrationDate, string weekDate, int expected)
        {
            int number = WeekDateHelper.GetWeekNumber(DateTime.Parse(registrationDate), DateTime.Parse(weekDate));
            Assert.Equal(expected, number);
        }

        [Fact]
        public void GetWeekNumber_WeekBeforeRegistration_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                WeekDateHelper.GetWeekNumber(new DateTime(2026, 12, 16), new DateTime(2026, 12, 7)));
        }
    }

    /// <summary>Модульные тесты валидации пользовательских данных.</summary>
    public class ValidationHelperTests
    {
        [Fact]
        public void ValidateRegistration_ValidData_ReturnsTrue()
        {
            Assert.True(ValidationHelper.ValidateRegistration("Тест", "probe_user", "TestPass1", out string error));
            Assert.Equal(string.Empty, error);
        }

        [Theory]
        [InlineData("Тест", "probe", "Te1")]
        [InlineData("Тест", "probe", "testpass1")]
        [InlineData("Тест", "probe", "TestPass")]
        [InlineData("Тест", "пробел", "TestPass1")]
        [InlineData("T", "probe", "TestPass1")]
        public void ValidateRegistration_InvalidData_ReturnsFalse(string firstName, string login, string password)
        {
            Assert.False(ValidationHelper.ValidateRegistration(firstName, login, password, out string error));
            Assert.NotEqual(string.Empty, error);
        }

        [Theory]
        [InlineData(-1, 10, false)]
        [InlineData(0, 0, false)]
        [InlineData(60, 10, true)]
        [InlineData(62.5, 8, true)]
        [InlineData(10001, 10, false)]
        public void ValidateWorkoutSet_ChecksBounds(double weight, int reps, bool expected)
        {
            Assert.Equal(expected, ValidationHelper.ValidateWorkoutSet((decimal)weight, reps, out _));
        }

        [Fact]
        public void ValidateExercise_DuplicateAndTooLongName_ReturnsFalse()
        {
            var existing = new[] { new Exercise { Name = "Жим лёжа" } };
            Assert.False(ValidationHelper.ValidateExercise(" жим ЛЁЖА ", "Описание", existing, out _));
            Assert.False(ValidationHelper.ValidateExercise(new string('А', 101), "", Array.Empty<Exercise>(), out _));
            Assert.True(ValidationHelper.ValidateExercise("Новое упражнение", "Описание", existing, out _));
        }

        [Fact]
        public void ValidateDayPlan_EmptyTrainingRejectedAndRestDayAllowed()
        {
            var training = new DayPlan { Title = "", Notes = "", MuscleGroupId = null, IsRestDay = false };
            var rest = new DayPlan { Title = "", Notes = "", MuscleGroupId = null, IsRestDay = true };
            Assert.False(ValidationHelper.ValidateDayPlan(training, out _));
            Assert.True(ValidationHelper.ValidateDayPlan(rest, out _));
        }

        [Fact]
        public void SetLog_Volume_MultipliesDecimalWeightByReps()
        {
            var set = new SetLog { Weight = 62.5m, Reps = 8 };
            Assert.Equal(500m, set.Volume);
        }
    }

    /// <summary>Модульные тесты расчёта статистики без обращения к базе данных.</summary>
    public class WorkoutStatisticsCalculatorTests
    {
        [Fact]
        public void Calculate_UsesOnlyCompletedSessions()
        {
            var chest = new MuscleGroup { MuscleGroupId = 1, Name = "Грудь" };
            var back = new MuscleGroup { MuscleGroupId = 2, Name = "Спина" };
            var bench = new Exercise { ExerciseId = 1, Name = "Жим", MuscleGroupId = 1 };
            var completed = new WorkoutSession
            {
                Status = "Completed",
                SetLogs = new List<SetLog>
                {
                    new() { Weight = 60m, Reps = 10, Exercise = bench },
                    new() { Weight = 65m, Reps = 8, Exercise = bench }
                }
            };
            var active = new WorkoutSession
            {
                Status = "Active",
                SetLogs = new List<SetLog> { new() { Weight = 100m, Reps = 5, Exercise = bench } }
            };

            var result = WorkoutStatisticsCalculator.Calculate(new[] { completed, active }, new[] { chest, back });

            Assert.Equal(1, result.TotalWorkouts);
            Assert.Equal(2, result.TotalSets);
            Assert.Equal(18, result.TotalReps);
            Assert.Equal(1120m, result.TotalVolume);
            var onlyGroup = Assert.Single(result.MuscleGroups);
            Assert.Equal("Грудь", onlyGroup.GroupName);
            Assert.Equal(2, onlyGroup.SetsCount);
            Assert.Equal(1120m, onlyGroup.Volume);
        }

        [Fact]
        public void Calculate_NoCompletedSessions_ReturnsZeroes()
        {
            var result = WorkoutStatisticsCalculator.Calculate(Array.Empty<WorkoutSession>(), Array.Empty<MuscleGroup>());
            Assert.Equal(0, result.TotalWorkouts);
            Assert.Equal(0, result.TotalSets);
            Assert.Equal(0, result.TotalReps);
            Assert.Equal(0m, result.TotalVolume);
            Assert.Empty(result.MuscleGroups);
        }
    }

    /// <summary>Проверки конфигурации модели данных, не требующие подключения к серверу.</summary>
    public class ModelConfigurationTests
    {
        [Fact]
        public void Model_ProtectsHistoryAndLinksWorkoutSessionsToUsers()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ModelOnly;Integrated Security=True;TrustServerCertificate=True")
                .Options;
            using var context = new AppDbContext(options);

            var setExerciseFk = context.Model.FindEntityType(typeof(SetLog))!.GetForeignKeys()
                .Single(fk => fk.PrincipalEntityType.ClrType == typeof(Exercise));
            var sessionUserFk = context.Model.FindEntityType(typeof(WorkoutSession))!.GetForeignKeys()
                .Single(fk => fk.PrincipalEntityType.ClrType == typeof(User));
            var loginIndex = context.Model.FindEntityType(typeof(User))!.GetIndexes()
                .Single(i => i.Properties.Count == 1 && i.Properties[0].Name == nameof(User.Login));

            Assert.Equal(DeleteBehavior.Restrict, setExerciseFk.DeleteBehavior);
            Assert.Equal(DeleteBehavior.Cascade, sessionUserFk.DeleteBehavior);
            Assert.True(loginIndex.IsUnique);
            Assert.Equal("UX_Users_Login", loginIndex.GetDatabaseName());
        }
    }

    /// <summary>Проверки сценариев тренировки без обращения к базе данных.</summary>
    public class WorkoutViewModelTests
    {
        [Fact]
        public void ConstructorAndEmptyScheduleRefresh_DoNotShowModalWarnings()
        {
            var dialogs = new FakeDialogs();
            var facade = new FakeFacade { Days = new List<DayPlan>() };
            var vm = new WorkoutViewModel(facade, new Session { CurrentUser = new User { UserId = 7 } }, dialogs);

            Assert.Equal(0, dialogs.WarningCount);
            vm.Refresh();

            Assert.Equal(0, dialogs.WarningCount);
            Assert.True(vm.IsScheduleEmpty);
            Assert.False(vm.IsWorkoutActive);
        }

        [Fact]
        public void Refresh_AutoSelectsPlannedDayAndPrefillsLastSet()
        {
            var dialogs = new FakeDialogs();
            var exercise = new Exercise { ExerciseId = 1, Name = "Жим штанги лежа", MuscleGroupId = 1 };
            var today = new DayPlan { DayPlanId = 5, DayOfWeek = "Ср", PlanDate = DateTime.Today, MuscleGroupId = 1, IsRestDay = false };
            var facade = new FakeFacade { Days = new List<DayPlan> { today }, Exercises = new List<Exercise> { exercise } };
            facade.Sets.Add(new SetLog { SetNumber = 1, ExerciseId = 1, Weight = 50m, Reps = 8, Exercise = exercise });
            var vm = new WorkoutViewModel(facade, new Session { CurrentUser = new User { UserId = 7 } }, dialogs);

            vm.Refresh();

            Assert.Same(today, vm.SelectedDay);
            Assert.True(vm.IsWorkoutActive);
            Assert.Single(vm.AvailableExercises);
            Assert.Equal(0, dialogs.WarningCount);
            vm.SelectedExercise = exercise;
            Assert.Equal(50m, vm.InputWeight);
            Assert.Equal(8, vm.InputReps);

            vm.IncreaseWeightCommand.Execute(null);
            vm.IncreaseRepsCommand.Execute(null);
            Assert.Equal(52.5m, vm.InputWeight);
            Assert.Equal(9, vm.InputReps);

            vm.AddSetCommand.Execute(null);
            Assert.Equal(2, vm.SetLogs.Count);
            Assert.Equal(2, vm.SessionSetsCount);
            Assert.Equal(50m * 8 + 52.5m * 9, vm.SessionVolume);
            Assert.Equal(0, dialogs.ErrorCount);
        }
    }

    /// <summary>Тестовый сервис диалогов, подсчитывающий предупреждения и ошибки.</summary>
    public sealed class FakeDialogs : IUserDialogService
    {
        public int WarningCount { get; private set; }
        public int ErrorCount { get; private set; }
        public void ShowInfo(string message, string caption) { }
        public void ShowWarning(string message, string caption) => WarningCount++;
        public void ShowError(string message, string caption) => ErrorCount++;
        public bool Confirm(string message, string caption) => true;
        public void ShowAbout() { }
    }

    /// <summary>Тестовый фасад, предоставляющий заранее подготовленные расписание, упражнения и подходы.</summary>
    public sealed class FakeFacade : IFitnessFacade
    {
        public List<DayPlan> Days { get; set; } = new();
        public List<Exercise> Exercises { get; set; } = new();
        public List<SetLog> Sets { get; } = new();
        private int _nextSetId = 100;

        public List<DayPlan> GetDaysForCurrentWeek(int userId) => Days;
        public List<Exercise> GetExercisesByMuscleGroup(int muscleGroupId) => Exercises.Where(e => e.MuscleGroupId == muscleGroupId).ToList();
        public WorkoutSession GetOrCreateSessionForDay(int userId, int dayPlanId) => new() { WorkoutSessionId = 1, DayPlanId = dayPlanId, Status = "Active" };
        public List<SetLog> GetSetsForSession(int sessionId) => Sets;

        public SetLog AddSet(int sessionId, int exerciseId, decimal weight, int reps, int setNumber)
        {
            var set = new SetLog { SetLogId = _nextSetId++, WorkoutSessionId = sessionId, ExerciseId = exerciseId, Weight = weight, Reps = reps, SetNumber = setNumber };
            Sets.Add(set);
            return set;
        }

        public void CompleteSession(int sessionId) { }
        public List<WorkoutSession> GetUserSessionsForStatistics(int userId) => new();
        public List<MuscleGroup> GetAllMuscleGroups() => new();
    }
}
