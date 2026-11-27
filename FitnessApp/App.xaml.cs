using System;
using System.Windows;
using FitnessApp.Data;
using FitnessApp.Navigation;
using FitnessApp.Services;
using FitnessApp.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessApp
{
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