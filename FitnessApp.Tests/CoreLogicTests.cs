using System;
using System.Collections.Generic;
using System.Linq;
using FitnessApp.Converters;
using FitnessApp.Data;
using FitnessApp.Helpers;
using FitnessApp.Models;
using FitnessApp.Services;
using FitnessApp.Services.States;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FitnessApp.Tests
{
    /// <summary>Модульные тесты хеширования и проверки паролей.</summary>
    public class PasswordHasherTests
    {
        /// <summary>Проверяет, что случайная соль даёт разные хеши для одного и того же пароля.</summary>
        [Fact]
        public void HashPassword_SamePassword_ProducesDifferentSaltedHashes()
        {
            string h1 = PasswordHasher.HashPassword("TestPass1");
            string h2 = PasswordHasher.HashPassword("TestPass1");
            Assert.NotEqual(h1, h2);
            Assert.StartsWith("PBKDF2$", h1);
        }

        /// <summary>Проверяет успешную проверку правильного пароля по новому хешу PBKDF2.</summary>
        [Fact]
        public void VerifyPassword_Pbkdf2Hash_AcceptsCorrectPassword()
        {
            string hash = PasswordHasher.HashPassword("TestPass1");
            Assert.True(PasswordHasher.VerifyPassword("TestPass1", hash));
        }

        /// <summary>Проверяет отклонение неверного пароля для хеша PBKDF2.</summary>
        [Fact]
        public void VerifyPassword_Pbkdf2Hash_RejectsWrongPassword()
        {
            string hash = PasswordHasher.HashPassword("TestPass1");
            Assert.False(PasswordHasher.VerifyPassword("TestPass2", hash));
        }

        /// <summary>Проверяет, что устаревший SHA-256 хеш всё ещё позволяет выполнить вход и затем может быть заменён.</summary>
        [Fact]
        public void VerifyPassword_LegacySha256_AcceptsOnlyCorrectPassword()
        {
            string legacy = PasswordHasher.ComputeSha256Hash("TestPass1");
            Assert.True(PasswordHasher.IsLegacyHash(legacy));
            Assert.True(PasswordHasher.VerifyPassword("TestPass1", legacy));
            Assert.False(PasswordHasher.VerifyPassword("TestPass2", legacy));
        }

        /// <summary>Проверяет, что некорректные строки не принимаются как сохранённый хеш.</summary>
        /// <param name="malformed">Строка, не являющаяся корректным хешем.</param>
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

        /// <summary>Проверяет характеристики устаревшей функции SHA-256, используемой только для совместимости.</summary>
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
        /// <summary>Проверяет, что активное состояние разрешает запись и завершение тренировки.</summary>
        [Fact]
        public void ActiveState_AllowsAddingSetsAndFinishing()
        {
            var state = new ActiveWorkoutState();
            Assert.True(state.CanAddSet);
            Assert.True(state.CanFinish);
            Assert.Contains("активна", state.GetStatusMessage());
        }

        /// <summary>Проверяет, что завершённое состояние запрещает запись и повторное завершение.</summary>
        [Fact]
        public void CompletedState_BlocksAddingSetsAndFinishing()
        {
            var state = new CompletedWorkoutState();
            Assert.False(state.CanAddSet);
            Assert.False(state.CanFinish);
            Assert.Contains("завершена", state.GetStatusMessage());
        }

        /// <summary>Проверяет, что пустой тренировочный день определяется как незаполненный.</summary>
        [Fact]
        public void DayPlan_EmptyDay_IsEmpty()
        {
            var day = new DayPlan { Title = "", MuscleGroupId = null, IsRestDay = false };
            Assert.True(day.IsEmpty);
        }

        /// <summary>Проверяет, что наличие названия и группы мышц делает день заполненным.</summary>
        [Fact]
        public void DayPlan_FilledDay_IsNotEmpty()
        {
            var day = new DayPlan { Title = "Грудь", MuscleGroupId = 1, IsRestDay = false };
            Assert.False(day.IsEmpty);
        }

        /// <summary>Проверяет, что день отдыха не считается незаполненным тренировочным днём.</summary>
        [Fact]
        public void DayPlan_RestDay_IsNotEmpty()
        {
            var day = new DayPlan { Title = "", MuscleGroupId = null, IsRestDay = true };
            Assert.False(day.IsEmpty);
        }

        /// <summary>Проверяет преобразование сокращённого дня недели в полное русское название.</summary>
        /// <param name="shortName">Сокращённое либо неизвестное обозначение дня.</param>
        /// <param name="expected">Ожидаемое отображаемое название.</param>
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
        /// <summary>Проверяет, что для каждого из семи дней возвращается понедельник той же недели.</summary>
        /// <param name="date">Проверяемая дата внутри недели 14–20 декабря 2026 года.</param>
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
    }

    /// <summary>Модульные тесты валидации пользовательских данных.</summary>
    public class ValidationHelperTests
    {
        /// <summary>Проверяет, что корректные регистрационные данные принимаются.</summary>
        [Fact]
        public void ValidateRegistration_ValidData_ReturnsTrue()
        {
            Assert.True(ValidationHelper.ValidateRegistration("Тест", "probe_user", "TestPass1", out string error));
            Assert.Equal(string.Empty, error);
        }

        /// <summary>Проверяет отклонение регистрационных данных, не удовлетворяющих правилам.</summary>
        /// <param name="firstName">Проверяемое имя.</param>
        /// <param name="login">Проверяемый логин.</param>
        /// <param name="password">Проверяемый пароль.</param>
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

        /// <summary>Проверяет границы веса и количества повторений для подхода.</summary>
        /// <param name="weight">Вес подхода.</param>
        /// <param name="reps">Количество повторений.</param>
        /// <param name="expected">Ожидаемый результат проверки.</param>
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

        /// <summary>Проверяет запрет дубликата упражнения без учёта регистра и ограничения длины.</summary>
        [Fact]
        public void ValidateExercise_DuplicateAndTooLongName_ReturnsFalse()
        {
            var existing = new[] { new Exercise { Name = "Жим лёжа" } };
            Assert.False(ValidationHelper.ValidateExercise(" жим ЛЁЖА ", "Описание", existing, out _));
            Assert.False(ValidationHelper.ValidateExercise(new string('А', 101), "", Array.Empty<Exercise>(), out _));
            Assert.True(ValidationHelper.ValidateExercise("Новое упражнение", "Описание", existing, out _));
        }

        /// <summary>Проверяет валидацию плана дня: пустой тренировочный день отклоняется, день отдыха допускается.</summary>
        [Fact]
        public void ValidateDayPlan_EmptyTrainingRejectedAndRestDayAllowed()
        {
            var training = new DayPlan { Title = "", Notes = "", MuscleGroupId = null, IsRestDay = false };
            var rest = new DayPlan { Title = "", Notes = "", MuscleGroupId = null, IsRestDay = true };
            Assert.False(ValidationHelper.ValidateDayPlan(training, out _));
            Assert.True(ValidationHelper.ValidateDayPlan(rest, out _));
        }
    }

    /// <summary>Модульные тесты расчёта статистики без обращения к базе данных.</summary>
    public class WorkoutStatisticsCalculatorTests
    {
        /// <summary>Проверяет, что активные тренировки не входят в итоги и статистику по группам мышц.</summary>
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

        /// <summary>Проверяет нулевые итоги при отсутствии завершённых тренировок.</summary>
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
        /// <summary>Проверяет запрет каскадного удаления подходов вместе с упражнением, внешний ключ пользователя и уникальность логина.</summary>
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
}
