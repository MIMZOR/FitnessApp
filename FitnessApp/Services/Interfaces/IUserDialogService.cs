namespace FitnessApp.Services.Interfaces
{
    /// <summary>
    /// Контракт сервиса пользовательских диалогов, отделяющий модели представления от WPF MessageBox.
    /// </summary>
    public interface IUserDialogService
    {
        void ShowInfo(string message, string caption);

        void ShowWarning(string message, string caption);

        void ShowError(string message, string caption);

        bool Confirm(string message, string caption);

        void ShowAbout();
    }
}
