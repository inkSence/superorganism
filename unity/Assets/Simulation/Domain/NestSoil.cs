using System;
using System.Numerics;

namespace Superorganism.Domain
{
    // Relative soil water, not air humidity. Deeper layers follow surface
    // changes slowly. Each column has the same water source as its bean.
    internal sealed class NestSoil
    {
        private readonly SurfaceHabitat habitat;
        private readonly double[] deep;

        public NestSoil(SurfaceHabitat habitat)
        {
            this.habitat = habitat;
            deep = new double[habitat.Count];
            for (int i = 0; i < deep.Length; i++) deep[i] = .55;
        }

        public void Infiltrate()
        {
            for (int i = 0; i < deep.Length; i++)
                deep[i] += .12 * (.12 + .72 * habitat.Patch(i).Moisture - deep[i]);
        }

        private double Column(int i, double depth) =>
            habitat.Patch(i).Moisture * (1 - depth) + deep[i] * depth;

        public double Water(Vector3 point)
        {
            double depth = Math.Clamp(-point.Y / (40 * WorldScale.Millimetre), 0, 1);
            int i = 1;
            while (i + 1 < deep.Length && point.X > SurfaceHabitat.Position(i).X) i++;
            float x = SurfaceHabitat.Position(i - 1).X;
            double blend = Math.Clamp((point.X - x) / (SurfaceHabitat.Position(i).X - x), 0, 1);
            return Column(i - 1, depth) * (1 - blend) + Column(i, depth) * blend;
        }

        // Test in 3D against the actual taproot axis, not its flattened image.
        // A zone of bound soil costs effort. Fine roots are not solid barriers.
        public double RootBinding(Vector3 point)
        {
            double binding = 0;
            for (int i = 0; i < deep.Length; i++)
            {
                var relative = point - SurfaceHabitat.Position(i);
                if (Math.Abs(relative.X) > .6f || relative.Y > 0) continue;
                var tap = habitat.Patch(i).Plant.Roots.Branch(0);
                float mm = -relative.Y / WorldScale.Millimetre;
                if (mm > tap.Extent) continue;
                float distance = Vector3.Distance(relative, tap.Offset(mm) * WorldScale.Millimetre);
                float radius = tap.Radius(mm) * WorldScale.Millimetre;
                binding = Math.Max(binding, Math.Clamp(1 - (distance - radius) / .12, 0, 1));
            }
            return binding;
        }

        public int ExtraResistance(Vector3 point)
        {
            double water = Water(point);
            return (int)Math.Round(4 * RootBinding(point)) + (water < .17 || water > .94 ? 2 : 0);
        }

        public bool SuitableForCocoon(Vector3 point) => Water(point) is >= .18 and <= .97;
    }
}
