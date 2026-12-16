using System.Security.Cryptography;
using System.Text;

namespace FitnessApp.Converters
{
    /// <summary>
    /// Утилита безопасного хеширования и проверки паролей.
    /// Новые пароли сохраняются как PBKDF2-HMAC-SHA256 со случайной солью;
    /// старые SHA-256 хеши поддерживаются только для однократного обновления при входе.
    /// </summary>
    public static class PasswordHasher
    {
        private const string Prefix = "PBKDF2$";
        private const int Iterations = 100_000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        /// <summary>
        /// Формирует защищённый хеш пароля алгоритмом PBKDF2-HMAC-SHA256 со случайной солью.
        /// </summary>
        /// <param name="password">Открытый пароль пользователя.</param>
        /// <returns>Строка формата PBKDF2$итерации$соль$хеш в кодировке Base64.</returns>
        public static string HashPassword(string password)
        {
            ArgumentNullException.ThrowIfNull(password);
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return $"{Prefix}{Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        /// <summary>
        /// Проверяет открытый пароль по сохранённому хешу PBKDF2 или устаревшему SHA-256.
        /// </summary>
        /// <param name="password">Введённый пользователем пароль.</param>
        /// <param name="storedHash">Сохранённое в базе значение хеша.</param>
        /// <returns>true, если пароль соответствует хешу; иначе false.</returns>
        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(storedHash))
            {
                return false;
            }

            if (!storedHash.StartsWith(Prefix, StringComparison.Ordinal))
            {
                if (IsLegacyHash(storedHash))
                {
                    string actual = ComputeSha256Hash(password);
                    return CryptographicOperations.FixedTimeEquals(
                        Encoding.ASCII.GetBytes(actual),
                        Encoding.ASCII.GetBytes(storedHash.ToLowerInvariant()));
                }
                return false;
            }

            string[] parts = storedHash.Split('$');
            if (parts.Length != 4 || !int.TryParse(parts[1], out int iterations) || iterations < 10_000 || iterations > 1_000_000)
            {
                return false;
            }

            try
            {
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expected = Convert.FromBase64String(parts[3]);
                if (salt.Length < 8 || expected.Length != HashSize)
                {
                    return false;
                }

                byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        /// <summary>
        /// Определяет, является ли сохранённое значение устаревшим хешем SHA-256 из 64 шестнадцатеричных символов.
        /// </summary>
        /// <param name="storedHash">Сохранённое значение хеша.</param>
        /// <returns>true для поддерживаемого устаревшего формата; иначе false.</returns>
        public static bool IsLegacyHash(string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash) || storedHash.Length != 64)
            {
                return false;
            }
            foreach (char c in storedHash)
            {
                if (!Uri.IsHexDigit(c))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Вычисляет устаревший несоолённый SHA-256 хеш для проверки ранее сохранённых паролей.
        /// </summary>
        /// <param name="rawData">Строка, для которой вычисляется хеш.</param>
        /// <returns>64 шестнадцатеричных символа в нижнем регистре.</returns>
        public static string ComputeSha256Hash(string rawData)
        {
            using SHA256 sha256Hash = SHA256.Create();
            byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                builder.Append(bytes[i].ToString("x2"));
            }
            return builder.ToString();
        }
    }
}
