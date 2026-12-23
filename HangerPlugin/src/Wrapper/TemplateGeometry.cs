namespace HangerPlugin.Wrapper
{
    using System;
    using System.Collections.Generic;
    using HangerPlugin.Core;

    /// <summary>
    /// Контур, повторяющий эталонную деталь: отрезки и дуги, связанные касанием.
    /// Размеры привязаны к параметрам модели; если для сочетания параметров построение
    /// невозможно (дуги пересекаются, стенки тоньше допустимого), возвращается null.
    /// </summary>
    internal static class TemplateGeometry
    {
        private const double LobeRadius = 10.0;

        private const double LengthTolerance = 0.5;

        private const double WallTolerance = 0.06;

        private const int CheckSteps = 16;

        private static readonly Vec _sourceCenter = new Vec(8, 26);

        private static readonly Vec _sourceLobeCenter = new Vec(11, 43.5);

        private static readonly Vec _sourceConcaveCenter = new Vec(-6.4, 40.85);

        private static readonly Vec _sourceSmallFilletCenter = new Vec(-8.33, 35.70);

        private static readonly Vec _sourceNeckCenter = new Vec(-10, 8.65);

        private static readonly Vec _sourceConcaveTangent = new Vec(-2.35, 38.89);

        private static readonly Vec _sourceLobeTangent = new Vec(2.0, 47.86);

        private static readonly Vec _sourceFingerFillet = new Vec(18.41, 19.51);

        private static readonly Vec _sourceStepFilletCenter = new Vec(-11, 25.79);

        private static readonly Vec _sourceStepConcaveCenter = new Vec(-9, 22.5);

        private static readonly Vec _sourceStepConvexCenter = new Vec(2, 21.5);

        private static readonly Vec _sourceStepLineStart = new Vec(-10.96, 26.78);

        private static readonly Vec _sourceStepLineEnd = new Vec(-8.83, 26.70);

        public static PartGeometry TryCreate(Parameters parameters)
        {
            try
            {
                return Create(parameters);
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }

        private static PartGeometry Create(Parameters parameters)
        {
            double p1 = parameters.GetParameter(ParameterType.CenterDistance).Value;
            double slotRadius = parameters.GetParameter(ParameterType.SlotWidth).Value / 2;
            double frameHole = parameters.GetParameter(ParameterType.FrameHoleDiameter).Value;
            double derailleurHole = parameters.DerailleurDiameter;
            double length = parameters.GetParameter(ParameterType.HangerLength).Value;
            double angle = Parameters.SlotAngle * Math.PI / 180;

            var slotCenter = new Vec(Parameters.P2, parameters.SlotStartY);
            Vec shift = slotCenter - _sourceCenter;
            var axis = new Vec(Math.Sin(angle), -Math.Cos(angle));
            var normal = new Vec(Math.Cos(angle), Math.Sin(angle));
            Vec upperStart = slotCenter + (slotRadius * normal);
            Vec lowerStart = slotCenter + (-slotRadius * normal);
            var origin = new Vec(0, 0);

            double bottomRadius = Math.Abs(Vec.Cross(lowerStart, axis));
            Vec lowerEnd = lowerStart + (Vec.Dot(origin - lowerStart, axis) * axis);
            double bossRadius = (derailleurHole / 2) + 3.23;

            Vec neck = GeometryMath.Pick(
                GeometryMath.CircleCircle(origin, bossRadius + 5, slotCenter, 25),
                _sourceNeckCenter);
            Vec bossNeck = origin + (bossRadius * (neck - origin).Unit());
            Vec neckBulge = slotCenter + (20 * (neck - slotCenter).Unit());

            double hookAngle = Math.Atan2(-9.76, -4.48);
            Vec hookDirection = Vec.FromAngle(hookAngle);
            Vec hookCenter = origin + ((bottomRadius - 1) * hookDirection);
            Vec bottomHook = origin + (bottomRadius * hookDirection);
            Vec hookEnd = hookCenter + Vec.FromAngle(150 * Math.PI / 180);
            var hookLine = new Vec(0.5, Math.Sqrt(3) / 2);
            Vec hookBoss = FirstForward(hookEnd, hookLine, origin, bossRadius);

            double natural = p1 + LobeRadius + bottomRadius;
            double lobeRadius = LobeRadius;
            double extra = 0;
            double? trimY = null;
            if (length > natural + LengthTolerance)
            {
                extra = length - natural;
            }
            else if (length < natural - LengthTolerance)
            {
                lobeRadius = Math.Max(
                    (frameHole / 2) + Parameters.MinWall,
                    Math.Min(LobeRadius, length - p1 - bottomRadius));
                if (p1 + lobeRadius + bottomRadius > length + 1e-9)
                {
                    trimY = p1 + lobeRadius - length;
                }
            }

            var lobeCenter = new Vec(HangerGeometry.FrameHoleX, p1);
            var topCenter = new Vec(HangerGeometry.FrameHoleX, p1 + extra);
            Vec concave = lobeCenter + (_sourceConcaveCenter - _sourceLobeCenter);
            Vec smallFillet = GeometryMath.Pick(
                GeometryMath.CircleCircle(slotCenter, 19, concave, 5.5),
                _sourceSmallFilletCenter + shift);
            Vec bulgeSmall = slotCenter + (20 * (smallFillet - slotCenter).Unit());
            Vec smallConcave = concave + (4.5 * (smallFillet - concave).Unit());

            var lobeShift = new Vec(0, p1 - 43.5);
            var tangents = GeometryMath.Tangents(concave, 4.5, topCenter, lobeRadius, true);
            tangents.AddRange(GeometryMath.Tangents(concave, 4.5, topCenter, lobeRadius, false));
            Vec[] lobeLine = GeometryMath.PickPair(
                tangents,
                _sourceConcaveTangent + lobeShift,
                _sourceLobeTangent + lobeShift + new Vec(0, extra));

            double right = HangerGeometry.FrameHoleX + lobeRadius;
            double fingerY = slotCenter.Y - 3.77;
            const double FingerRadius = 8.58;
            var rightTop = new Vec(right, topCenter.Y);
            var rightBottom = new Vec(right, fingerY);
            var fingerCenter = new Vec(right - FingerRadius, fingerY);
            Vec fingerFillet = GeometryMath.Pick(
                GeometryMath.LineCircle(
                    upperStart + (2 * normal),
                    axis,
                    fingerCenter,
                    FingerRadius - 2),
                _sourceFingerFillet + shift);
            Vec fingerArcEnd = fingerCenter + (FingerRadius * (fingerFillet - fingerCenter).Unit());
            Vec fingerWall = fingerFillet + (-2 * normal);

            Vec stepFillet = slotCenter
                + (19 * (_sourceStepFilletCenter - _sourceCenter).Unit());
            Vec stepConcave = slotCenter + (_sourceStepConcaveCenter - _sourceCenter);
            Vec stepConvex = stepConcave
                + (11.05 * (_sourceStepConvexCenter - _sourceStepConcaveCenter).Unit());
            var stepTangents = GeometryMath.Tangents(stepFillet, 1, stepConcave, 4.2, true);
            stepTangents.AddRange(GeometryMath.Tangents(stepFillet, 1, stepConcave, 4.2, false));
            Vec[] stepLine = GeometryMath.PickPair(
                stepTangents,
                _sourceStepLineStart + shift,
                _sourceStepLineEnd + shift);
            Vec stepBulge = slotCenter + (20 * (stepFillet - slotCenter).Unit());
            Vec wallFillet = GeometryMath.Pick(
                GeometryMath.LineCircle(lowerStart + (-1 * normal), axis, stepConvex, 6.85 + 1),
                lowerStart + (9.79 * axis) + (-1 * normal));
            Vec stepConvexEnd = stepConvex + (6.85 * (wallFillet - stepConvex).Unit());
            Vec wallFilletStart = wallFillet + normal;
            Vec stepJoin = stepConcave + (4.2 * (stepConvex - stepConcave).Unit());

            Segment[] full =
            {
                Segment.ShortArc(hookCenter, bottomHook, hookEnd),
                Segment.Line(hookEnd, hookBoss),
                Segment.ShortArc(origin, hookBoss, bossNeck),
                Segment.ShortArc(neck, bossNeck, neckBulge),
                Segment.ShortArc(slotCenter, neckBulge, bulgeSmall),
                Segment.ShortArc(smallFillet, bulgeSmall, smallConcave),
                Segment.ShortArc(concave, smallConcave, lobeLine[0]),
                Segment.Line(lobeLine[0], lobeLine[1]),
                Segment.ShortArc(topCenter, lobeLine[1], rightTop),
                Segment.Line(rightTop, rightBottom),
                Segment.ShortArc(fingerCenter, rightBottom, fingerArcEnd),
                Segment.ShortArc(fingerFillet, fingerArcEnd, fingerWall),
                Segment.Line(fingerWall, upperStart),
                Segment.Arc(slotCenter, upperStart, lowerStart, true),
                Segment.Line(lowerStart, lowerEnd),
                Segment.ShortArc(origin, lowerEnd, bottomHook)
            };
            Segment[] thick =
            {
                Segment.Line(stepLine[1], stepLine[0]),
                Segment.ShortArc(stepFillet, stepLine[0], stepBulge),
                Segment.ShortArc(slotCenter, stepBulge, neckBulge),
                Segment.ShortArc(neck, neckBulge, bossNeck),
                Segment.ShortArc(origin, bossNeck, hookBoss),
                Segment.Line(hookBoss, hookEnd),
                Segment.ShortArc(hookCenter, hookEnd, bottomHook),
                Segment.ShortArc(origin, bottomHook, lowerEnd),
                Segment.Line(lowerEnd, wallFilletStart),
                Segment.ShortArc(wallFillet, wallFilletStart, stepConvexEnd),
                Segment.ShortArc(stepConvex, stepConvexEnd, stepJoin),
                Segment.ShortArc(stepConcave, stepJoin, stepLine[1])
            };

            Outline fullOutline = new Outline(full);
            Outline thickOutline = new Outline(thick);
            if (!IsValid(fullOutline, thickOutline, p1, frameHole, derailleurHole, trimY))
            {
                return null;
            }

            var baseSegments = new List<Segment>(full.Length - 2);
            for (int index = 0; index < 12; index++)
            {
                baseSegments.Add(full[index]);
            }

            baseSegments.Add(Segment.Line(fingerWall, lowerEnd));
            baseSegments.Add(full[15]);

            Vec middle = 0.5 * (fingerWall + lowerEnd);
            Vec chord = lowerEnd - fingerWall;
            Vec outward = new Vec(-chord.Y, chord.X).Unit();
            if (Vec.Dot(outward, slotCenter - middle) > 0)
            {
                outward = -1 * outward;
            }

            Vec mouth = middle + (6 * outward);
            Segment[] slotCut =
            {
                Segment.Arc(slotCenter, upperStart, lowerStart, true),
                Segment.Line(lowerStart, lowerEnd),
                Segment.Line(lowerEnd, mouth),
                Segment.Line(mouth, fingerWall),
                Segment.Line(fingerWall, upperStart)
            };

            return new PartGeometry(
                new[] { new Outline(baseSegments) },
                new[] { thickOutline },
                new Outline(slotCut),
                trimY,
                true);
        }

        private static bool IsValid(
            Outline outer,
            Outline thick,
            double p1,
            double frameHole,
            double derailleurHole,
            double? trimY)
        {
            Vec[] outerPoints = outer.Sample(CheckSteps);
            Vec[] thickPoints = thick.Sample(CheckSteps);
            if (!PolygonChecks.IsSimple(outerPoints) || !PolygonChecks.IsSimple(thickPoints))
            {
                return false;
            }

            foreach (Vec point in thickPoints)
            {
                if (!PolygonChecks.Contains(outerPoints, point)
                    && PolygonChecks.DistanceToBoundary(outerPoints, point) > 0.03)
                {
                    return false;
                }
            }

            double minimum = Parameters.MinWall - WallTolerance;
            var frameCenter = new Vec(HangerGeometry.FrameHoleX, p1);
            if (!IsHoleSafe(outerPoints, frameCenter, frameHole / 2, minimum)
                || !IsHoleSafe(outerPoints, new Vec(0, 0), derailleurHole / 2, minimum))
            {
                return false;
            }

            return trimY == null || (-trimY.Value) - (derailleurHole / 2) >= minimum;
        }

        private static bool IsHoleSafe(Vec[] outer, Vec center, double radius, double minimumWall)
        {
            return PolygonChecks.Contains(outer, center)
                && PolygonChecks.DistanceToBoundary(outer, center) - radius >= minimumWall;
        }

        private static Vec FirstForward(Vec point, Vec direction, Vec center, double radius)
        {
            List<Vec> hits = GeometryMath.LineCircle(point, direction, center, radius);
            Vec best = default(Vec);
            double bestDistance = double.MaxValue;
            foreach (Vec hit in hits)
            {
                double distance = Vec.Dot(hit - point, direction);
                if (distance > 0 && distance < bestDistance)
                {
                    best = hit;
                    bestDistance = distance;
                }
            }

            if (bestDistance == double.MaxValue)
            {
                throw new InvalidOperationException("Нет решения построения.");
            }

            return best;
        }
    }
}
