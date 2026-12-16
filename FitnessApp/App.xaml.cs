using FitnessApp.Data;
using FitnessApp.Services;
using FitnessApp.Services.Facades;
using FitnessApp.Services.Interfaces;
using FitnessApp.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace FitnessApp
{
    /// <summary>
    /// Точка входа приложения: настраивает внедрение зависимостей,
    /// инициализирует базу данных и открывает окно авторизации.
    /// </summary>
    public partial class App : Application
    {
        public static IServiceProvider Services { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            services.AddDbContextFactory<AppDbContext>(opt =>
                opt.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=FitnessAppDb;Integrated Security=True;TrustServerCertificate=True"));

            services.AddSingleton<ISession, Session>();
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddTransient<IAuthService, AuthService>();
            services.AddTransient<IExerciseService, ExerciseService>();
            services.AddTransient<IScheduleService, ScheduleService>();

            services.AddTransient<AuthViewModel>();
            services.AddTransient<ExerciseViewModel>();
            services.AddTransient<ScheduleViewModel>();
            services.AddTransient<FitnessFacade>();
            services.AddTransient<WorkoutViewModel>();
            services.AddTransient<StatisticsViewModel>();

            Services = services.BuildServiceProvider();

            var factory = Services.GetRequiredService<IDbContextFactory<AppDbContext>>();
            using (var context = factory.CreateDbContext())
            {
                DbInitializer.Seed(context);
            }

            Services.GetRequiredService<INavigationService>().ShowLogin();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            (Services as IDisposable)?.Dispose();
            base.OnExit(e);
        }
    }
}