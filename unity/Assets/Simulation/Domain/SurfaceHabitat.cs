using System.Numerics;

namespace Superorganism.Domain
{
    internal sealed class SurfaceHabitat
    {
        private readonly SurfacePatch[] patches =
        {
            new SurfacePatch(0, 0.55, 0.45, 0),
            new SurfacePatch(1, 0.42, 0.39, 3),
            new SurfacePatch(2, 0.32, 0.25, 1)
        };

        public int Day { get; private set; }
        public int Count => patches.Length;
        public SurfacePatch Patch(int index) => patches[index];
        public static Vector3 Position(int index) => new(index == 0 ? -2.15f : index == 1 ? 0.65f : 2.85f, 0, index * 0.04f);
        public static readonly Vector3 InsectOffset = new(.32f, FoundingNest.Ground, -.12f);

        public void AdvanceDay(double rain)
        {
            Day++;
            for (int i = 0; i < patches.Length; i++)
                patches[i].AdvanceDay(rain, (Day + i * 2) % 7 == 0);
        }
    }
}
