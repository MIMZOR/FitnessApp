using Microsoft.EntityFrameworkCore;
using FitnessApp.Models;

namespace FitnessApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<WeekPlan> WeekPlans => Set<WeekPlan>();
        public DbSet<DayPlan> DayPlans => Set<DayPlan>();
        public DbSet<WorkoutSession> WorkoutSessions => Set<WorkoutSession>();
        public DbSet<SetLog> SetLogs => Set<SetLog>();
        public DbSet<MuscleGroup> MuscleGroups => Set<MuscleGroup>();
        public DbSet<Exercise> Exercises => Set<Exercise>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<WeekPlan>()
                .HasOne(w => w.User).WithMany(u => u.WeekPlans)
                .HasForeignKey(w => w.UserId).OnDelete(DeleteBehavior.Cascade);

            mb.Entity<DayPlan>()
                .HasOne(d => d.WeekPlan).WithMany(w => w.DayPlans)
                .HasForeignKey(d => d.WeekPlanId).OnDelete(DeleteBehavior.Cascade);

            mb.Entity<DayPlan>()
                .HasOne(d => d.MuscleGroup).WithMany()
                .HasForeignKey(d => d.MuscleGroupId).OnDelete(DeleteBehavior.SetNull);

            mb.Entity<WorkoutSession>()
                .HasOne(s => s.DayPlan).WithMany(d => d.WorkoutSessions)
                .HasForeignKey(s => s.DayPlanId).OnDelete(DeleteBehavior.Cascade);

            mb.Entity<SetLog>()
                .HasOne(s => s.WorkoutSession).WithMany(w => w.SetLogs)
                .HasForeignKey(s => s.WorkoutSessionId).OnDelete(DeleteBehavior.Cascade);

            mb.Entity<Exercise>()
                .HasOne(e => e.MuscleGroup).WithMany(m => m.Exercises)
                .HasForeignKey(e => e.MuscleGroupId).OnDelete(DeleteBehavior.Restrict);

            mb.Entity<SetLog>().Property(s => s.Weight).HasColumnType("decimal(19,0)");
            mb.Entity<SetLog>().Property(s => s.DistanceM).HasColumnType("decimal(19,0)");
        }
    }
}