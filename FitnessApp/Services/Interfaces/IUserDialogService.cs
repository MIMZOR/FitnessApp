namespace FitnessApp.Services.Interfaces
{
    /// <summary>
    /// Контракт сервиса пользовательских диалогов, отделяющий модели представления от WPF MessageBox.
    /// </summary>
    public interface IUserDialogService
    {
        /// <summary>
        /// Показывает информационное сообщение.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="caption">Заголовок окна.</param>
        void ShowInfo(string message, string caption);

        /// <summary>
        /// Показывает предупреждение.
        /// </summary>
        /// <param name="message">Текст предупреждения.</param>
        /// <param name="caption">Заголовок окна.</param>
        void ShowWarning(string message, string caption);

        /// <summary>
        /// Показывает сообщение об ошибке.
        /// </summary>
        /// <param name="message">Текст ошибки.</param>
        /// <param name="caption">Заголовок окна.</param>
        void ShowError(string message, string caption);

        /// <summary>
        /// Запрашивает у пользователя подтверждение действия.
        /// </summary>
        /// <param name="message">Текст вопроса.</param>
        /// <param name="caption">Заголовок окна.</param>
        /// <returns>true, если пользователь выбрал «Да»; иначе false.</returns>
        bool Confirm(string message, string caption);

        /// <summary>
        /// Открывает модальное окно со сведениями о курсовом проекте.
        /// </summary>
        void ShowAbout();
    }
}
