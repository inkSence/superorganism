using System;
using System.Numerics;

namespace Superorganism.Domain
{
    // Geometry is sampled in millimetres. Refining the excavation grid must not
    // change the substrate at a fixed point, or consume the colony's random stream.
    internal readonly struct SoilFabric
    {
        private readonly uint seed;
        public SoilFabric(int seed) => this.seed = unchecked((uint)seed);

        public (double density, double grain) Sample(Vector3 point)
        {
            Vector3 mm = point / WorldScale.Millimetre;
            double matrix = Noise(mm / 3.2f, seed);
            double aggregate = Noise(mm / .85f, seed ^ 0x9e3779b9u);
            double fines = Noise(mm / .24f, seed ^ 0x517cc1b7u);
            return Combine(matrix, aggregate, fines);
        }

        // A vertical traverse reuses the X/Z interpolation and adjacent lattice
        // rows. The scalar sampler remains the reference for individual probes.
        internal void SampleColumn(float x, float z, ReadOnlySpan<float> depths, Span<(double density, double grain)> output)
        {
            var mm = new Vector3(x, 0, z) / WorldScale.Millimetre;
            var matrix = new NoiseColumn(mm / 3.2f, seed);
            var aggregate = new NoiseColumn(mm / .85f, seed ^ 0x9e3779b9u);
            var fines = new NoiseColumn(mm / .24f, seed ^ 0x517cc1b7u);
            for (int i = 0; i < depths.Length; i++)
            {
                var point = new Vector3(0, -depths[i], 0) / WorldScale.Millimetre;
                double a = matrix.Sample((point / 3.2f).Y);
                double b = aggregate.Sample((point / .85f).Y);
                double c = fines.Sample((point / .24f).Y);
                output[i] = Combine(a, b, c);
            }
        }

        private static (double, double) Combine(double matrix, double aggregate, double fines) =>
            (.65 * matrix + .35 * aggregate, .55 * aggregate + .45 * fines);

        private static double Smooth(double t) => t * t * (3 - 2 * t);
        private static double Blend(double a, double b, double t) => a + (b - a) * t;
        private static double Noise(Vector3 p, uint salt) => new NoiseColumn(p, salt).Sample(p.Y);

        private struct NoiseColumn
        {
            private readonly int x, z;
            private readonly uint salt;
            private readonly double u, w;
            private int previous;
            private double a, b, c, d;

            public NoiseColumn(Vector3 point, uint salt)
            {
                this.salt = salt;
                x = (int)Math.Floor(point.X);
                z = (int)Math.Floor(point.Z);
                u = Smooth(point.X - x);
                w = Smooth(point.Z - z);
                previous = int.MaxValue;
                a = b = c = d = 0;
            }

            private double Row(int y, int k) => Blend(Value(x, y, k, salt), Value(x + 1, y, k, salt), u);

            public double Sample(float height)
            {
                int y = (int)Math.Floor(height);
                if (y != previous)
                {
                    b = previous == y + 1 ? a : Row(y + 1, z);
                    d = previous == y + 1 ? c : Row(y + 1, z + 1);
                    a = Row(y, z);
                    c = Row(y, z + 1);
                    previous = y;
                }
                double v = Smooth(height - y);
                return Blend(Blend(a, b, v), Blend(c, d, v), w);
            }
        }

        private static double Value(int x, int y, int z, uint salt)
        {
            unchecked
            {
                uint h = salt + (uint)x * 0x8da6b343u + (uint)y * 0xd8163841u + (uint)z * 0xcb1ab31fu;
                h = (h ^ (h >> 16)) * 0x7feb352du;
                h = (h ^ (h >> 15)) * 0x846ca68bu;
                return (h ^ (h >> 16)) / (double)uint.MaxValue;
            }
        }
    }
}
