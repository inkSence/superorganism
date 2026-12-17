using System;

namespace Superorganism.Domain
{
    // A transverse section through one navigation cell. Cut inward from the exposed edge.
    internal sealed class SoilFace
    {
        public const int Resolution = 6;
        private readonly int[] order = new int[Resolution * Resolution];
        private readonly int count;
        private ulong removed;
        public int Mass { get; private set; }
        public bool Clear => Mass == count;
        public int Resistance { get; }
        public bool Missing(int x, int y) => (removed & (1UL << (x + Resolution * y))) != 0;

        public SoilFace(FoundingNest.Cell cell, int dx, int dy, bool founding)
        {
            int texture = cell.X * 73 + cell.Layer * 157 + cell.Z * 31;
            Resistance = 1 + texture % 3;
            for (int step = 0; step < Resolution; step++)
            {
                // A connected central passage with uneven shoulders. Keep the walking floor clear.
                int depth = dx + dy < 0 ? Resolution - 1 - step : step;
                int grain = (texture + depth * (founding ? 17 : 1)) % 7;
                foreach (int cross in new[] { 2, 3, 1, 4, 0, 5 })
                {
                    if (founding && cell.Layer > 0 && cross == 0 && grain == 1) continue;
                    if (!founding && cross == 0 && grain < 5) continue;
                    if (!founding && cross == 5 && dx == 0 && grain > 2) continue;
                    if (!founding && cross == 1 && dx != 0 && grain == 0) continue;
                    int x = dx == 0 ? cross : depth;
                    int y = dx == 0 ? depth : cross;
                    order[count++] = x + Resolution * y;
                }
            }
        }

        public int Scrape(int capacity)
        {
            int amount = Math.Min(capacity, count - Mass);
            for (int i = 0; i < amount; i++) removed |= 1UL << order[Mass++];
            return amount;
        }
    }
}
