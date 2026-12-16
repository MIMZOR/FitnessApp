using System.Windows;

namespace FitnessApp.Views
{
    /// <summary>
    /// Главное окно приложения: отображает боковое меню и рабочую область,
    /// содержимое которой определяется привязкой к DashboardViewModel.
    /// </summary>
    public partial class DashboardWindow : Window
    {
        /// <summary>
        /// Инициализирует компоненты главного окна; модель представления задаётся сервисом навигации.
        /// </summary>
        public DashboardWindow()
        {
            InitializeComponent();
        }
    }
}
