namespace HangerPlugin.Wrapper
{
    using HangerPlugin.Core;

    /// <summary>
    /// Вычисляет контуры детали по параметрам: контур эталонной детали, а если он
    /// невозможен для заданных значений – запасной контур.
    /// </summary>
    internal static class HangerGeometry
    {
        /// <summary>
        /// Координата X оси отверстия d1 относительно оси отверстия d2, мм.
        /// </summary>
        public const double FrameHoleX = 11.0;

        public static PartGeometry Create(Parameters parameters)
        {
            return TemplateGeometry.TryCreate(parameters) ?? HullGeometry.Create(parameters);
        }
    }
}
