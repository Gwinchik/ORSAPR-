namespace HangerPlugin.Wrapper
{
    using System;
    using System.Collections.Generic;
    using HangerPlugin.Core;

    /// <summary>
    /// Запасной контур для сочетаний параметров, при которых контур эталонной детали
    /// построить нельзя: выпуклая оболочка двух окружностей, плечо слева и открытый паз.
    /// </summary>
    internal static class HullGeometry
    {
        private const double EarRadius = 7.2;

        private const double EarCenterX = -4.5;

        private const double EarHeightRatio = 0.55;

        private const double FilletRadius = 1.5;

        private const double MinFilletRadius = 0.15;

        private const double FilletLengthShare = 0.45;

        private const double MinFeatureSize = 0.05;

        public static PartGeometry Create(Parameters parameters)
        {
            double p1 = parameters.GetParameter(ParameterType.CenterDistance).Value;
            double frameHole = parameters.GetParameter(ParameterType.FrameHoleDiameter).Value;
            double derailleurHole = parameters.DerailleurDiameter;
            double length = parameters.GetParameter(ParameterType.HangerLength).Value;
            double slotWidth = parameters.GetParameter(ParameterType.SlotWidth).Value;

            double bottomRadius = (derailleurHole / 2) + Parameters.MinWall;
            double frameRadius = (frameHole / 2) + Parameters.MinWall;
            double extra = Math.Max(0, length - (p1 + frameRadius + bottomRadius));
            double topRadius = frameRadius + (extra / 2);

            var bottomCenter = new Vec(0, 0);
            var topCenter = new Vec(HangerGeometry.FrameHoleX, p1 + (extra / 2));
            double axisAngle = Math.Atan2(topCenter.Y, topCenter.X);
            double offsetAngle = Math.Acos((bottomRadius - topRadius) / topCenter.Length);
            double rightAngle = axisAngle - offsetAngle;
            double leftAngle = axisAngle + offsetAngle;
            Vec rightBottom = bottomCenter + (bottomRadius * Vec.FromAngle(rightAngle));
            Vec rightTop = topCenter + (topRadius * Vec.FromAngle(rightAngle));
            Vec leftTop = topCenter + (topRadius * Vec.FromAngle(leftAngle));
            Vec leftBottom = bottomCenter + (bottomRadius * Vec.FromAngle(leftAngle));

            Segment[] contour =
            {
                Segment.Line(rightBottom, rightTop),
                Segment.Arc(topCenter, rightTop, leftTop, true),
                Segment.Line(leftTop, leftBottom),
                Segment.Arc(bottomCenter, leftBottom, rightBottom, true)
            };

            double clipY = parameters.SlotStartY;
            Vec rightClip = Interpolate(rightBottom, rightTop, clipY);
            Vec leftClip = Interpolate(leftBottom, leftTop, clipY);
            Segment[] thick =
            {
                Segment.Arc(bottomCenter, leftBottom, rightBottom, true),
                Segment.Line(rightBottom, rightClip),
                Segment.Line(rightClip, leftClip),
                Segment.Line(leftClip, leftBottom)
            };

            var baseOutlines = new List<Outline> { new Outline(contour) };
            var thickOutlines = new List<Outline> { new Outline(thick) };
            double earY = EarHeightRatio * p1;
            var earCenter = new Vec(EarCenterX, earY);
            baseOutlines.Add(new Outline(new[] { Segment.Circle(earCenter, EarRadius) }));
            if (clipY - (earY - EarRadius) >= MinFeatureSize)
            {
                if (clipY >= earY + EarRadius)
                {
                    thickOutlines.Add(new Outline(new[] { Segment.Circle(earCenter, EarRadius) }));
                }
                else
                {
                    double angle = Math.Asin((clipY - earY) / EarRadius);
                    Vec earRight = earCenter + (EarRadius * Vec.FromAngle(angle));
                    Vec earLeft = earCenter + (EarRadius * Vec.FromAngle(Math.PI - angle));
                    thickOutlines.Add(
                        new Outline(
                            new[]
                            {
                                Segment.Arc(earCenter, earLeft, earRight, true),
                                Segment.Line(earRight, earLeft)
                            }));
                }
            }

            return new PartGeometry(
                baseOutlines,
                thickOutlines,
                CreateSlotCut(
                    parameters,
                    slotWidth / 2,
                    rightBottom,
                    rightTop),
                null,
                false);
        }

        private static Vec Interpolate(Vec from, Vec to, double y)
        {
            double ratio = (y - from.Y) / (to.Y - from.Y);
            return new Vec(from.X + (ratio * (to.X - from.X)), y);
        }

        private static Outline CreateSlotCut(
            Parameters parameters,
            double halfWidth,
            Vec edgeStart,
            Vec edgeEnd)
        {
            double angle = Parameters.SlotAngle * Math.PI / 180;
            var axis = new Vec(Math.Sin(angle), -Math.Cos(angle));
            var normal = new Vec(Math.Cos(angle), Math.Sin(angle));
            double length = parameters.SlotLength;
            var center = new Vec(Parameters.P2, parameters.SlotStartY);
            Vec arcStart = center + (halfWidth * normal);
            Vec arcEnd = center + (-halfWidth * normal);
            Vec lineEndLeft = arcStart + (length * axis);
            Vec lineEndRight = arcEnd + (length * axis);

            var segments = new List<Segment>
            {
                Segment.Arc(center, arcStart, arcEnd, true),
                Segment.Line(arcEnd, lineEndRight),
                Segment.Line(lineEndRight, lineEndLeft)
            };

            Fillet fillet = CreateFillet(edgeStart, edgeEnd, arcStart, axis, length);
            if (fillet == null)
            {
                segments.Add(Segment.Line(lineEndLeft, arcStart));
            }
            else
            {
                segments.Add(Segment.Line(lineEndLeft, fillet.EdgePoint));
                segments.Add(Segment.Arc(fillet.Center, fillet.ArcStart, fillet.ArcEnd, true));
                segments.Add(Segment.Line(fillet.WallPoint, arcStart));
            }

            return new Outline(segments);
        }

        private static Fillet CreateFillet(
            Vec edgeStart,
            Vec edgeEnd,
            Vec wallStart,
            Vec axis,
            double wallLength)
        {
            Vec edgeVector = edgeEnd - edgeStart;
            double edgeLength = edgeVector.Length;
            Vec edge = edgeVector.Unit();
            double determinant = Vec.Cross(edge, axis);
            if (Math.Abs(determinant) < 1e-9)
            {
                return null;
            }

            Vec delta = edgeStart - wallStart;
            double wallPart = Vec.Cross(delta, -1 * edge) / determinant;
            double edgePart = Vec.Cross(axis, delta) / determinant;
            if (wallPart <= 0 || wallPart >= wallLength || edgePart <= 0 || edgePart >= edgeLength)
            {
                return null;
            }

            Vec toCorner = -1 * axis;
            double angle = Math.Acos(Math.Max(-1, Math.Min(1, Vec.Dot(toCorner, edge))));
            double tangentHalf = Math.Tan(angle / 2);
            double radius = Math.Min(
                FilletRadius,
                FilletLengthShare * Math.Min(wallPart, edgeLength - edgePart) * tangentHalf);
            if (radius < MinFilletRadius)
            {
                return null;
            }

            double tangentLength = radius / tangentHalf;
            Vec corner = wallStart + (wallPart * axis);
            Vec wallPoint = corner + (tangentLength * toCorner);
            Vec edgePoint = corner + (tangentLength * edge);
            Vec bisector = (toCorner + edge).Unit();
            Vec center = corner + ((radius / Math.Sin(angle / 2)) * bisector);

            double wallAngle = Math.Atan2(wallPoint.Y - center.Y, wallPoint.X - center.X);
            double edgeAngle = Math.Atan2(edgePoint.Y - center.Y, edgePoint.X - center.X);
            double sweep = (edgeAngle - wallAngle) % (2 * Math.PI);
            if (sweep < 0)
            {
                sweep += 2 * Math.PI;
            }

            bool wallFirst = sweep <= Math.PI;
            return new Fillet(
                center,
                wallFirst ? wallPoint : edgePoint,
                wallFirst ? edgePoint : wallPoint,
                wallPoint,
                edgePoint);
        }

        private sealed class Fillet
        {
            public Fillet(
                Vec center,
                Vec arcStart,
                Vec arcEnd,
                Vec wallPoint,
                Vec edgePoint)
            {
                Center = center;
                ArcStart = arcStart;
                ArcEnd = arcEnd;
                WallPoint = wallPoint;
                EdgePoint = edgePoint;
            }

            public Vec Center { get; }

            public Vec ArcStart { get; }

            public Vec ArcEnd { get; }

            public Vec WallPoint { get; }

            public Vec EdgePoint { get; }
        }
    }
}
