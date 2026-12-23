namespace HangerPlugin.Wrapper
{
    using System;

    internal static class PolygonChecks
    {
        public static bool IsSimple(Vec[] polygon)
        {
            int count = polygon.Length;
            for (int first = 0; first < count; first++)
            {
                Vec a = polygon[first];
                Vec b = polygon[(first + 1) % count];
                for (int second = first + 2; second < count; second++)
                {
                    if (first == 0 && second == count - 1)
                    {
                        continue;
                    }

                    if (Crosses(a, b, polygon[second], polygon[(second + 1) % count]))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public static bool Contains(Vec[] polygon, Vec point)
        {
            bool inside = false;
            int count = polygon.Length;
            for (int index = 0, previous = count - 1; index < count; previous = index++)
            {
                Vec a = polygon[index];
                Vec b = polygon[previous];
                bool between = (a.Y > point.Y) != (b.Y > point.Y);
                if (between
                    && point.X < ((b.X - a.X) * (point.Y - a.Y) / (b.Y - a.Y)) + a.X)
                {
                    inside = !inside;
                }
            }

            return inside;
        }

        public static double DistanceToBoundary(Vec[] polygon, Vec point)
        {
            double best = double.MaxValue;
            int count = polygon.Length;
            for (int index = 0; index < count; index++)
            {
                best = Math.Min(
                    best,
                    DistanceToSegment(point, polygon[index], polygon[(index + 1) % count]));
            }

            return best;
        }

        private static bool Crosses(Vec a, Vec b, Vec c, Vec d)
        {
            const double Epsilon = 1e-9;
            double first = Vec.Cross(b - a, c - a);
            double second = Vec.Cross(b - a, d - a);
            double third = Vec.Cross(d - c, a - c);
            double fourth = Vec.Cross(d - c, b - c);
            return (first * second < -Epsilon) && (third * fourth < -Epsilon);
        }

        private static double DistanceToSegment(Vec point, Vec a, Vec b)
        {
            Vec segment = b - a;
            double lengthSquared = Vec.Dot(segment, segment);
            double ratio = lengthSquared < 1e-18 ? 0 : Vec.Dot(point - a, segment) / lengthSquared;
            ratio = Math.Max(0, Math.Min(1, ratio));
            return (point - (a + (ratio * segment))).Length;
        }
    }
}
