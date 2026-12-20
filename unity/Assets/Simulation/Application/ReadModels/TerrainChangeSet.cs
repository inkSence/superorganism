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
        private readonly FoundingNest nest;
        private readonly int[] rowRevision = new int[FoundingNest.Layers];
        private readonly AirRow[] rows = new AirRow[FoundingNest.Layers];
        private readonly int initial;

        public System.Collections.Generic.IEnumerable<(int x, int row, int first, int last)> AirRuns(
            int top = 0, int bottom = FoundingNest.Layers - 1) => nest.AirRuns(top, bottom);

        public System.Collections.Generic.IEnumerable<(int x, int row, int z, byte detached)> Scored()
        {
            foreach (var contact in nest.Scored)
                yield return (contact.Key.X, contact.Key.Layer, contact.Key.Z, contact.Value);
        }

        public int RowRevision(int y) => rowRevision[y];

        public AirRow ReadRow(int y)
        {
            var row = rows[y] ??= new AirRow();
            row.Refresh(nest, y, rowRevision[y]);
            return row;
        }

        public int Revision { get; private set; }

        internal TerrainHistory(FoundingNest nest)
        {
            this.nest = nest;
            initial = Revision = nest.Revision;
            nest.Changed += Record;
        }

        private void Record(TerrainChange change)
        {
            Revision = change.Revision;
            for (int y = change.Region.Min.Layer; y <= change.Region.Max.Layer; y++) rowRevision[y] = Revision;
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
