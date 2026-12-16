using System.Windows;

namespace FitnessApp.Views
{
    /// <summary>
    /// Главное окно приложения: отображает боковое меню и рабочую область,
    /// содержимое которой определяется привязкой к DashboardViewModel.
    /// </summary>
    public partial class DashboardWindow : Window
    {
        public DashboardWindow()
        {
            InitializeComponent();
        }
    }
}
