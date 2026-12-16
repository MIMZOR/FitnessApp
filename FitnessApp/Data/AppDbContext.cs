using Microsoft.EntityFrameworkCore;
using FitnessApp.Models;

namespace FitnessApp.Data
{
    /// <summary>
    /// Контекст базы данных приложения «Фитнес-дневник» (EF Core, SQL Server LocalDB).
    /// </summary>
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public DbSet<WeekPlan> WeekPlans { get; set; }

        public DbSet<DayPlan> DayPlans { get; set; }

        public DbSet<WorkoutSession> WorkoutSessions { get; set; }

        public DbSet<SetLog> SetLogs { get; set; }

        public DbSet<MuscleGroup> MuscleGroups { get; set; }

        public DbSet<Exercise> Exercises { get; set; }

        /// <summary>
        /// Создаёт контекст без явно переданных параметров; строка подключения задаётся в OnConfiguring.
        /// </summary>
        public AppDbContext() { }

        /// <summary>
        /// Создаёт контекст с параметрами, переданными контейнером внедрения зависимостей.
        /// </summary>
        /// <param name="options">Параметры конфигурации контекста EF Core.</param>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        /// <summary>
        /// Настраивает резервное подключение к локальной базе FitnessAppDb экземпляра MSSQLLocalDB.
        /// </summary>
        /// <param name="optionsBuilder">Построитель параметров контекста.</param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=FitnessAppDb;Trusted_Connection=True;MultipleActiveResultSets=true");
            }
        }

        /// <summary>
        /// Настраивает связи и правила удаления: история подходов защищена от каскадного удаления упражнения,
        /// а тренировочные сессии связаны с пользователем внешним ключом.
        /// </summary>
        /// <param name="modelBuilder">Построитель модели EF Core.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Login)
                .IsUnique()
                .HasDatabaseName("UX_Users_Login");

            modelBuilder.Entity<Exercise>()
                .HasOne(e => e.MuscleGroup)
                .WithMany(g => g.Exercises)
                .HasForeignKey(e => e.MuscleGroupId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SetLog>()
                .HasOne(s => s.Exercise)
                .WithMany()
                .HasForeignKey(s => s.ExerciseId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorkoutSession>()
                .HasOne(s => s.User)
                .WithMany(u => u.WorkoutSessions)
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
