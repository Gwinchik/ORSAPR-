namespace HangerPlugin.Wrapper
{
    using System;
    using System.Collections.Generic;

    internal enum SegmentKind
    {
        Line,
        Arc,
        Circle
    }

    internal sealed class Segment
    {
        private Segment(
            SegmentKind kind,
            Vec center,
            Vec start,
            Vec end,
            double radius,
            bool counterClockwise)
        {
            Kind = kind;
            Center = center;
            Start = start;
            End = end;
            Radius = radius;
            CounterClockwise = counterClockwise;
        }

        public SegmentKind Kind { get; }

        public Vec Center { get; }

        public Vec Start { get; }

        public Vec End { get; }

        public double Radius { get; }

        public bool CounterClockwise { get; }

        public static Segment Line(Vec start, Vec end)
        {
            return new Segment(SegmentKind.Line, default(Vec), start, end, 0, true);
        }

        public static Segment Arc(Vec center, Vec start, Vec end, bool counterClockwise)
        {
            return new Segment(
                SegmentKind.Arc,
                center,
                start,
                end,
                (start - center).Length,
                counterClockwise);
        }

        public static Segment ShortArc(Vec center, Vec start, Vec end)
        {
            bool counterClockwise = Vec.Cross(start - center, end - center) > 0;
            return Arc(center, start, end, counterClockwise);
        }

        public static Segment Circle(Vec center, double radius)
        {
            return new Segment(
                SegmentKind.Circle,
                center,
                default(Vec),
                default(Vec),
                radius,
                true);
        }

        public IEnumerable<Vec> Sample(int steps)
        {
            if (Kind == SegmentKind.Line)
            {
                yield return Start;
                yield break;
            }

            double startAngle = Math.Atan2(Start.Y - Center.Y, Start.X - Center.X);
            double sweep;
            if (Kind == SegmentKind.Circle)
            {
                sweep = 2 * Math.PI;
            }
            else
            {
                double endAngle = Math.Atan2(End.Y - Center.Y, End.X - Center.X);
                sweep = endAngle - startAngle;
                if (CounterClockwise)
                {
                    while (sweep <= 0)
                    {
                        sweep += 2 * Math.PI;
                    }
                }
                else
                {
                    while (sweep >= 0)
                    {
                        sweep -= 2 * Math.PI;
                    }
                }
            }

            for (int index = 0; index < steps; index++)
            {
                double angle = startAngle + (sweep * index / steps);
                yield return Center + (Radius * Vec.FromAngle(angle));
            }
        }
    }
}
