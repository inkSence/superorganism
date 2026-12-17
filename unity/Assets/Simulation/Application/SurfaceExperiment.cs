using Superorganism.Domain;

namespace Superorganism.Application
{
    internal enum Weather { Dry, Rain }

    internal sealed class SurfaceExperiment
    {
        private readonly SurfaceHabitat habitat;
        public SurfaceExperiment() : this(new SurfaceHabitat()) {}
        public SurfaceExperiment(SurfaceHabitat habitat) => this.habitat = habitat;

        public int Day => habitat.Day;
        public int PatchCount => habitat.Count;
        public static System.Numerics.Vector3 PatchPosition(int index) => SurfaceHabitat.Position(index);
        public static float PlantScale(double size) => SurfaceHabitat.PlantHeight(size);
        public void AdvanceDay(Weather weather) => habitat.AdvanceDay(weather == Weather.Rain ? 0.57 : 0);

        public PatchView Observe(int index)
        {
            SurfacePatch patch = habitat.Patch(index);
            return new PatchView(patch.Moisture, patch.PlantSize, patch.Aphids, patch.Nectar,
                patch.Honeydew, patch.Insect);
        }

        public double Take(int index, SurfaceFood kind, double requested) => habitat.Patch(index).Take(kind, requested);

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
