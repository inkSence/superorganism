using System;
using System.Numerics;
using static Superorganism.Domain.FoundingNest;

namespace Superorganism.Domain
{
    // Relative soil water, not air humidity. Deeper layers follow surface
    // changes slowly. Each column has the same water source as its bean.
    internal sealed class NestSoil
    {
        internal NestSoil Copy(SurfaceHabitat surface)
        {
            // Root tissue is mapped once at founding and never mutated afterwards.
            var copy = (NestSoil)MemberwiseClone();
            copy.habitat = surface;
            copy.deep = (double[])deep.Clone();
            return copy;
        }

        private SurfaceHabitat habitat;
        private double[] deep;
        public SoilFabric Fabric { get; }

        // The thick axes in the shallow nest already have their mature diameter
        // at founding. Tips extend below it and fine flexible roots yield to a grip.
        private readonly SoilVolume tissue = new();
        public bool IsRoot(Cell p) => tissue.Contains(p);

        public bool RootInStroke(Cell p)
        {
            for (int i = -Stroke / 2; i < Stroke / 2; i++)
                if (IsRoot(new Cell(p.X, p.Layer, p.Z + i))) return true;
            return false;
        }

        private void MapRoots(int plant)
        {
            var roots = habitat.Patch(plant).Plant.Roots;
            var collar = SurfaceHabitat.Position(plant);
            for (int j = 0; j < roots.Count; j++)
            {
                var branch = roots.Branch(j);
                if (branch.Order > 1) continue;
                var prev = roots.Sample(j, 0);
                for (int mm = 1; mm <= branch.Extent; mm++)
                {
                    if (prev.radius < .32f * WorldScale.Millimetre || prev.point.Y < -Layers * Spacing - .25f) break;
                    var next = roots.Sample(j, mm);
                    IncludeSegment(collar + prev.point, collar + next.point, prev.radius, next.radius);
                    prev = next;
                }
            }
        }

        private void IncludeSegment(Vector3 a, Vector3 b, float r0, float r1)
        {
            var segment = b - a;
            float length2 = segment.LengthSquared();
            if (length2 < 1e-10f) return;
            float pad = r0 + Spacing;
            var lo = Vector3.Min(a, b) - new Vector3(pad);
            var hi = Vector3.Max(a, b) + new Vector3(pad);
            for (int z = (int)Math.Floor(lo.Z / Spacing); z <= hi.Z / Spacing; z++)
            {
                for (int y = Math.Max(0, (int)(-hi.Y / Spacing)); y <= Math.Min(Layers - 1, (int)(-lo.Y / Spacing)); y++)
                for (int x = (int)Math.Floor(lo.X / Spacing); x <= hi.X / Spacing; x++)
                {
                    var p = new Cell(Width / 2 + x, y, z);
                    var delta = p.Centre - a;
                    float t = Math.Clamp(Vector3.Dot(delta, segment) / length2, 0, 1);
                    var gap = delta - segment * t;

                    float radius = r0 + t * (r1 - r0) + Spacing * .6f;
                    if (gap.LengthSquared() <= radius * radius) tissue.TrySet(p, true);
                }
            }
        }

        public NestSoil(SurfaceHabitat habitat)
        {
            this.habitat = habitat;
            Fabric = new SoilFabric(habitat.Seed);
            deep = new double[habitat.Count];
            for (int i = 0; i < deep.Length; i++)
            {
                deep[i] = .55;
                MapRoots(i);
            }
        }

        public void Infiltrate()
        {
            for (int i = 0; i < deep.Length; i++)
                deep[i] += .12 * (.12 + .72 * habitat.Patch(i).Moisture - deep[i]);
        }

        internal readonly struct WaterProfile
        {
            private readonly double left, right, deepLeft, deepRight, blend, attenuation;

            internal WaterProfile(double left, double right, double deepLeft, double deepRight,
                double blend, double dz)
            {
                (this.left, this.right, this.deepLeft, this.deepRight, this.blend) =
                    (left, right, deepLeft, deepRight, blend);
                attenuation = 1 + dz * dz;
            }

            public double At(float distance)
            {
                double depth = Math.Clamp(distance / (40 * WorldScale.Millimetre), 0, 1);
                double a = left * (1 - depth) + deepLeft * depth;
                double b = right * (1 - depth) + deepRight * depth;
                return .55 + (a * (1 - blend) + b * blend - .55) / attenuation;
            }
        }

        public double Water(Vector3 point) => Profile(point.X, point.Z).At(-point.Y);

        public WaterProfile Profile(float position, float z)
        {
            int i = 1;
            while (i + 1 < deep.Length && position > SurfaceHabitat.Position(i).X) i++;
            float x = SurfaceHabitat.Position(i - 1).X;
            double blend = Math.Clamp((position - x) / (SurfaceHabitat.Position(i).X - x), 0, 1);
            float centre = SurfaceHabitat.Position(i - 1).Z * (1 - (float)blend) + SurfaceHabitat.Position(i).Z * (float)blend;
            // Away from the planted strip the substrate approaches background moisture.
            return new WaterProfile(habitat.Patch(i - 1).Moisture, habitat.Patch(i).Moisture,
                deep[i - 1], deep[i], blend, z - centre);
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

        public double ExtraResistance(Vector3 point)
        {
            double water = Water(point);
            double dry = Math.Clamp((.24 - water) / .12, 0, 1);
            double wet = Math.Clamp((water - .87) / .12, 0, 1);
            return 4 * RootBinding(point) + 2 * (dry + wet);
        }

        public (double resistance, double grains) Material(Vector3 point)
        {
            var (density, grain) = Fabric.Sample(point);
            double resistance = 1 + 2 * density + ExtraResistance(point);
            // Coarser aggregates break off in larger pieces. Harder soil reduces the yield.
            return (resistance, (2 + 9 * grain) / Math.Sqrt(resistance));
        }

        public bool SuitableForCocoon(Vector3 point) => Water(point) is >= .18 and <= .97;
    }
}
