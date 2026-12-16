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
        /// <summary>
        /// Инициализирует компоненты окна входа и регистрации.
        /// </summary>
        public LoginView()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Передаёт введённый пароль входа из PasswordBox в модель представления без хранения в обычном текстовом поле.
        /// </summary>
        /// <param name="sender">Элемент PasswordBox, в котором изменён пароль.</param>
        /// <param name="e">Аргументы события изменения пароля.</param>
        private void LoginPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is AuthViewModel vm)
            {
                vm.Password = ((PasswordBox)sender).Password;
            }
        }

        /// <summary>
        /// Передаёт пароль регистрации из PasswordBox в модель представления.
        /// </summary>
        /// <param name="sender">Элемент PasswordBox, в котором изменён пароль.</param>
        /// <param name="e">Аргументы события изменения пароля.</param>
        private void RegPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is AuthViewModel vm)
            {
                vm.RegPassword = ((PasswordBox)sender).Password;
            }
        }
    }
}
