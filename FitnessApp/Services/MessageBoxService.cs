using System.Linq;
using System.Windows;
using FitnessApp.Services.Interfaces;
using FitnessApp.Views;

namespace FitnessApp.Services
{
    /// <summary>
    /// Реализация пользовательских диалогов на основе стандартного WPF MessageBox.
    /// </summary>
    public class MessageBoxService : IUserDialogService
    {
        /// <summary>
        /// Показывает информационное сообщение.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="caption">Заголовок окна.</param>
        public void ShowInfo(string message, string caption)
        {
            MessageBox.Show(message, caption, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// Показывает предупреждение.
        /// </summary>
        /// <param name="message">Текст предупреждения.</param>
        /// <param name="caption">Заголовок окна.</param>
        public void ShowWarning(string message, string caption)
        {
            MessageBox.Show(message, caption, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        /// <summary>
        /// Показывает сообщение об ошибке.
        /// </summary>
        /// <param name="message">Текст ошибки.</param>
        /// <param name="caption">Заголовок окна.</param>
        public void ShowError(string message, string caption)
        {
            MessageBox.Show(message, caption, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        /// <summary>
        /// Запрашивает подтверждение действия.
        /// </summary>
        /// <param name="message">Текст вопроса.</param>
        /// <param name="caption">Заголовок окна.</param>
        /// <returns>true, если пользователь выбрал «Да»; иначе false.</returns>
        public bool Confirm(string message, string caption)
        {
            return MessageBox.Show(message, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
        }

        /// <summary>
        /// Открывает окно «О проекте» с владельцем — текущим активным окном приложения.
        /// </summary>
        public void ShowAbout()
        {
            var owner = Application.Current?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            var window = new AboutWindow();
            if (owner != null && !ReferenceEquals(owner, window))
            {
                window.Owner = owner;
            }
            window.ShowDialog();
        }
    }
}
