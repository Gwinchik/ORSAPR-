namespace HangerPlugin.Wrapper
{
    using System;

    internal struct Vec
    {
        public Vec(double x, double y)
        {
            X = x;
            Y = y;
        }

        public double X { get; }

        public double Y { get; }

        public double Length
        {
            get
            {
                return Math.Sqrt((X * X) + (Y * Y));
            }
        }

        public static Vec operator +(Vec first, Vec second)
        {
            return new Vec(first.X + second.X, first.Y + second.Y);
        }

        public static Vec operator -(Vec first, Vec second)
        {
            return new Vec(first.X - second.X, first.Y - second.Y);
        }

        public static Vec operator *(double factor, Vec vector)
        {
            return new Vec(factor * vector.X, factor * vector.Y);
        }

        public static Vec FromAngle(double angle)
        {
            return new Vec(Math.Cos(angle), Math.Sin(angle));
        }

        public static double Dot(Vec first, Vec second)
        {
            return (first.X * second.X) + (first.Y * second.Y);
        }

        public static double Cross(Vec first, Vec second)
        {
            return (first.X * second.Y) - (first.Y * second.X);
        }

        public Vec Unit()
        {
            double length = Length;
            return new Vec(X / length, Y / length);
        }
    }
}
