using System;

namespace KompGraficks8
{
    struct Vec
    {
        public double X;
        public double Y;
        public double Z;

        public Vec(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public static Vec operator +(Vec a, Vec b)
        {
            return new Vec(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }

        public static Vec operator -(Vec a, Vec b)
        {
            return new Vec(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }

        public static Vec operator -(Vec a)
        {
            return new Vec(-a.X, -a.Y, -a.Z);
        }

        public static Vec operator *(Vec a, double s)
        {
            return new Vec(a.X * s, a.Y * s, a.Z * s);
        }

        public static Vec operator *(double s, Vec a)
        {
            return new Vec(a.X * s, a.Y * s, a.Z * s);
        }

        public static Vec operator *(Vec a, Vec b)
        {
            return new Vec(a.X * b.X, a.Y * b.Y, a.Z * b.Z);
        }

        public double Length()
        {
            return Math.Sqrt(X * X + Y * Y + Z * Z);
        }

        public Vec Normalized()
        {
            double len = Length();
            if (len < 1e-12)
                return new Vec(0, 0, 0);
            return this * (1.0 / len);
        }

        public static double Dot(Vec a, Vec b)
        {
            return a.X * b.X + a.Y * b.Y + a.Z * b.Z;
        }

        public static Vec Cross(Vec a, Vec b)
        {
            return new Vec(
                a.Y * b.Z - a.Z * b.Y,
                a.Z * b.X - a.X * b.Z,
                a.X * b.Y - a.Y * b.X);
        }
    }
}
