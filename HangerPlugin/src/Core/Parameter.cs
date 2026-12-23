namespace HangerPlugin.Core
{
    using System;
    using System.Globalization;

    /// <summary>
    /// Один изменяемый параметр модели: название, границы диапазона и значение.
    /// </summary>
    public class Parameter
    {
        private static readonly NumberFormatInfo _numberFormat =
            new NumberFormatInfo { NumberDecimalSeparator = "," };

        private double _value;

        /// <summary>
        /// Создаёт параметр.
        /// </summary>
        /// <param name="name">Название параметра для сообщений об ошибках.</param>
        /// <param name="minValue">Минимально допустимое значение, мм.</param>
        /// <param name="maxValue">Максимально допустимое значение, мм.</param>
        /// <param name="value">Значение по умолчанию, мм.</param>
        /// <exception cref="ArgumentException">
        /// Название пусто или минимальное значение больше максимального.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Значение по умолчанию выходит за границы диапазона.
        /// </exception>
        public Parameter(string name, double minValue, double maxValue, double value)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Название параметра не может быть пустым.",
                    nameof(name));
            }

            if (minValue > maxValue)
            {
                throw new ArgumentException(
                    "Минимальное значение не может быть больше максимального.",
                    nameof(minValue));
            }

            Name = name;
            MinValue = minValue;
            MaxValue = maxValue;
            Value = value;
        }

        /// <summary>
        /// Название параметра для сообщений об ошибках (только чтение).
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Минимально допустимое значение, мм (только чтение).
        /// </summary>
        public double MinValue { get; }

        /// <summary>
        /// Максимально допустимое значение, мм (только чтение).
        /// </summary>
        public double MaxValue { get; }

        /// <summary>
        /// Текущее значение параметра, мм.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Устанавливаемое значение выходит за границы диапазона.
        /// </exception>
        public double Value
        {
            get
            {
                return _value;
            }

            set
            {
                if (!IsInRange(value))
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(value),
                        value,
                        $"Значение параметра «{Name}» должно быть "
                        + $"от {Format(MinValue)} до {Format(MaxValue)} мм.");
                }

                _value = value;
            }
        }

        private static string Format(double value)
        {
            return value.ToString(_numberFormat);
        }

        private bool IsInRange(double value)
        {
            return value >= MinValue && value <= MaxValue;
        }
    }
}
