using Superorganism.Domain;

namespace Superorganism.Application
{
    // Queries never consume changes. Multiple observers can follow different revisions.
    public readonly struct TerrainChangeSet
    {
        public int Revision { get; }
        public bool RequiresFullRead { get; }
        public bool HasRegion { get; }
        public (int x, int row, int z) Min { get; }
        public (int x, int row, int z) Max { get; }

        internal TerrainChangeSet(int revision, bool fullRead, TerrainRegion? region = null)
        {
            Revision = revision;
            RequiresFullRead = fullRead;
            HasRegion = region.HasValue;
            var bounds = region.GetValueOrDefault();
            Min = (bounds.Min.X, bounds.Min.Layer, bounds.Min.Z);
            Max = (bounds.Max.X, bounds.Max.Layer, bounds.Max.Z);
        }
    }

    // Scoped to one world. Older cursors always fall back to a complete read.
    public sealed class TerrainHistory
    {
        private readonly TerrainChange[] recent = new TerrainChange[64];
        private readonly int initial;
        public int Revision { get; private set; }

        internal TerrainHistory(FoundingNest nest)
        {
            initial = Revision = nest.Revision;
            nest.Changed += Record;
        }

        private void Record(TerrainChange change)
        {
            Revision = change.Revision;
            recent[Revision % recent.Length] = change;
        }

        public TerrainChangeSet Since(int previous)
        {
            if (previous < initial || previous > Revision || Revision - previous > recent.Length)
                return new TerrainChangeSet(Revision, true);
            TerrainRegion? bounds = null;
            for (int i = previous; i < Revision; i++)
            {
                var region = recent[(i + 1) % recent.Length].Region;
                bounds = bounds?.Union(region) ?? region;
            }
            return new TerrainChangeSet(Revision, false, bounds);
        }
    }
}
