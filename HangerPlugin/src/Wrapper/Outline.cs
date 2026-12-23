namespace HangerPlugin.Wrapper
{
    using System.Collections.Generic;

    internal sealed class Outline
    {
        public Outline(IReadOnlyList<Segment> segments)
        {
            Segments = segments;
        }

        public IReadOnlyList<Segment> Segments { get; }

        public Vec[] Sample(int stepsPerArc)
        {
            var points = new List<Vec>();
            foreach (Segment segment in Segments)
            {
                points.AddRange(segment.Sample(stepsPerArc));
            }

            return points.ToArray();
        }
    }
}
