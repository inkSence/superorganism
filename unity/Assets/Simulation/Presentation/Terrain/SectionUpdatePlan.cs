using Superorganism.Application;

namespace Superorganism.Presentation
{
    // A region describes the affected samples, independently of how the surface is rebuilt.
    public readonly struct SectionUpdatePlan
    {
        public bool PlaneChanged { get; }
        public bool RefreshAppearance { get; }
        public bool Rebuild { get; }
        public bool RequiresFullRead { get; }
        public SectionRegion? AffectedRegion { get; }

        internal SectionUpdatePlan(SectionGeometry geometry, TerrainChangeSet change,
            bool planeChanged, bool dayChanged)
        {
            PlaneChanged = planeChanged;
            RefreshAppearance = planeChanged || dayChanged;
            RequiresFullRead = planeChanged || change.RequiresFullRead;
            AffectedRegion = RequiresFullRead ? null : geometry.AffectedBy(change);
            Rebuild = RequiresFullRead || AffectedRegion.HasValue;
        }
    }
}
