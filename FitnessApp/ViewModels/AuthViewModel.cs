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
        [ObservableProperty] private string _regPasswordConfirm = string.Empty;
        [ObservableProperty] private string _validationError = string.Empty;
        [ObservableProperty] private bool _isBusy;
        [ObservableProperty] private int _selectedAuthTab;

        public AuthViewModel(IAuthService authService, INavigationService navigationService, ISession session, IUserDialogService dialogs)
        {
            _authService = authService;
            _navigationService = navigationService;
            _session = session;
            _dialogs = dialogs;
        }

        partial void OnSelectedAuthTabChanged(int value)
        {
            ValidationError = string.Empty;
        }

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

            if (!string.Equals(RegPassword, RegPasswordConfirm, StringComparison.Ordinal))
            {
                ValidationError = "Пароли не совпадают. Введите одинаковый пароль в оба поля.";
                _dialogs.ShowWarning(ValidationError, "Пароли не совпадают");
                return;
            }

            try
            {
                IsBusy = true;
                if (_authService.Register(Login, FirstName, RegPassword))
                {
                    RegPassword = string.Empty;
                    RegPasswordConfirm = string.Empty;
                    Password = string.Empty;
                    SelectedAuthTab = 0;
                    _dialogs.ShowInfo("Аккаунт создан! Теперь войдите, используя выбранный логин и пароль.", "Регистрация завершена");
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
