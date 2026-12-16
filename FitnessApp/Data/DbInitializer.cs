using FitnessApp.Models;

namespace FitnessApp.Data
{
    /// <summary>
    /// Первичное наполнение базы данных: создание схемы и начальный справочник упражнений.
    /// </summary>
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            context.Database.EnsureCreated();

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
    }
}