using System;
using System.Numerics;

namespace Superorganism.Domain
{
    internal sealed class SurfaceHabitat
    {
        internal SurfaceHabitat Copy()
        {
            var copy = (SurfaceHabitat)MemberwiseClone();
            copy.patches = Array.ConvertAll(patches, patch => patch.Copy());
            return copy;
        }

        private SurfacePatch[] patches;

        public int Seed { get; }

        public SurfaceHabitat(int seed = 42)
        {
            Seed = seed;
            patches = new[]
            {
                new SurfacePatch(0, 0.55, 0.45, 0, seed),
                new SurfacePatch(1, 0.42, 0.39, 3, seed),
                new SurfacePatch(2, 0.32, 0.25, 1, seed)
            };
        }

        public int Day { get; private set; }
        public int Count => patches.Length;
        public SurfacePatch Patch(int index) => patches[index];
        public static Vector3 Position(int index) => new(index == 0 ? -2.15f : index == 1 ? 0.65f : 2.85f, 0, index * 0.04f);

        // Check the next few millimetres of a loaded return, including dry husks.
        public Vector3? PassLitter(Vector3 position, Vector3 home)
        {
            var path = home - position;
            float length = path.Length();
            if (length < .25f) return null;
            Vector3 forward = path / length;
            Vector3 right = new(-forward.Z, 0, forward.X);
            for (int i = 0; i < patches.Length; i++)
            {
                var root = Position(i);
                if (Math.Abs(position.X - root.X) > 1.4f) continue;
                for (int j = 0; j < 2; j++)
                {
                    var fly = patches[i].Fly(j);
                    if (!fly.Present) continue;
                    var delta = root + fly.Offset - position;
                    if (delta.LengthSquared() > .55f * .55f) continue;
                    float ahead = Vector3.Dot(delta, forward);
                    if (ahead < .18f || ahead > length) continue;
                    float across = Vector3.Dot(delta, right);
                    float axis = Vector3.Dot(fly.Axis, right);
                    float half = FallenFly.Length * .34f;
                    if (Math.Abs(across) > .13f + half * Math.Abs(axis)) continue;
                    float sign = across >= 0 ? -1 : 1;
                    var end = root + fly.Offset + fly.Axis * (axis * sign > 0 ? half : -half);
                    return end + right * (.21f * sign) - forward * .065f;
                }
            }
            return null;
        }

        public void AdvanceDay(double rain, ThermalRegime temperature = ThermalRegime.Temperate)
        {
            Day++;
            for (int i = 0; i < patches.Length; i++)
                patches[i].AdvanceDay(rain, (Day + i * 2) % 7 == 0, temperature);
        }
    }
}
