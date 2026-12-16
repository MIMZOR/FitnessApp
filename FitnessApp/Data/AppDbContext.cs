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

        public AppDbContext() { }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=FitnessAppDb;Trusted_Connection=True;MultipleActiveResultSets=true");
            }
        }
    }
}