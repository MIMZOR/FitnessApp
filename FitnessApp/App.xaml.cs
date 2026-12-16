using FitnessApp.Data;
using FitnessApp.Services;
using FitnessApp.Services.Facades;
using FitnessApp.Services.Interfaces;
using FitnessApp.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Threading;

namespace FitnessApp
{
    /// <summary>
    /// Точка входа приложения: настраивает внедрение зависимостей,
    /// инициализирует базу данных и открывает окно авторизации.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Глобальный контейнер сервисов приложения, созданный в OnStartup.
        /// </summary>
        public static IServiceProvider Services { get; private set; } = null!;

        /// <summary>
        /// Запускает приложение, регистрирует сервисы и модели представления,
        /// инициализирует базу данных и открывает окно входа. Ошибки запуска перехватываются
        /// и выводятся пользователю без аварийного завершения.
        /// </summary>
        /// <param name="e">Аргументы запуска приложения.</param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            DispatcherUnhandledException += OnDispatcherUnhandledException;

            try
            {
                var services = new ServiceCollection();

                services.AddDbContextFactory<AppDbContext>(opt =>
                    opt.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=FitnessAppDb;Integrated Security=True;TrustServerCertificate=True"));

                services.AddSingleton<ISession, Session>();
                services.AddSingleton<INavigationService, NavigationService>();
                services.AddSingleton<IUserDialogService, MessageBoxService>();
                services.AddTransient<IAuthService, AuthService>();
                services.AddTransient<IExerciseService, ExerciseService>();
                services.AddTransient<IScheduleService, ScheduleService>();
                services.AddTransient<IFitnessFacade, FitnessFacade>();

                services.AddTransient<AuthViewModel>();
                services.AddTransient<ExerciseViewModel>();
                services.AddTransient<ScheduleViewModel>();
                services.AddTransient<WorkoutViewModel>();
                services.AddTransient<StatisticsViewModel>();
                services.AddTransient<DashboardViewModel>();

                Services = services.BuildServiceProvider();

                var factory = Services.GetRequiredService<IDbContextFactory<AppDbContext>>();
                using (var context = factory.CreateDbContext())
                {
                    DbInitializer.Seed(context);
                }

                Services.GetRequiredService<INavigationService>().ShowLogin();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось запустить приложение. Проверьте доступность SQL Server LocalDB и корректность базы FitnessAppDb.\n\nПодробности: {ex.Message}",
                    "Ошибка запуска FitnessApp",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Shutdown(1);
            }
        }

        /// <summary>
        /// Перехватывает необработанные исключения потока WPF, информирует пользователя и предотвращает аварийный останов.
        /// </summary>
        /// <param name="sender">Источник события диспетчера.</param>
        /// <param name="e">Аргументы необработанного исключения с возможностью установить обработанный признак.</param>
        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            e.Handled = true;
            MessageBox.Show(
                $"Произошла непредвиденная ошибка. Операция отменена, данные не были изменены.\n\nПодробности: {e.Exception.Message}",
                "Ошибка FitnessApp",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }

        /// <summary>
        /// Освобождает контейнер внедрения зависимостей при завершении приложения.
        /// </summary>
        /// <param name="e">Аргументы завершения приложения.</param>
        protected override void OnExit(ExitEventArgs e)
        {
            (Services as IDisposable)?.Dispose();
            base.OnExit(e);
        }
    }
}
