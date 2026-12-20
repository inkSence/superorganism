using System;
using static Superorganism.Application.LiveColonySession;

namespace Superorganism.Presentation
{
    // Each sample is a union of near, middle and far occupancy bits.
    public sealed class SectionMask
    {
        public const int Width = 1024 * SoilDetail + 1;
        private readonly byte[] mask = new byte[Width * SoilLayers];
        private readonly int[] first = new int[SoilLayers], last = new int[SoilLayers];
        private readonly int[] nearFloor = new int[Width];
        public int FirstAir(int row) => first[row];
        public int LastAir(int row) => last[row];
        public int NearFloor(int x) => nearFloor[x];

        public SectionMask() => Clear();

        public bool IsAir(int x, int row, int plane = 0)
        {
            if ((uint)x >= Width || (uint)row >= SoilLayers) return false;
            byte hit = mask[row * Width + x];
            return plane == 0 ? hit != 0 : (hit & (plane < 0 ? 1 : 4)) != 0;
        }

        public void Clear()
        {
            Array.Clear(mask, 0, mask.Length);
            Array.Clear(nearFloor, 0, Width);
            Array.Fill(first, Width);
            Array.Fill(last, -1);
        }

        // A removed opening may reveal a much higher floor in the same column.
        // Repair those columns from the unchanged rows above before restamping.
        internal void ClearRows(int top, int bottom)
        {
            for (int y = top; y <= bottom; y++)
            {
                if (last[y] < 0) continue;
                Array.Clear(mask, y * Width + first[y], last[y] - first[y] + 1);
                first[y] = Width;
                last[y] = -1;
            }
            for (int x = 1; x < Width - 1; x++)
            {
                if (nearFloor[x] <= top || nearFloor[x] > bottom + 1) continue;
                int y = top - 1;
                while (y >= 0 && !IsAir(x, y, -1)) y--;
                nearFloor[x] = y + 1;
            }
        }

        public void Include(int row, int left, int right, byte layers)
        {
            if (left < 1 || right >= Width - 1 || left > right || layers is 0 or > 7)
                throw new ArgumentOutOfRangeException();
            first[row] = Math.Min(first[row], left);
            last[row] = Math.Max(last[row], right);
            for (int x = left; x <= right; x++)
            {
                mask[row * Width + x] |= layers;
                if ((layers & 1) != 0) nearFloor[x] = Math.Max(nearFloor[x], row + 1);
            }
        }
    }
}
