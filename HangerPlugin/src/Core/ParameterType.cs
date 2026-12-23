namespace HangerPlugin.Core
{
    /// <summary>
    /// Тип изменяемого параметра модели «Держатель заднего переключателя».
    /// </summary>
    public enum ParameterType
    {
        /// <summary>
        /// Межосевое расстояние P1.
        /// </summary>
        CenterDistance,

        /// <summary>
        /// Ширина открытого паза P3.
        /// </summary>
        SlotWidth,

        /// <summary>
        /// Толщина основания P4.
        /// </summary>
        BaseThickness,

        /// <summary>
        /// Диаметр отверстия под раму d1.
        /// </summary>
        FrameHoleDiameter,

        /// <summary>
        /// Диаметр отверстия под переключатель d2.
        /// </summary>
        DerailleurHoleDiameter,

        /// <summary>
        /// Общая длина держателя L.
        /// </summary>
        HangerLength,

        /// <summary>
        /// Катет фаски на кромках отверстий C.
        /// </summary>
        ChamferSize
    }
}
