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
        public void ShowInfo(string message, string caption)
        {
            MessageBox.Show(message, caption, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public void ShowWarning(string message, string caption)
        {
            MessageBox.Show(message, caption, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public void ShowError(string message, string caption)
        {
            MessageBox.Show(message, caption, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public bool Confirm(string message, string caption)
        {
            return MessageBox.Show(message, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
        }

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
