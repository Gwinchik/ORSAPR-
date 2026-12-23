namespace HangerPlugin.Wrapper
{
    using System.Collections.Generic;

    internal sealed class PartGeometry
    {
        public PartGeometry(
            IReadOnlyList<Outline> baseOutlines,
            IReadOnlyList<Outline> thickOutlines,
            Outline slotCut,
            double? trimY,
            bool usesReferenceShape)
        {
            BaseOutlines = baseOutlines;
            ThickOutlines = thickOutlines;
            SlotCut = slotCut;
            TrimY = trimY;
            UsesReferenceShape = usesReferenceShape;
        }

        public IReadOnlyList<Outline> BaseOutlines { get; }

        public IReadOnlyList<Outline> ThickOutlines { get; }

        public Outline SlotCut { get; }

        public double? TrimY { get; }

        public bool UsesReferenceShape { get; }
    }
}
