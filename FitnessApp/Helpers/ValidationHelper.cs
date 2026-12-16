using System.Text.RegularExpressions;

namespace FitnessApp.Helpers
{
    /// <summary>
    /// Класс для валидации пользовательского ввода при регистрации и авторизации.
    /// </summary>
    public static class ValidationHelper
    {
        public static bool ValidateRegistration(string firstName, string login, string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(firstName))
            {
                errorMessage = "Введите имя.";
                return false;
            }
            if (firstName.Length < 2 || firstName.Length > 50)
            {
                errorMessage = "Имя должно содержать от 2 до 50 символов.";
                return false;
            }
            if (!Regex.IsMatch(firstName, @"^[А-Яа-яЁёA-Za-z]+$"))
            {
                errorMessage = "Имя может содержать только буквы (без пробелов и цифр).";
                return false;
            }

            if (string.IsNullOrWhiteSpace(login))
            {
                errorMessage = "Введите логин.";
                return false;
            }
            if (login.Length < 4 || login.Length > 20)
            {
                errorMessage = "Логин должен содержать от 4 до 20 символов.";
                return false;
            }
            if (!Regex.IsMatch(login, @"^[A-Za-z0-9_]+$"))
            {
                errorMessage = "Логин может содержать только латинские буквы, цифры и символ '_' (без пробелов).";
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Введите пароль.";
                return false;
            }
            if (password.Length < 6 || password.Length > 32)
            {
                errorMessage = "Пароль должен содержать от 6 до 32 символов.";
                return false;
            }
            if (!Regex.IsMatch(password, @"[A-Z]"))
            {
                errorMessage = "Пароль должен содержать хотя бы одну заглавную латинскую букву (A-Z).";
                return false;
            }
            if (!Regex.IsMatch(password, @"[a-z]"))
            {
                errorMessage = "Пароль должен содержать хотя бы одну строчную латинскую букву (a-z).";
                return false;
            }
            if (!Regex.IsMatch(password, @"[0-9]"))
            {
                errorMessage = "Пароль должен содержать хотя бы одну цифру (0-9).";
                return false;
            }
            if (Regex.IsMatch(password, @"\s"))
            {
                errorMessage = "Пароль не должен содержать пробелы.";
                return false;
            }

            return true;
        }

        public static bool ValidateLogin(string login, string password, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Введите логин и пароль.";
                return false;
            }
            return true;
        }
    }
}