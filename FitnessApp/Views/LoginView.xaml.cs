using FitnessApp.ViewModels;
using System.ComponentModel;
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
            DataContextChanged += OnDataContextChanged;
        }

        private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.OldValue is AuthViewModel oldVm) oldVm.PropertyChanged -= OnViewModelPropertyChanged;
            if (e.NewValue is AuthViewModel newVm) newVm.PropertyChanged += OnViewModelPropertyChanged;
        }

        private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (sender is not AuthViewModel vm) return;
            if (e.PropertyName == nameof(AuthViewModel.RegPassword) && string.IsNullOrEmpty(vm.RegPassword)) RegPasswordBox.Clear();
            if (e.PropertyName == nameof(AuthViewModel.RegPasswordConfirm) && string.IsNullOrEmpty(vm.RegPasswordConfirm)) RegPasswordConfirmBox.Clear();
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

        private void RegPasswordConfirmBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is AuthViewModel vm)
            {
                vm.RegPasswordConfirm = ((PasswordBox)sender).Password;
            }
        }
    }
}
