using Superorganism.Domain;

namespace Superorganism.Application
{
    internal enum Weather { Dry, Rain }

    internal sealed class SurfaceExperiment
    {
        private readonly SurfacePatch[] patches =
        {
            new SurfacePatch(0.55, 0.45, 0),
            new SurfacePatch(0.42, 0.39, 0.12),
            new SurfacePatch(0.32, 0.25, 0.04)
        };

        public int Day { get; private set; }
        public int PatchCount => patches.Length;

        public void AdvanceDay(Weather weather)
        {
            Day++;
            for (int i = 0; i < patches.Length; i++)
                patches[i].AdvanceDay(weather == Weather.Rain ? 0.57 : 0, (Day + i * 2) % 7 == 0);
        }

        public PatchView Observe(int index)
        {
            SurfacePatch patch = patches[index];
            return new PatchView(patch.Moisture, patch.PlantSize, patch.Aphids, patch.Nectar,
                patch.Honeydew, patch.Insect);
        }

        public double Take(int index, SurfaceFood kind, double requested) => patches[index].Take(kind, requested);

        internal readonly struct PatchView
        {
            public readonly double Moisture, PlantSize, Aphids, Nectar, Honeydew, Insect;

            public PatchView(double moisture, double plantSize, double aphids, double nectar, double honeydew, double insect)
            {
                Moisture = moisture;
                PlantSize = plantSize;
                Aphids = aphids;
                Nectar = nectar;
                Honeydew = honeydew;
                Insect = insect;
            }
        }
    }
}
