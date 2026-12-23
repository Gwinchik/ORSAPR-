namespace HangerPlugin.Wrapper
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    internal static class GeometryMath
    {
        public static List<Vec> CircleCircle(
            Vec center1,
            double radius1,
            Vec center2,
            double radius2)
        {
            var result = new List<Vec>();
            Vec delta = center2 - center1;
            double distance = delta.Length;
            if (distance < 1e-12
                || distance > radius1 + radius2 + 1e-9
                || distance < Math.Abs(radius1 - radius2) - 1e-9)
            {
                return result;
            }

            double along = ((radius1 * radius1) - (radius2 * radius2) + (distance * distance))
                / (2 * distance);
            double height = Math.Sqrt(Math.Max((radius1 * radius1) - (along * along), 0));
            Vec middle = center1 + ((along / distance) * delta);
            var perpendicular = new Vec(-delta.Y / distance, delta.X / distance);
            result.Add(middle + (height * perpendicular));
            result.Add(middle + (-height * perpendicular));
            return result;
        }

        public static List<Vec> LineCircle(Vec point, Vec direction, Vec center, double radius)
        {
            var result = new List<Vec>();
            Vec offset = point - center;
            double half = Vec.Dot(offset, direction);
            double discriminant = (half * half) - (Vec.Dot(offset, offset) - (radius * radius));
            if (discriminant < 0)
            {
                return result;
            }

            double root = Math.Sqrt(discriminant);
            result.Add(point + ((-half - root) * direction));
            result.Add(point + ((-half + root) * direction));
            return result;
        }

        public static List<Vec[]> Tangents(
            Vec center1,
            double radius1,
            Vec center2,
            double radius2,
            bool inner)
        {
            var result = new List<Vec[]>();
            Vec delta = center2 - center1;
            double distance = delta.Length;
            double ratio = inner ? radius1 + radius2 : radius1 - radius2;
            if (Math.Abs(ratio) > distance)
            {
                return result;
            }

            double baseAngle = Math.Atan2(delta.Y, delta.X);
            double offset = Math.Acos(ratio / distance);
            foreach (double sign in new[] { 1.0, -1.0 })
            {
                Vec normal = Vec.FromAngle(baseAngle + (sign * offset));
                Vec first = center1 + (radius1 * normal);
                Vec second = center2 + ((inner ? -radius2 : radius2) * normal);
                result.Add(new[] { first, second });
            }

            return result;
        }

        public static Vec Pick(IEnumerable<Vec> candidates, Vec target)
        {
            List<Vec> list = candidates.ToList();
            if (list.Count == 0)
            {
                throw new InvalidOperationException("Нет решения построения.");
            }

            return list.OrderBy(candidate => (candidate - target).Length).First();
        }

        public static Vec[] PickPair(IEnumerable<Vec[]> candidates, Vec target1, Vec target2)
        {
            List<Vec[]> list = candidates.ToList();
            if (list.Count == 0)
            {
                throw new InvalidOperationException("Нет решения построения.");
            }

            return list
                .OrderBy(pair => (pair[0] - target1).Length + (pair[1] - target2).Length)
                .First();
        }
    }
}
