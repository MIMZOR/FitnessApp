using FitnessApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Data
{
    /// <summary>
    /// Первичное наполнение базы данных: создание схемы и начальный справочник упражнений.
    /// </summary>
    public static class DbInitializer
    {
        /// <summary>
        /// Создаёт схему базы данных при первом запуске и заполняет справочники групп мышц и упражнений,
        /// не дублируя уже существующие записи.
        /// </summary>
        /// <param name="context">Контекст базы данных, в которой выполняется инициализация.</param>
        public static void Seed(AppDbContext context)
        {
            context.Database.EnsureCreated();
            UpgradeLegacySchema(context);

            if (context.MuscleGroups.Any()) return;

            var chest = new MuscleGroup { Name = "Грудь" };
            var back = new MuscleGroup { Name = "Спина" };
            var legs = new MuscleGroup { Name = "Ноги" };
            var arms = new MuscleGroup { Name = "Руки" };

            context.MuscleGroups.AddRange(chest, back, legs, arms);
            context.SaveChanges();

            context.Exercises.AddRange(
                new Exercise
                {
                    Name = "Жим штанги лежа",
                    Description = "Базовое упражнение для грудных мышц. Лягте на скамью, опустите штангу к груди и выжмите вверх.",
                    MuscleGroupId = chest.MuscleGroupId,
                    IsCustom = false
                },
                new Exercise
                {
                    Name = "Отжимания от пола",
                    Description = "Универсальное упражнение с собственным весом. Следите за прямой спиной и локтями.",
                    MuscleGroupId = chest.MuscleGroupId,
                    IsCustom = false
                },
                new Exercise
                {
                    Name = "Становая тяга",
                    Description = "Одно из лучших базовых упражнений. Тяните штангу за счет ног и спины, держите спину прямой.",
                    MuscleGroupId = back.MuscleGroupId,
                    IsCustom = false
                },
                new Exercise
                {
                    Name = "Приседания со штангой",
                    Description = "Король упражнений для ног. Колени не должны выходить за носки, спина прямая.",
                    MuscleGroupId = legs.MuscleGroupId,
                    IsCustom = false
                }
            );
            context.SaveChanges();
        }

        /// <summary>
        /// Идемпотентно дополняет ранее созданную базу ограничениями модели:
        /// внешним ключом сессий к пользователю, уникальностью логина и запретом каскадного удаления подходов.
        /// Для новой базы все ограничения уже созданы EnsureCreated, поэтому метод не изменяет схему.
        /// </summary>
        /// <param name="context">Контекст базы данных, схема которой проверяется.</param>
        private static void UpgradeLegacySchema(AppDbContext context)
        {
            const string sql = """
                IF OBJECT_ID(N'[dbo].[WorkoutSessions]', N'U') IS NOT NULL
                   AND OBJECT_ID(N'[dbo].[FK_WorkoutSessions_Users_UserId]', N'F') IS NULL
                BEGIN
                    ALTER TABLE [WorkoutSessions] WITH CHECK ADD CONSTRAINT [FK_WorkoutSessions_Users_UserId]
                        FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE;
                END;

                IF EXISTS (SELECT 1 FROM sys.foreign_keys
                           WHERE name = N'FK_SetLogs_Exercises_ExerciseId' AND delete_referential_action_desc = N'CASCADE')
                BEGIN
                    ALTER TABLE [SetLogs] DROP CONSTRAINT [FK_SetLogs_Exercises_ExerciseId];
                    ALTER TABLE [SetLogs] WITH CHECK ADD CONSTRAINT [FK_SetLogs_Exercises_ExerciseId]
                        FOREIGN KEY ([ExerciseId]) REFERENCES [Exercises] ([ExerciseId]) ON DELETE NO ACTION;
                END;

                IF OBJECT_ID(N'[dbo].[Users]', N'U') IS NOT NULL
                   AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Users_Login' AND object_id = OBJECT_ID(N'[dbo].[Users]'))
                   AND NOT EXISTS (SELECT [Login] FROM [Users] GROUP BY [Login] HAVING COUNT(*) > 1)
                BEGIN
                    CREATE UNIQUE INDEX [UX_Users_Login] ON [Users] ([Login]);
                END;
                """;
            context.Database.ExecuteSqlRaw(sql);
        }
    }
}
