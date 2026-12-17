using Superorganism.Domain;
using System.Numerics;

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
        public const int Sites = BroadBean.Sites;
        public const float StemRadius = BroadBean.Radius, Millimetre = BroadBean.Millimetre;
        public static Vector3 PatchPosition(int index) => SurfaceHabitat.Position(index);
        public static Vector3 Nectary => BroadBean.Nectary;
        public static Vector3 InsectOffset => SurfaceHabitat.InsectOffset;
        public static Vector3 ColonyCentre => Vector3.UnitY * (BroadBean.ColonyBase + .49f);
        public void AdvanceDay(Weather weather) => habitat.AdvanceDay(weather == Weather.Rain ? .57 : 0);
        public PatchView Observe(int index) => new(habitat.Patch(index));
        public AphidView? ObserveAphid(int index, int site)
        {
            var aphid = habitat.Patch(index).Plant.Resident(site);
            return aphid == null ? null : new AphidView(aphid);
        }

        internal readonly struct AphidView
        {
            public readonly int Id;
            public readonly float Length, Tilt;
            public readonly Vector3 Feet, Normal, Drop;
            public readonly double Honeydew;

            public AphidView(BlackBeanAphid aphid) => (Id, Length, Tilt, Feet, Normal, Drop, Honeydew) =
                (aphid.Id, aphid.Length, aphid.Tilt, aphid.Feet, aphid.Normal, aphid.Drop, aphid.Honeydew);
        }

        internal readonly struct PatchView
        {
            public readonly double Moisture, Vigour, Nectar, Honeydew, Insect;
            public readonly int Aphids;
            public readonly float Height;
            public PatchView(SurfacePatch patch)
            {
                Moisture = patch.Moisture;
                var plant = patch.Plant;
                Height = plant.Height;
                Vigour = plant.Vigour;
                Aphids = plant.AphidCount;
                Nectar = plant.Nectar;
                Honeydew = plant.Honeydew;
                Insect = patch.Insect;
            }
        }
    }
}
