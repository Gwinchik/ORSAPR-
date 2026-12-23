namespace HangerPlugin.Core
{
    using System.Collections.Generic;

    /// <summary>
    /// Метрическая резьба с мелким шагом для отверстия под переключатель.
    /// </summary>
    public class ThreadStandard
    {
        private ThreadStandard(string designation, double diameter)
        {
            Designation = designation;
            Diameter = diameter;
        }

        /// <summary>
        /// Резьба M8x1.
        /// </summary>
        public static ThreadStandard M8 { get; } = new ThreadStandard("M8x1", 8);

        /// <summary>
        /// Резьба M10x1 – стандарт крепления заднего переключателя.
        /// </summary>
        public static ThreadStandard M10 { get; } = new ThreadStandard("M10x1", 10);

        /// <summary>
        /// Резьба M12x1.
        /// </summary>
        public static ThreadStandard M12 { get; } = new ThreadStandard("M12x1", 12);

        /// <summary>
        /// Резьба M14x1.5.
        /// </summary>
        public static ThreadStandard M14 { get; } = new ThreadStandard("M14x1.5", 14);

        /// <summary>
        /// Все доступные резьбы по возрастанию диаметра.
        /// </summary>
        public static IReadOnlyList<ThreadStandard> All { get; } =
            new[] { M8, M10, M12, M14 };

        /// <summary>
        /// Обозначение резьбы в таблице резьб Inventor.
        /// </summary>
        public string Designation { get; }

        /// <summary>
        /// Номинальный диаметр резьбы, мм.
        /// </summary>
        public double Diameter { get; }

        /// <inheritdoc />
        public override string ToString()
        {
            return Designation;
        }
    }
}
