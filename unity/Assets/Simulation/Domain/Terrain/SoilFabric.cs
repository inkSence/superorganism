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
            return (.65 * matrix + .35 * aggregate, .55 * aggregate + .45 * fines);
        }

        // Cubic interpolation has zero slope on either side of each lattice plane.
        private static double Noise(Vector3 p, uint salt)
        {
            int x = (int)Math.Floor(p.X), y = (int)Math.Floor(p.Y), z = (int)Math.Floor(p.Z);
            static double Smooth(double t) => t * t * (3 - 2 * t);
            static double Blend(double a, double b, double t) => a + (b - a) * t;
            double u = Smooth(p.X - x), v = Smooth(p.Y - y), w = Smooth(p.Z - z);
            double Row(int j, int k) => Blend(Value(x, j, k, salt), Value(x + 1, j, k, salt), u);
            double Plane(int k) => Blend(Row(y, k), Row(y + 1, k), v);
            return Blend(Plane(z), Plane(z + 1), w);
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
