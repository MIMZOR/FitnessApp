using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessApp.Helpers;
using FitnessApp.Services.Interfaces;
using System.Windows;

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

        [ObservableProperty] private string _login = string.Empty;
        [ObservableProperty] private string _password = string.Empty;
        [ObservableProperty] private string _firstName = string.Empty;
        [ObservableProperty] private string _regPassword = string.Empty;
        [ObservableProperty] private string _validationError = string.Empty;

        public AuthViewModel(IAuthService authService, INavigationService navigationService, ISession session)
        {
            _authService = authService;
            _navigationService = navigationService;
            _session = session;
        }

        [RelayCommand]
        private void LoginAction()
        {
            _validationError = string.Empty;

            if (!ValidationHelper.ValidateLogin(Login, Password, out string error))
            {
                _validationError = error;
                MessageBox.Show(error, "Внимание");
                return;
            }

            var user = _authService.Login(Login, Password);
            if (user != null)
            {
                _session.CurrentUser = user;
                _navigationService.ShowDashboard(user);
            }
            else
            {
                _validationError = "Неверный логин или пароль!";
                MessageBox.Show("Неверный логин или пароль!", "Ошибка");
            }
        }


        [RelayCommand]
        private void RegisterAction()
        {
            _validationError = string.Empty;

            if (!ValidationHelper.ValidateRegistration(FirstName, Login, RegPassword, out string error))
            {
                _validationError = error;
                MessageBox.Show(error, "Ошибка валидации");
                return;
            }

            if (_authService.Register(Login, FirstName, RegPassword))
            {
                MessageBox.Show("Успешно зарегистрирован! Теперь войдите.", "Успех");
            }
            else
            {
                _validationError = "Пользователь с таким логином уже существует!";
                MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка");
            }
        }
    }
}