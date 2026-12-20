using Superorganism.Domain;
using System.Numerics;

namespace Superorganism.Application
{
    public enum Weather { Dry, Rain }

    public sealed class SurfaceExperiment
    {
        private readonly SurfaceHabitat habitat;
        private readonly FoundingColony colony;
        internal SurfaceExperiment(FoundingColony colony) : this(colony.Habitat) => this.colony = colony;
        public SurfaceExperiment() : this(new SurfaceHabitat()) {}
        internal SurfaceExperiment(SurfaceHabitat habitat) => this.habitat = habitat;

        public int Day => habitat.Day;
        public int PatchCount => habitat.Count;
        public const int Sites = BroadBean.Sites;
        public static float StemProfile(float x, float z) => BeanCanopy.Profile(x, z);
        public static float BasalRadius(float y) => BeanCanopy.LowerRadius(y);
        public const float StemRadius = BroadBean.Radius, Millimetre = WorldScale.Millimetre;
        public static Vector3 PatchPosition(int index) => SurfaceHabitat.Position(index);
        public const float Node = BroadBean.Node;
        public static Vector3 Nectary(int side) => BroadBean.Nectary(side);
        public static Vector3 StemNormal(int side) => BroadBean.Flank(side);
        public const int FallSites = SurfacePatch.FallSites;
        public const float FlyLength = FallenFly.Length;
        public Vector3 FlyOffset(int patch, int site) => habitat.Patch(patch).Fly(site).Offset;
        public Vector3 FlyAxis(int patch, int site) => habitat.Patch(patch).Fly(site).Axis;
        public Vector3 FlyFeedingPoint(int patch, int site) => habitat.Patch(patch).Fly(site).FeedingPoint;
        public bool HasRemains(int patch, int site) => habitat.Patch(patch).Fly(site).Present;
        public float TissueFraction(int patch, int site) =>
            (float)(habitat.Patch(patch).Fly(site).Tissue / FallenFly.Initial);
        public static Vector3 ColonyCentre => Vector3.UnitY * (BroadBean.ColonyBase + .49f);
        public void AdvanceDay(Weather weather) => habitat.AdvanceDay(weather == Weather.Rain ? .57 : 0);
        public PatchView Observe(int index) => new(habitat.Patch(index));
        public AphidView? ObserveAphid(int index, int site)
        {
            var aphid = habitat.Patch(index).Plant.Resident(site);
            return aphid == null ? null : new AphidView(aphid, colony?.Tick ?? 0);
        }

        public AphidView? FindAphid(int index, int id)
        {
            if (index < 0 || index >= PatchCount || id <= 0) return null;
            var plant = habitat.Patch(index).Plant;
            for (int site = 0; site < Sites; site++)
                if (plant.Resident(site)?.Id == id) return ObserveAphid(index, site);
            return null;
        }

        public (int order, float extent) RootBranch(int index, int branch)
        {
            var axis = habitat.Patch(index).Plant.Roots.Branch(branch);
            return (axis.Order, axis.Extent);
        }

        // Axial distances in millimetres. Return position and radius in world units.
        public (Vector3 point, float radius) RootSample(int index, int branch, float distance)
        {
            return habitat.Patch(index).Plant.Roots.Sample(branch, distance);
        }

        public readonly struct AphidView
        {
            public readonly int Id;
            public readonly float Length, Tilt;
            public readonly Vector3 Feet, Normal, Drop;
            public readonly double Honeydew, Presented;

            public readonly bool Nymph;
            internal AphidView(BlackBeanAphid aphid, int tick) => (Id, Length, Tilt, Feet, Normal, Drop, Honeydew, Presented, Nymph) =
                (aphid.Id, aphid.Length, aphid.Tilt, aphid.Feet, aphid.Normal, aphid.Drop, aphid.Honeydew, aphid.PresentedAt(tick), !aphid.Adult);
        }

        public readonly struct PatchView
        {
            public readonly double Moisture, Vigour, LeftNectar, RightNectar, Honeydew, Insect;
            public double Nectar => LeftNectar + RightNectar;
            public readonly int Aphids, Nymphs, RootBranches;
            public readonly float Height, RootDepth;
            public readonly BeanCanopy Canopy;
            internal PatchView(SurfacePatch patch)
            {
                Moisture = patch.Moisture;
                var plant = patch.Plant;
                Height = plant.Height;
                Canopy = plant.Canopy;
                RootDepth = plant.Roots.Depth * Millimetre;
                RootBranches = plant.Roots.Count;
                Vigour = plant.Vigour;
                Aphids = plant.AphidCount;
                Nymphs = 0;
                for (int site = 0; site < Sites; site++)
                    if (plant.Resident(site)?.Adult == false) Nymphs++;
                LeftNectar = plant.NectarAt(0);
                RightNectar = plant.NectarAt(1);
                Honeydew = plant.Honeydew;
                Insect = patch.Insect;
            }
        }
    }
}
