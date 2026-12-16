using FitnessApp.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace FitnessApp.Views
{
    /// <summary>
    /// Окно входа и регистрации пользователя.
    /// </summary>
    public partial class LoginView : Window
    {
        public LoginView()
        {
            InitializeComponent();
        }

        private void LoginPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is AuthViewModel vm)
            {
                vm.Password = ((PasswordBox)sender).Password;
            }
        }

        private void RegPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is AuthViewModel vm)
            {
                vm.RegPassword = ((PasswordBox)sender).Password;
            }
        }
    }
}