using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessApp.Navigation;
using FitnessApp.Services;

namespace FitnessApp.ViewModels
{
    public partial class AuthViewModel : ObservableObject
    {
        private readonly IAuthService _auth;
        private readonly INavigationService _nav;
        private readonly ISession _session;

        [ObservableProperty] private string _login = string.Empty;
        [ObservableProperty] private string _password = string.Empty;
        [ObservableProperty] private string _firstName = string.Empty;
        [ObservableProperty] private string _regPassword = string.Empty;

        public AuthViewModel(IAuthService auth, INavigationService nav, ISession session)
        {
            _auth = auth;
            _nav = nav;
            _session = session;
        }

        [RelayCommand]
        private void LoginAction()
        {
            var user = _auth.Login(Login, Password);
            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка");
                return;
            }
            _session.CurrentUser = user;
            _nav.ShowDashboard(user);
        }

        [RelayCommand]
        private void RegisterAction()
        {
            if (_auth.Register(Login, FirstName, RegPassword))
                MessageBox.Show("Успешно зарегистрирован! Теперь войдите.", "Успех");
            else
                MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка");
        }
    }
}