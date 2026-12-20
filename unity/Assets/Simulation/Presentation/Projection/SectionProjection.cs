using System;
using System.Collections.Generic;
using System.Numerics;
using Superorganism.Application;
using static Superorganism.Application.LiveColonySession;

namespace Superorganism.Presentation
{
    // CPU reference projection of the openings within a finite slab.
    public sealed class SectionProjection : ISectionProjection
    {
        private const int Width = SectionMask.Width;

        public void Project(SectionGeometry view, LiveColonySession session, SectionMask destination,
            SectionRegion? region, int previous) =>
            Project(view, session.AirRuns(region?.Top ?? 0, region?.Bottom ?? SoilLayers - 1), destination, region);

        public void Project(SectionGeometry view, IEnumerable<(int x, int row, int first, int last)> runs,
            SectionMask destination, SectionRegion? region = null)
        {
            if (region is SectionRegion area) destination.ClearRows(area.Top, area.Bottom);
            else destination.Clear();
            var plane = new ProjectionPlane(view);
            var pixels = new byte[Width];
            foreach (var run in runs)
            {
                if (region.HasValue && (run.row < region.Value.Top || run.row > region.Value.Bottom)) continue;
                plane.Project(run.x, run.first, run.last, pixels, 0, out int left, out int right);
                for (int x = left; x <= right; x++) destination.Include(run.row, x, x, pixels[x - left]);
            }
        }
    }

    // Shared scalar clipping rules for both reference and indexed traversal.
    internal readonly struct ProjectionPlane
    {
        private const int Width = SectionMask.Width;
        private readonly Vector3 origin, forward, right;
        private readonly float half, pad;

        public ProjectionPlane(SectionGeometry view)
        {
            origin = view.Origin / SoilSpacing;
            half = view.Thickness * .5f / SoilSpacing;
            forward = view.Forward;
            right = view.Right;
            pad = .5f * (Math.Abs(forward.X) + Math.Abs(forward.Z));
        }

        public bool Intersects(AirRow row)
        {
            float x0 = row.MinX - SoilWidth / 2 - origin.X, x1 = row.MaxX - SoilWidth / 2 - origin.X;
            float z0 = row.MinZ - origin.Z, z1 = row.MaxZ - origin.Z;
            // Keep touching boxes and guard against rounding at grazing angles.
            float a = x0 * forward.X, b = x1 * forward.X;
            float c = z0 * forward.Z, d = z1 * forward.Z;
            float limit = half + pad + .01f;
            return Math.Min(a, b) + Math.Min(c, d) <= limit && Math.Max(a, b) + Math.Max(c, d) >= -limit;
        }

        public void Project(int column, int first, int last, byte[] pixels, int index,
            out int left, out int rightmost)
        {
            left = Width;
            rightmost = -1;
            float x = column - SoilWidth / 2 - origin.X;
            float lo = first - origin.Z, hi = last - origin.Z;
            // Intersect consecutive Z samples with both clipping planes.
            float shift = x * forward.X;
            float limit = half + pad;
            if (Math.Abs(forward.Z) < .000001f)
            {
                if (Math.Abs(shift) > limit) return;
            }
            else
            {
                float a = (-limit - shift) / forward.Z, b = (limit - shift) / forward.Z;
                lo = Math.Max(lo, Math.Min(a, b));
                hi = Math.Min(hi, Math.Max(a, b));
                if (lo > hi) return;
            }
            float start = x * right.X + lo * right.Z, end = x * right.X + hi * right.Z;
            left = Math.Max(1, Width / 2 + (int)Math.Ceiling(Math.Min(start, end) - pad));
            rightmost = Math.Min(Width - 2, Width / 2 + (int)Math.Floor(Math.Max(start, end) + pad));
            if (left > rightmost) return;
            // Most depth runs stay in one relief layer. Stamp their whole
            // span at once. Only straddling runs need per-pixel clipping.
            float firstDepth = shift + lo * forward.Z, lastDepth = shift + hi * forward.Z;
            float low = Math.Min(firstDepth, lastDepth), high = Math.Max(firstDepth, lastDepth);
            float border = .25f * half;
            if (high < -border || low > border || (low >= -border && high <= border))
            {
                byte value = high < -border ? (byte)3 : low > border ? (byte)6 : (byte)2;
                for (int u = left; u <= rightmost; u++) pixels[index++] = value;
                return;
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
                pixels[index++] = (byte)bits;
            }
        }
    }
}
