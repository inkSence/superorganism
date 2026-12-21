using System;
using static Superorganism.Application.LiveColonySession;

namespace Superorganism.Presentation
{
    // Depth-only changes update the texture but preserve identical contour strips.
    public sealed class SectionMask
    {
        public const int Width = 1024 * SoilDetail + 1;
        // Unexcavated strata need no full-width projection buffer.
        private readonly CavityProfile[][] mask = new CavityProfile[SoilLayers][];
        private readonly int[] first = new int[SoilLayers], last = new int[SoilLayers];
        private readonly int[] nearFloor = new int[Width];
        private readonly bool[] changed = new bool[SoilLayers], geometryChanged = new bool[SoilLayers];
        internal bool ReuseParts { get; set; }
        public bool HasChanges { get; private set; }
        public bool Changed(int y) => changed[y];

        internal bool Touches(int from, int to)
        {
            for (int y = Math.Max(0, from - 2); y < Math.Min(to + 2, SoilLayers); y++)
                if (geometryChanged[y]) return true;
            return false;
        }

        internal void StartRows(SectionRegion? region)
        {
            if (!region.HasValue && !ReuseParts) Clear();
            else
            {
                HasChanges = false;
                Array.Clear(changed, 0, SoilLayers);
                Array.Clear(geometryChanged, 0, SoilLayers);
            }
        }

        internal void ReplaceRow(int y, int left, int right, CavityProfile[] pixels)
        {
            int from = Math.Min(left, first[y]), to = Math.Max(right, last[y]);
            if (from > to) return;
            int length = to - from + 1;
            var target = (mask[y] ??= new CavityProfile[Width]).AsSpan(from, length);
            var source = pixels.AsSpan(from, length);
            if (!changed[y] && source.SequenceEqual(target)) return;
            for (int i = 0; i < length && !geometryChanged[y]; i++)
                geometryChanged[y] = source[i].Layers != target[i].Layers || source[i].Detached != target[i].Detached;
            HasChanges = changed[y] = true;
            source.CopyTo(target);
            first[y] = left;
            last[y] = right;
            for (int x = from; x <= to; x++)
            {
                if (nearFloor[x] > y + 1) continue;
                if ((pixels[x].Layers & 1) != 0) nearFloor[x] = y + 1;
                else if (nearFloor[x] == y + 1)
                {
                    int above = y - 1;
                    while (above >= 0 && !IsAir(x, above, -1)) above--;
                    nearFloor[x] = above + 1;
                }
            }
        }

        public int FirstSample(int row) => first[row];
        public int LastSample(int row) => last[row];
        public int FirstAir(int row)
        {
            int x = first[row];
            while (x <= last[row] && !IsAir(x, row)) x++;
            return x > last[row] ? Width : x;
        }
        public int LastAir(int row)
        {
            int x = last[row];
            while (x >= first[row] && !IsAir(x, row)) x--;
            return x < first[row] ? -1 : x;
        }
        public int NearFloor(int x) => nearFloor[x];

        public SectionMask() => Clear();

        public bool IsAir(int x, int row, int plane = 0)
        {
            if ((uint)x >= Width || (uint)row >= SoilLayers) return false;
            byte hit = Profile(x, row).Layers;
            return plane == 0 ? hit != 0 : (hit & (plane < 0 ? 1 : 4)) != 0;
        }

        public void Clear()
        {
            Array.Fill(changed, true);
            Array.Fill(geometryChanged, true);
            HasChanges = true;
            foreach (var line in mask)
                if (line != null) Array.Clear(line, 0, line.Length);
            Array.Clear(nearFloor, 0, Width);
            Array.Fill(first, Width);
            Array.Fill(last, -1);
        }

        public CavityProfile Profile(int x, int row) => mask[row] == null ? default : mask[row][x];

        internal void Include(int row, int left, int right, CavityProfile sample)
        {
            if (left < 1 || right >= Width - 1 || left > right || sample.Layers > 7)
                throw new ArgumentOutOfRangeException();
            first[row] = Math.Min(first[row], left);
            last[row] = Math.Max(last[row], right);
            var line = mask[row] ??= new CavityProfile[Width];
            for (int x = left; x <= right; x++)
            {
                line[x] = line[x].Union(sample);
                if ((sample.Layers & 1) != 0) nearFloor[x] = Math.Max(nearFloor[x], row + 1);
            }
        }
    }
}
