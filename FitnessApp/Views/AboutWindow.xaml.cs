using System.Windows;

namespace FitnessApp.Views
{
    /// <summary>
    /// Окно с информацией о курсовом проекте: тема, исполнитель и краткое описание.
    /// Открывается из главного окна через пункт меню «О проекте».
    /// </summary>
    public partial class AboutWindow : Window
    {
        public AboutWindow()
        {
            InitializeComponent();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
