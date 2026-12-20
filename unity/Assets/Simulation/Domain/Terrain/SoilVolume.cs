using System;
using System.Collections.Generic;
using static Superorganism.Domain.FoundingNest;

namespace Superorganism.Domain
{
    // Sparse occupancy for an opening or a root. One bit per cubic sample.
    internal sealed class SoilVolume
    {
        // Row-local storage also permits a bounded read of all overlapping depths.
        private readonly Dictionary<(int x, int block), uint>[] rows = new Dictionary<(int, int), uint>[Layers];

        internal SoilVolume Copy()
        {
            var copy = new SoilVolume();
            for (int i = 0; i < Layers; i++)
                if (rows[i] != null) copy.rows[i] = new(rows[i]);
            return copy;
        }

        public bool Contains(Cell cell, int count = 1)
        {
            if ((uint)cell.Layer >= Layers || rows[cell.Layer] == null) return false;
            var blocks = rows[cell.Layer];
            int z = cell.Z + 16;
            while (count > 0)
            {
                int n = Math.Min(32 - (z & 31), count);
                uint mask = (uint.MaxValue >> (32 - n)) << (z & 31);
                if (!blocks.TryGetValue((cell.X, z >> 5), out var word) ||
                    (word & mask) != mask) return false;
                z += n;
                count -= n;
            }
            return true;
        }

        public void Set(Cell cell, bool open)
        {
            if (!TrySet(cell, open)) throw new InvalidOperationException("Duplicate soil transfer");
        }

        public bool TrySet(Cell cell, bool open)
        {
            if ((uint)cell.Layer >= Layers) throw new ArgumentOutOfRangeException(nameof(cell));
            int z = cell.Z + 16;
            var blocks = rows[cell.Layer] ??= new();
            var key = (cell.X, z >> 5);
            blocks.TryGetValue(key, out uint word);
            uint mask = 1u << (z & 31);
            if (((word & mask) != 0) == open) return false;
            word ^= mask;
            if (word == 0) blocks.Remove(key);
            else blocks[key] = word;
            return true;
        }

        public IEnumerable<(int x, int row, int first, int last)> Runs(int top = 0, int bottom = Layers - 1)
        {
            for (int row = top; row <= bottom; row++)
            {
                if (rows[row] == null) continue;
                foreach (var item in rows[row])
                {
                    var (x, block) = item.Key;
                    int z = block * 32 - 16;
                    uint bits = item.Value;
                    while (bits != 0)
                    {
                        while ((bits & 1) == 0) { bits >>= 1; z++; }
                        int first = z;
                        while ((bits & 1) != 0) { bits >>= 1; z++; }
                        yield return (x, row, first, z - 1);
                    }
                }
            }
        }
    }
}
