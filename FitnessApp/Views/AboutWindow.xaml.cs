using System.Windows;

namespace FitnessApp.Views
{
    /// <summary>
    /// Окно с информацией о курсовом проекте: тема, исполнитель и краткое описание.
    /// Открывается из главного окна через пункт меню «О проекте».
    /// </summary>
    public partial class AboutWindow : Window
    {
        /// <summary>
        /// Конструктор окна «О проекте». Инициализирует компоненты интерфейса.
        /// </summary>
        public AboutWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Закрывает окно «О проекте».
        /// </summary>
        /// <param name="sender">Кнопка закрытия окна.</param>
        /// <param name="e">Аргументы события нажатия.</param>
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
