using System.Numerics;

namespace Superorganism.Domain
{
    internal sealed class SurfaceHabitat
    {
        private readonly SurfacePatch[] patches =
        {
            new SurfacePatch(0.55, 0.45, 0),
            new SurfacePatch(0.42, 0.39, 0.12),
            new SurfacePatch(0.32, 0.25, 0.04)
        };

        public int Day { get; private set; }
        public int Count => patches.Length;
        public SurfacePatch Patch(int index) => patches[index];
        public static Vector3 Position(int index) => new(index == 0 ? -1.35f : index == 1 ? 0.5f : 1.4f, 0, index * 0.04f);
        public static float PlantHeight(double size) => 0.32f + 0.66f * (float)size;

        public Vector3 FoodPosition(int index, SurfaceFood kind)
        {
            Vector3 position = Position(index);
            float scale = PlantHeight(patches[index].PlantSize);
            return kind switch
            {
                SurfaceFood.Nectar => position + new Vector3(0.048f, 0.71f, 0) * scale,
                SurfaceFood.Honeydew => position + new Vector3(0.147f, 0.51f, -0.063f) * scale,
                _ => position + new Vector3(0.29f, 0.043f, -0.04f)
            };
        }

        public void AdvanceDay(double rain)
        {
            Day++;
            for (int i = 0; i < patches.Length; i++)
                patches[i].AdvanceDay(rain, (Day + i * 2) % 7 == 0);
        }
    }
}
