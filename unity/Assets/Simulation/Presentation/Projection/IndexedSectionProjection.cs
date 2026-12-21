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
        private readonly Lane[] lanes;
        private readonly CavityProfile[] partialStamp = new CavityProfile[3];
        private readonly CavityProfile[][] lines = new CavityProfile[SoilLayers][];
        private readonly (int left, int right)[] bounds = new (int, int)[SoilLayers];

        public IndexedSectionProjection(int concurrency = 1)
        {
            lanes = new Lane[Math.Clamp(concurrency, 1, 4)];
            for (int i = 0; i < lanes.Length; i++) lanes[i] = new Lane(Slots / lanes.Length);
        }

        public void Project(SectionGeometry view, TerrainHistory terrain, SectionMask destination,
            SectionRegion? region, int previous)
        {
            var plane = new ProjectionPlane(view);
            destination.StartRows(region);
            int top = region?.Top ?? 0, bottom = region?.Bottom ?? SoilLayers - 1;
            // Partition only complete reads. Interleave small groups to distribute
            // dense chambers. The merge owns the shared near-floor calculation.
            int count = region.HasValue ? 1 : lanes.Length;
            void Fill(int i)
            {
                var lane = lanes[i];
                lane.Begin();
                for (int start = top + i * 8; start <= bottom; start += 8 * count)
                for (int y = start; y <= bottom && y < start + 8; y++)
                {
                    if (region.HasValue && terrain.RowRevision(y) <= previous) continue;
                    var row = terrain.ReadRow(y);
                    bounds[y] = row.Runs.IsEmpty ? (Width, -1) :
                        lane.Draw(plane, row, lines[y] ??= new CavityProfile[Width]);
                }
            }
            if (count == 1) Fill(0);
            else System.Threading.Tasks.Parallel.For(0, count, Fill);
            foreach (var p in terrain.Scored())
            {
                if (p.row < top || p.row > bottom || region.HasValue && terrain.RowRevision(p.row) <= previous) continue;
                plane.Project(p.x, p.z, p.z, partialStamp, 0, out int left, out int right);
                if (left > right) continue;
                lines[p.row] ??= new CavityProfile[Width];
                var current = bounds[p.row];
                bounds[p.row] = (Math.Min(current.left, left), Math.Max(current.right, right));
                for (int x = left; x <= right; x++) lines[p.row][x] = lines[p.row][x].Score(p.detached);
            }
            for (int y = top; y <= bottom; y++)
            {
                if (region.HasValue && terrain.RowRevision(y) <= previous) continue;
                var (left, right) = bounds[y];
                destination.ReplaceRow(y, left, right, lines[y]);
                if (left <= right) Array.Clear(lines[y], left, right - left + 1);
            }
        }

        private sealed class Lane
        {
            private readonly Entry[] entries;
            private readonly CavityProfile[] stamps;
            private int generation;

            public Lane(int capacity)
            {
                // Use a power of two for direct lookup.
                int size = 1;
                while (size * 2 <= capacity) size *= 2;
                entries = new Entry[size];
                stamps = new CavityProfile[size * Stride];
            }

            public void Begin()
            {
                if (++generation != 0) return;
                Array.Clear(entries, 0, entries.Length);
                generation = 1;
            }

            public (int, int) Draw(ProjectionPlane plane, AirRow row, CavityProfile[] line)
            {
                int left = Width, right = -1;
                if (!row.Runs.IsEmpty && plane.Intersects(row))
                {
                    foreach (var run in row.Runs)
                    {
                        int slot = unchecked(run.x * 73856093 ^ run.first * 19349663 ^ run.last * 83492791) & (entries.Length - 1);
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
                        for (int x = stamp.Left; x <= stamp.Right; x++) line[x].IncludeOpening(in stamps[offset++]);
                    }
                }
                return (left, right);
            }
        }
    }
}
