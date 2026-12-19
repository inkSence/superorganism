using System;
using System.Collections.Generic;
using static Superorganism.Domain.FoundingNest;

namespace Superorganism.Domain
{
    // One bit per cubic sample. Keep the founding shaft inside one word.
    internal sealed class SoilVolume
    {
        internal SoilVolume Copy() => new() { openings = new(openings) };

        private Dictionary<(int x, int row, int block), uint> openings = new();

        public bool Contains(Cell cell, int count = 1)
        {
            int z = cell.Z + 16;
            while (count > 0)
            {
                int n = Math.Min(32 - (z & 31), count);
                uint mask = (uint.MaxValue >> (32 - n)) << (z & 31);
                if (!openings.TryGetValue((cell.X, cell.Layer, z >> 5), out var word) ||
                    (word & mask) != mask) return false;
                z += n;
                count -= n;
            }
            return true;
        }

        public void Set(Cell cell, bool open)
        {
            if ((uint)cell.Layer >= Layers) throw new ArgumentOutOfRangeException(nameof(cell));
            int z = cell.Z + 16;
            var key = (cell.X, cell.Layer, z >> 5);
            openings.TryGetValue(key, out uint word);
            uint mask = 1u << (z & 31);
            if (((word & mask) != 0) == open) throw new InvalidOperationException("Duplicate soil transfer");
            word ^= mask;
            if (word == 0) openings.Remove(key);
            else openings[key] = word;
        }

        public IEnumerable<(int x, int row, int first, int last)> Runs()
        {
            foreach (var item in openings)
            {
                var (x, row, block) = item.Key;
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
