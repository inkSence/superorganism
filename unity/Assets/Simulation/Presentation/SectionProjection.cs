using System;
using System.Collections.Generic;
using System.Numerics;
using static Superorganism.Application.LiveColonySession;

namespace Superorganism.Presentation
{
    // Orthographic union of openings in the observation slab. One byte records
    // near, middle and far occupancy. Never mutate the world's sparse cells.
    internal sealed class SectionProjection
    {
        public const int Width = 1024 * SoilDetail + 1;
        private const float Step = SoilSpacing;
        private readonly byte[] mask = new byte[Width * SoilLayers];
        private readonly int[] first = new int[SoilLayers], last = new int[SoilLayers];
        public int FirstAir(int row) => first[row];
        public int LastAir(int row) => last[row];
        public bool IsAir(int x, int row, int plane = 0)
        {
            if ((uint)x >= Width || (uint)row >= SoilLayers) return false;
            byte hit = mask[row * Width + x];
            return plane == 0 ? hit != 0 : (hit & (plane < 0 ? 1 : 4)) != 0;
        }

        public void Project(SectionViewModel view, Vector3 origin,
            IEnumerable<(int x, int row, int first, int last)> runs)
        {
            Array.Clear(mask, 0, mask.Length);
            Array.Fill(first, Width);
            Array.Fill(last, -1);
            float half = view.Thickness * .5f / Step;
            var forward = view.Forward;
            var right = view.Right;
            origin /= Step;
            float pad = .5f * (Math.Abs(forward.X) + Math.Abs(forward.Z));
            foreach (var run in runs)
            {
                float x = run.x - SoilWidth / 2 - origin.X;
                float lo = run.first - origin.Z, hi = run.last - origin.Z;
                // Intersect consecutive Z samples with both clipping planes.
                float shift = x * forward.X;
                float limit = half + pad;
                if (Math.Abs(forward.Z) < .000001f)
                {
                    if (Math.Abs(shift) > limit) continue;
                }
                else
                {
                    float a = (-limit - shift) / forward.Z, b = (limit - shift) / forward.Z;
                    lo = Math.Max(lo, Math.Min(a, b));
                    hi = Math.Min(hi, Math.Max(a, b));
                    if (lo > hi) continue;
                }
                float start = x * right.X + lo * right.Z, end = x * right.X + hi * right.Z;
                int left = Math.Max(1, Width / 2 + (int)Math.Ceiling(Math.Min(start, end) - pad));
                int rightmost = Math.Min(Width - 2, Width / 2 + (int)Math.Floor(Math.Max(start, end) + pad));
                if (left > rightmost) continue;
                int y = run.row;
                first[y] = Math.Min(first[y], left);
                last[y] = Math.Max(last[y], rightmost);
                // Most depth runs stay in one relief layer. Stamp their whole
                // span at once. Only straddling runs need per-pixel clipping.
                float firstDepth = shift + lo * forward.Z, lastDepth = shift + hi * forward.Z;
                float low = Math.Min(firstDepth, lastDepth), high = Math.Max(firstDepth, lastDepth);
                float border = .25f * half;
                if (high < -border || low > border || (low >= -border && high <= border))
                {
                    byte value = high < -border ? (byte)3 : low > border ? (byte)6 : (byte)2;
                    int stop = y * Width + rightmost;
                    for (int index = y * Width + left; index <= stop; index++) mask[index] |= value;
                    continue;
                }
                for (int u = left; u <= rightmost; u++)
                {
                    // Use the entire footprint of the pixel, even at grazing angles.
                    float front = lo, back = hi;
                    if (Math.Abs(right.Z) >= .000001f)
                    {
                        float offset = u - Width / 2 - x * right.X;
                        float a = (offset - pad) / right.Z, b = (offset + pad) / right.Z;
                        front = Math.Max(lo, Math.Min(a, b));
                        back = Math.Min(hi, Math.Max(a, b));
                    }
                    float d1 = shift + front * forward.Z, d2 = shift + back * forward.Z;
                    int bits = 2;
                    if (Math.Min(d1, d2) < -.25f * half) bits |= 1;
                    if (Math.Max(d1, d2) > .25f * half) bits |= 4;
                    mask[y * Width + u] |= (byte)bits;
                }
            }
        }
    }
}
