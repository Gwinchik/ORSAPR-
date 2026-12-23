namespace HangerPlugin.Core
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;

    /// <summary>
    /// Коллекция параметров модели «Держатель заднего переключателя»
    /// с постоянными и расчётными величинами и проверкой сочетаний значений.
    /// </summary>
    public class Parameters
    {
        /// <summary>
        /// Расстояние P2 по горизонтали от оси отверстия d2 до оси паза, мм.
        /// </summary>
        public const double P2 = 8.0;

        /// <summary>
        /// Угол оси паза к оси Y, градусы.
        /// </summary>
        public const double SlotAngle = 20.0;

        /// <summary>
        /// Минимальная толщина материала c у края отверстий, мм.
        /// </summary>
        public const double MinWall = 3.0;

        /// <summary>
        /// Расстояние от оси отверстия d1 до точки S вдоль оси Y, мм.
        /// </summary>
        public const double SlotDistanceFromD1 = 17.5;

        /// <summary>
        /// Отношение длины паза к межосевому расстоянию P1.
        /// </summary>
        public const double SlotLengthRatio = 0.8;

        /// <summary>
        /// Отношение толщины тонкой части P5 к толщине основания P4.
        /// </summary>
        public const double ThinPartRatio = 0.5;

        /// <summary>
        /// Наибольшая доля толщины тонкой части P5, отводимая на одну фаску.
        /// </summary>
        public const double MaxChamferRatio = 1.0 / 3.0;

        private const double Tolerance = 1e-9;

        private static readonly NumberFormatInfo _numberFormat =
            new NumberFormatInfo { NumberDecimalSeparator = "," };

        private readonly Dictionary<ParameterType, Parameter> _parameters;

        private ThreadStandard _thread = ThreadStandard.M10;

        /// <summary>
        /// Создаёт параметры с диапазонами и значениями по умолчанию.
        /// </summary>
        public Parameters()
        {
            _parameters = new Dictionary<ParameterType, Parameter>
            {
                { ParameterType.CenterDistance, new Parameter("P1", 20, 60, 45) },
                { ParameterType.SlotWidth, new Parameter("P3", 5, 12, 11) },
                { ParameterType.BaseThickness, new Parameter("P4", 3, 10, 8) },
                { ParameterType.FrameHoleDiameter, new Parameter("d1", 8, 12, 12) },
                { ParameterType.DerailleurHoleDiameter, new Parameter("d2", 8, 14, 10) },
                { ParameterType.HangerLength, new Parameter("L", 25, 65, 65) },
                { ParameterType.ChamferSize, new Parameter("C", 0.5, 1.5, 1) }
            };
        }

        /// <summary>
        /// Нужно ли нарезать резьбу в отверстии под переключатель.
        /// </summary>
        public bool HasThread { get; set; }

        /// <summary>
        /// Нужно ли снимать фаски на кромках отверстий.
        /// </summary>
        public bool HasChamfers { get; set; }

        /// <summary>
        /// Выбранная резьба; учитывается, если <see cref="HasThread"/> равно true.
        /// </summary>
        /// <exception cref="ArgumentNullException">Устанавливается null.</exception>
        public ThreadStandard Thread
        {
            get
            {
                return _thread;
            }

            set
            {
                _thread = value ?? throw new ArgumentNullException(nameof(value));
            }
        }

        /// <summary>
        /// Диаметр отверстия под переключатель, используемый при построении: номинальный
        /// диаметр резьбы, если она включена, иначе введённое значение d2, мм.
        /// </summary>
        public double DerailleurDiameter
        {
            get
            {
                return HasThread
                    ? Thread.Diameter
                    : GetParameter(ParameterType.DerailleurHoleDiameter).Value;
            }
        }

        /// <summary>
        /// Наибольший катет фаски при текущей толщине P4: min(1,5; P5 / 3),
        /// округлённый вниз до 0,1 мм.
        /// </summary>
        public double MaxChamferSize
        {
            get
            {
                double limit = Math.Min(
                    GetParameter(ParameterType.ChamferSize).MaxValue,
                    P5 * MaxChamferRatio);
                return Math.Floor((limit * 10) + Tolerance) / 10;
            }
        }

        /// <summary>
        /// Толщина тонкой (верхней) части детали P5 = 0,5·P4, мм.
        /// </summary>
        public double P5
        {
            get
            {
                return GetParameter(ParameterType.BaseThickness).Value * ThinPartRatio;
            }
        }

        /// <summary>
        /// Координата Y центра скругления начала паза (точки S): P1 − 17,5, мм.
        /// </summary>
        public double SlotStartY
        {
            get
            {
                return GetParameter(ParameterType.CenterDistance).Value - SlotDistanceFromD1;
            }
        }

        /// <summary>
        /// Длина паза по оси от точки S до открытого конца: 0,8·P1, мм.
        /// </summary>
        public double SlotLength
        {
            get
            {
                return GetParameter(ParameterType.CenterDistance).Value * SlotLengthRatio;
            }
        }

        /// <summary>
        /// Задаёт значение параметра.
        /// </summary>
        /// <param name="type">Тип параметра.</param>
        /// <param name="value">Новое значение, мм.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Значение выходит за границы диапазона параметра.
        /// </exception>
        public void SetValue(ParameterType type, double value)
        {
            GetParameter(type).Value = value;
        }

        /// <summary>
        /// Возвращает объект параметра (границы диапазона и текущее значение).
        /// </summary>
        /// <param name="type">Тип параметра.</param>
        /// <returns>Параметр.</returns>
        public Parameter GetParameter(ParameterType type)
        {
            return _parameters[type];
        }

        /// <summary>
        /// Проверяет ограничения на сочетания значений параметров.
        /// </summary>
        /// <returns>Список сообщений об ошибках; пустой, если параметры корректны.</returns>
        public List<string> Validate()
        {
            double centerDistance = GetParameter(ParameterType.CenterDistance).Value;
            double slotWidth = GetParameter(ParameterType.SlotWidth).Value;
            double frameHole = GetParameter(ParameterType.FrameHoleDiameter).Value;
            double derailleurHole = DerailleurDiameter;
            double length = GetParameter(ParameterType.HangerLength).Value;
            double holesRadiusSum = (frameHole + derailleurHole) / 2;
            var errors = new List<string>();

            double minLength = centerDistance + holesRadiusSum + (2 * MinWall);
            if (length < minLength - Tolerance)
            {
                errors.Add(
                    $"L = {Format(length)} мм меньше допустимого значения {Format(minLength)} мм: "
                    + "L ≥ P1 + (d1 + d2) / 2 + 2·c.");
            }

            if (centerDistance < holesRadiusSum + MinWall - Tolerance)
            {
                errors.Add(
                    "Расстояние между краями отверстий d1 и d2 меньше "
                    + $"{Format(MinWall)} мм.");
            }

            double gapToFrameHole = SlotDistanceFromD1 - (slotWidth / 2) - (frameHole / 2);
            if (gapToFrameHole < MinWall - Tolerance)
            {
                errors.Add(CreateSlotError("d1", gapToFrameHole));
            }

            double angle = SlotAngle * Math.PI / 180;
            double gapToDerailleurHole = (P2 * Math.Cos(angle))
                + ((centerDistance - SlotDistanceFromD1) * Math.Sin(angle))
                - (slotWidth / 2)
                - (derailleurHole / 2);
            if (gapToDerailleurHole < MinWall - Tolerance)
            {
                errors.Add(CreateSlotError("d2", gapToDerailleurHole));
            }

            double chamfer = GetParameter(ParameterType.ChamferSize).Value;
            if (HasChamfers && chamfer > MaxChamferSize + Tolerance)
            {
                errors.Add(
                    $"Фаска C = {Format(chamfer)} мм больше допустимой "
                    + $"{Format(MaxChamferSize)} мм: C ≤ P5 / 3.");
            }

            return errors;
        }

        private static string CreateSlotError(string holeName, double gap)
        {
            return $"Между пазом и отверстием {holeName} недостаточно материала: "
                + $"зазор {Format(gap)} мм, требуется не менее {Format(MinWall)} мм.";
        }

        private static string Format(double value)
        {
            return value.ToString("F1", _numberFormat).Replace('-', '\u2212');
        }
    }
}
