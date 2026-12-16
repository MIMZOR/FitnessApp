using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessApp.Helpers;
using FitnessApp.Services.Interfaces;

namespace FitnessApp.ViewModels
{
    /// <summary>
    /// Модель представления окна авторизации и регистрации.
    /// </summary>
    public partial class AuthViewModel : ObservableObject
    {
        private readonly IAuthService _authService;
        private readonly INavigationService _navigationService;
        private readonly ISession _session;
        private readonly IUserDialogService _dialogs;

        [ObservableProperty] private string _login = string.Empty;
        [ObservableProperty] private string _password = string.Empty;
        [ObservableProperty] private string _firstName = string.Empty;
        [ObservableProperty] private string _regPassword = string.Empty;
        [ObservableProperty] private string _validationError = string.Empty;
        [ObservableProperty] private bool _isBusy;

        /// <summary>
        /// Создаёт модель представления аутентификации.
        /// </summary>
        /// <param name="authService">Сервис проверки учётных данных.</param>
        /// <param name="navigationService">Сервис перехода между окнами.</param>
        /// <param name="session">Хранилище текущего пользователя.</param>
        /// <param name="dialogs">Сервис информационных и ошибочных сообщений.</param>
        public AuthViewModel(IAuthService authService, INavigationService navigationService, ISession session, IUserDialogService dialogs)
        {
            _authService = authService;
            _navigationService = navigationService;
            _session = session;
            _dialogs = dialogs;
        }

        /// <summary>
        /// Выполняет вход, проверяет учётные данные и открывает главное окно при успехе.
        /// </summary>
        [RelayCommand]
        private void LoginAction()
        {
            if (IsBusy) return;
            ValidationError = string.Empty;

            if (!ValidationHelper.ValidateLogin(Login, Password, out string error))
            {
                ValidationError = error;
                _dialogs.ShowWarning(error, "Внимание");
                return;
            }

            try
            {
                IsBusy = true;
                var user = _authService.Login(Login, Password);
                if (user != null)
                {
                    _session.CurrentUser = user;
                    Password = string.Empty;
                    _navigationService.ShowDashboard(user);
                }
                else
                {
                    ValidationError = "Неверный логин или пароль!";
                    _dialogs.ShowWarning("Неверный логин или пароль!", "Ошибка входа");
                }
            }
            catch (Exception ex)
            {
                ValidationError = "Не удалось выполнить вход. Проверьте доступность базы данных.";
                _dialogs.ShowError($"Не удалось выполнить вход: {ex.Message}", "Ошибка базы данных");
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Проверяет регистрационные данные и создаёт новую учётную запись.
        /// </summary>
        [RelayCommand]
        private void RegisterAction()
        {
            if (IsBusy) return;
            ValidationError = string.Empty;

            if (!ValidationHelper.ValidateRegistration(FirstName, Login, RegPassword, out string error))
            {
                ValidationError = error;
                _dialogs.ShowWarning(error, "Ошибка валидации");
                return;
            }

            try
            {
                IsBusy = true;
                if (_authService.Register(Login, FirstName, RegPassword))
                {
                    RegPassword = string.Empty;
                    _dialogs.ShowInfo("Успешно зарегистрирован! Теперь войдите.", "Успех");
                }
                else
                {
                    ValidationError = "Пользователь с таким логином уже существует или данные отклонены сервисом.";
                    _dialogs.ShowWarning(ValidationError, "Ошибка регистрации");
                }
            }
            catch (Exception ex)
            {
                ValidationError = "Не удалось завершить регистрацию. Проверьте доступность базы данных.";
                _dialogs.ShowError($"Не удалось зарегистрировать пользователя: {ex.Message}", "Ошибка базы данных");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
