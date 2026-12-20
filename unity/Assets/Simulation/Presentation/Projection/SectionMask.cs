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
        private readonly bool[] changed = new bool[SoilLayers];
        public bool HasChanges { get; private set; }
        public bool Changed(int y) => changed[y];

        internal bool Touches(int from, int to)
        {
            for (int y = Math.Max(0, from - 2); y < Math.Min(to + 2, SoilLayers); y++)
                if (changed[y]) return true;
            return false;
        }

        internal void StartRows(SectionRegion? region)
        {
            if (!region.HasValue) Clear();
            else
            {
                HasChanges = false;
                Array.Clear(changed, 0, SoilLayers);
            }
        }

        internal void ReplaceRow(int y, int left, int right, byte[] pixels)
        {
            int from = Math.Min(left, first[y]), to = Math.Max(right, last[y]);
            if (from > to) return;
            int length = to - from + 1;
            var target = mask.AsSpan(y * Width + from, length);
            var source = pixels.AsSpan(from, length);
            if (!changed[y] && source.SequenceEqual(target)) return;
            HasChanges = changed[y] = true;
            source.CopyTo(target);
            first[y] = left;
            last[y] = right;
            for (int x = from; x <= to; x++)
            {
                if (nearFloor[x] > y + 1) continue;
                if ((pixels[x] & 1) != 0) nearFloor[x] = y + 1;
                else if (nearFloor[x] == y + 1)
                {
                    int above = y - 1;
                    while (above >= 0 && !IsAir(x, above, -1)) above--;
                    nearFloor[x] = above + 1;
                }
            }
        }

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
            Array.Fill(changed, true);
            HasChanges = true;
            Array.Clear(mask, 0, mask.Length);
            Array.Clear(nearFloor, 0, Width);
            Array.Fill(first, Width);
            Array.Fill(last, -1);
        }

        // A removed opening may reveal a much higher floor in the same column.
        // Repair those columns from the unchanged rows above before restamping.
        internal void ClearRows(int top, int bottom)
        {
            HasChanges = true;
            Array.Clear(changed, 0, SoilLayers);
            Array.Fill(changed, true, top, bottom - top + 1);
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
