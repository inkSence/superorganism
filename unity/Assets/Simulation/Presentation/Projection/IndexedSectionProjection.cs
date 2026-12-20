using System;
using Superorganism.Application;
using static Superorganism.Application.LiveColonySession;

namespace Superorganism.Presentation
{
    // At a fixed angle a column fragment projects identically at every height.
    // Cache its exact footprint, including relief bits. Collisions just evict an entry.
    public sealed class IndexedSectionProjection : ISectionProjection
    {
        private const int Slots = 16384, Width = SectionMask.Width;
        // Air intervals are contained in a 32-sample depth word plus a pixel margin.
        private const int Stride = 34;
        private struct Entry
        {
            public int Generation, X, First, Last, Left, Right;
        }
        private readonly Entry[] entries = new Entry[Slots];
        private readonly byte[] stamps = new byte[Slots * Stride];
        private readonly byte[] line = new byte[Width];
        private int generation;

        public void Project(SectionGeometry view, LiveColonySession session, SectionMask destination,
            SectionRegion? region, int previous)
        {
            if (++generation == 0)
            {
                Array.Clear(entries, 0, entries.Length);
                generation = 1;
            }
            var plane = new ProjectionPlane(view);
            destination.StartRows(region);
            for (int y = region?.Top ?? 0; y <= (region?.Bottom ?? SoilLayers - 1); y++)
            {
                if (region.HasValue && session.Terrain.RowRevision(y) <= previous) continue;
                var row = session.Terrain.ReadRow(y);
                int left = Width, right = -1;
                if (!row.Runs.IsEmpty && plane.Intersects(row))
                {
                    foreach (var run in row.Runs)
                    {
                        int slot = unchecked(run.x * 73856093 ^ run.first * 19349663 ^ run.last * 83492791) & (Slots - 1);
                        int offset = slot * Stride;
                        ref var stamp = ref entries[slot];
                        if (stamp.Generation != generation || stamp.X != run.x ||
                            stamp.First != run.first || stamp.Last != run.last)
                        {
                            stamp.Generation = generation;
                            stamp.X = run.x;
                            stamp.First = run.first;
                            stamp.Last = run.last;
                            plane.Project(run.x, run.first, run.last, stamps, offset, out stamp.Left, out stamp.Right);
                        }
                        if (stamp.Left > stamp.Right) continue;
                        if (stamp.Left < left) left = stamp.Left;
                        if (stamp.Right > right) right = stamp.Right;
                        for (int x = stamp.Left; x <= stamp.Right; x++) line[x] |= stamps[offset++];
                    }
                }
                destination.ReplaceRow(y, left, right, line);
                if (left <= right) Array.Clear(line, left, right - left + 1);
            }
        }
    }
}
