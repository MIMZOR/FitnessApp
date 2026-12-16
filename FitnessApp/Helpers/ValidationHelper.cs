using System.Text.RegularExpressions;
using FitnessApp.Models;

namespace FitnessApp.Helpers
{
    /// <summary>
    /// Класс для валидации пользовательского ввода при регистрации, авторизации,
    /// заполнении расписания, справочника упражнений и записи подходов.
    /// </summary>
    public static class ValidationHelper
    {
        /// <summary>
        /// Проверяет имя, логин и пароль при регистрации пользователя.
        /// </summary>
        /// <param name="firstName">Имя пользователя.</param>
        /// <param name="login">Логин учётной записи.</param>
        /// <param name="password">Открытый пароль.</param>
        /// <param name="errorMessage">Сообщение об ошибке либо пустая строка при успешной проверке.</param>
        /// <returns>true, если данные допустимы; иначе false.</returns>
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

        /// <summary>
        /// Проверяет заполнение логина и пароля перед входом.
        /// </summary>
        /// <param name="login">Логин учётной записи.</param>
        /// <param name="password">Открытый пароль.</param>
        /// <param name="errorMessage">Сообщение об ошибке либо пустая строка при успешной проверке.</param>
        /// <returns>true, если оба поля заполнены; иначе false.</returns>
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

        /// <summary>
        /// Проверяет название и описание нового упражнения на длину, непустоту и уникальность имени.
        /// </summary>
        /// <param name="name">Название упражнения.</param>
        /// <param name="description">Описание или рекомендации по выполнению.</param>
        /// <param name="existingExercises">Ранее сохранённые упражнения для проверки дубликата.</param>
        /// <param name="errorMessage">Сообщение об ошибке либо пустая строка при успешной проверке.</param>
        /// <returns>true, если упражнение допустимо; иначе false.</returns>
        public static bool ValidateExercise(string name, string description, IEnumerable<Exercise> existingExercises, out string errorMessage)
        {
            errorMessage = string.Empty;
            string normalizedName = (name ?? string.Empty).Trim();
            string normalizedDescription = (description ?? string.Empty).Trim();

            if (normalizedName.Length < 2 || normalizedName.Length > 100)
            {
                errorMessage = "Название упражнения должно содержать от 2 до 100 символов.";
                return false;
            }
            if (normalizedDescription.Length > 1000)
            {
                errorMessage = "Описание упражнения не должно превышать 1000 символов.";
                return false;
            }
            if (existingExercises.Any(e => string.Equals(e.Name, normalizedName, StringComparison.OrdinalIgnoreCase)))
            {
                errorMessage = "Упражнение с таким названием уже есть в справочнике.";
                return false;
            }
            return true;
        }

        /// <summary>
        /// Проверяет длину названия и заметок плана дня, а также заполнение тренировочного дня.
        /// </summary>
        /// <param name="day">Редактируемый план дня.</param>
        /// <param name="errorMessage">Сообщение об ошибке либо пустая строка при успешной проверке.</param>
        /// <returns>true, если план дня допустим; иначе false.</returns>
        public static bool ValidateDayPlan(DayPlan day, out string errorMessage)
        {
            errorMessage = string.Empty;
            ArgumentNullException.ThrowIfNull(day);
            string title = (day.Title ?? string.Empty).Trim();
            string notes = (day.Notes ?? string.Empty).Trim();

            if (title.Length > 100)
            {
                errorMessage = "Название тренировки не должно превышать 100 символов.";
                return false;
            }
            if (notes.Length > 1000)
            {
                errorMessage = "Заметки не должны превышать 1000 символов.";
                return false;
            }
            if (!day.IsRestDay && string.IsNullOrWhiteSpace(title) && !day.MuscleGroupId.HasValue)
            {
                errorMessage = "Укажите название тренировки или выберите группу мышц, либо отметьте день как отдых.";
                return false;
            }
            return true;
        }

        /// <summary>
        /// Проверяет вес и количество повторений для записи подхода.
        /// </summary>
        /// <param name="weight">Вес в килограммах.</param>
        /// <param name="reps">Количество повторений.</param>
        /// <param name="errorMessage">Сообщение об ошибке либо пустая строка при успешной проверке.</param>
        /// <returns>true, если значения допустимы; иначе false.</returns>
        public static bool ValidateWorkoutSet(decimal weight, int reps, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (weight < 0 || weight > 10_000)
            {
                errorMessage = "Введите вес от 0 до 10 000 кг (0 — для упражнения без отягощения).";
                return false;
            }
            if (reps <= 0 || reps > 10_000)
            {
                errorMessage = "Введите количество повторений от 1 до 10 000.";
                return false;
            }
            return true;
        }
    }
}
