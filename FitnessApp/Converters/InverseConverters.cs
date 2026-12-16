using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace FitnessApp.Converters
{
    /// <summary>
    /// Конвертер, инвертирующий логическое значение (true ↔ false).
    /// </summary>
    public class InverseBoolConverter : IValueConverter
    {
        /// <summary>
        /// Инвертирует логическое значение для привязки элемента управления.
        /// </summary>
        /// <param name="value">Исходное значение привязки.</param>
        /// <param name="targetType">Тип целевого свойства.</param>
        /// <param name="parameter">Дополнительный параметр преобразователя.</param>
        /// <param name="culture">Культура преобразования.</param>
        /// <returns>Инвертированное логическое значение.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is bool b ? !b : true;

        /// <summary>
        /// Инвертирует логическое значение при обратной привязке.
        /// </summary>
        /// <param name="value">Значение целевого свойства.</param>
        /// <param name="targetType">Тип исходного свойства.</param>
        /// <param name="parameter">Дополнительный параметр преобразователя.</param>
        /// <param name="culture">Культура преобразования.</param>
        /// <returns>Инвертированное логическое значение.</returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => value is bool b ? !b : true;
    }

    /// <summary>
    /// Конвертер, отображающий элемент при ложном логическом значении и скрывающий его при истинном.
    /// </summary>
    public class InverseBoolToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// Преобразует логическое значение в обратную видимость элемента.
        /// </summary>
        /// <param name="value">Исходное логическое значение.</param>
        /// <param name="targetType">Тип целевого свойства.</param>
        /// <param name="parameter">Дополнительный параметр преобразователя.</param>
        /// <param name="culture">Культура преобразования.</param>
        /// <returns>Visible при false; иначе Collapsed.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is bool b && !b ? Visibility.Visible : Visibility.Collapsed;

        /// <summary>
        /// Не поддерживает обратное преобразование видимости и возвращает нейтральное значение привязки.
        /// </summary>
        /// <param name="value">Значение видимости.</param>
        /// <param name="targetType">Тип исходного свойства.</param>
        /// <param name="parameter">Дополнительный параметр преобразователя.</param>
        /// <param name="culture">Культура преобразования.</param>
        /// <returns>Binding.DoNothing, поскольку преобразователь используется только в одном направлении.</returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => Binding.DoNothing;
    }

    /// <summary>
    /// Конвертер, проверяющий, что значение привязки не равно null.
    /// </summary>
    public class NullToBoolConverter : IValueConverter
    {
        /// <summary>
        /// Возвращает true, если исходное значение не равно null.
        /// </summary>
        /// <param name="value">Проверяемое значение.</param>
        /// <param name="targetType">Тип целевого свойства.</param>
        /// <param name="parameter">Дополнительный параметр преобразователя.</param>
        /// <param name="culture">Культура преобразования.</param>
        /// <returns>true для непустой ссылки; иначе false.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value != null;

        /// <summary>
        /// Не поддерживает обратное преобразование и возвращает нейтральное значение привязки.
        /// </summary>
        /// <param name="value">Значение целевого свойства.</param>
        /// <param name="targetType">Тип исходного свойства.</param>
        /// <param name="parameter">Дополнительный параметр преобразователя.</param>
        /// <param name="culture">Культура преобразования.</param>
        /// <returns>Binding.DoNothing, поскольку преобразователь используется только в одном направлении.</returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}
