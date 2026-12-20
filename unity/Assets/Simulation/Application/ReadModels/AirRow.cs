using System;
using Superorganism.Domain;

namespace Superorganism.Application
{
    // Lazy read index. Consumers can inspect a row without enumerating the
    // volume again. Its span is valid until the next simulation change.
    public sealed class AirRow
    {
        private (int x, int first, int last)[] runs = Array.Empty<(int, int, int)>();
        private int count;
        public ReadOnlySpan<(int x, int first, int last)> Runs => runs.AsSpan(0, count);
        public int Revision { get; private set; } = -1;
        public int MinX { get; private set; }
        public int MaxX { get; private set; }
        public int MinZ { get; private set; }
        public int MaxZ { get; private set; }

        internal void Refresh(FoundingNest nest, int row, int revision)
        {
            if (Revision == revision) return;
            count = 0;
            MinX = MinZ = int.MaxValue;
            MaxX = MaxZ = int.MinValue;
            foreach (var run in nest.AirRuns(row, row))
            {
                if (count == runs.Length) Array.Resize(ref runs, Math.Max(16, 2 * count));
                runs[count++] = (run.x, run.first, run.last);
                MinX = Math.Min(MinX, run.x);
                MaxX = Math.Max(MaxX, run.x);
                MinZ = Math.Min(MinZ, run.first);
                MaxZ = Math.Max(MaxZ, run.last);
            }
            Revision = revision;
        }
    }
}
