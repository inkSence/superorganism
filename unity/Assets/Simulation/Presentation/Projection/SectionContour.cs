using System;
using System.Numerics;
using Superorganism.Application;

namespace Superorganism.Presentation
{
    public sealed class SectionContour
    {
        private readonly ISectionSurface surface;
        private const int Width = SectionMask.Width, Rows = LiveColonySession.SoilLayers;
        private float thickness;
        private float Depth => thickness * .5f;
        private readonly Vector3[] corners = new Vector3[4];
        private readonly Vector3[] crossings = new Vector3[4];
        private readonly float[] support = new float[4];
        private readonly Vector3[] outline = new Vector3[8];
        private const float Step = LiveColonySession.SoilSpacing;

        public SectionContour(ISectionSurface surface) => this.surface = surface;

        // Each part owns entire horizontal strips. Part zero owns the relief
        // spanning columns, so a falling or disappearing crest cannot leave stale faces.
        private const int BandHeight = 16;
        public void Build(SectionMask projection, float thickness, SectionRegion? area = null)
        {
            this.thickness = thickness;
            int firstBand = (area?.Top ?? 0) / BandHeight;
            int lastBand = (area?.Bottom ?? (Rows - 1)) / BandHeight;
            for (int band = firstBand; band <= lastBand; band++)
            {
                if (!projection.Touches(band * BandHeight, (band + 1) * BandHeight)) continue;
                surface.BeginPart(band + 1);
                BuildBand(projection, band * BandHeight, Math.Min(Rows, (band + 1) * BandHeight));
            }
            surface.BeginPart(0);
            BuildRelief(projection);
        }

        private void BuildBand(SectionMask projection, int from, int to)
        {
            // The first mask opens every visible cell. A second relief preserves far recesses.
            for (int z = 0; z < 2; z++)
            {
                float depth = z == 0 ? -Depth : Depth * .56f;
                float recess = z == 0 ? 0 : .88f;
                for (int y = from - 1; y < to - 1; y++)
                {
                    float top = y < 0 ? 0 : -(y + 0.5f) * Step;
                    float bottom = -(y + 1.5f) * Step;
                    int a = Math.Max(0, y), b = y + 1;
                    int first = Math.Min(projection.FirstAir(a), projection.FirstAir(b)) - 1;
                    int last = Math.Max(projection.LastAir(a), projection.LastAir(b));
                    int start = 0;
                    for (int x = first; x <= last; x++)
                    {
                        int mask = (projection.IsAir(x, a, z) ? 1 : 0) | (projection.IsAir(x + 1, a, z) ? 2 : 0)
                            | (projection.IsAir(x + 1, b, z) ? 4 : 0) | (projection.IsAir(x, b, z) ? 8 : 0);
                        if (mask == 0) continue;
                        if (start < x) Strip(start, x, top, bottom, depth, recess);
                        start = x + 1;
                        if (mask == 15) continue;
                        float left = (x - Width / 2) * Step;
                        corners[0] = new Vector3(left, top, depth);
                        float right = (x + 1 - Width / 2) * Step;
                        corners[1] = new Vector3(right, top, depth);
                        corners[2] = new Vector3(right, bottom, depth);
                        corners[3] = new Vector3(left, bottom, depth);
                        support[0] = Support(projection, x, a, z, (mask & 1) != 0);
                        support[1] = Support(projection, x + 1, a, z, (mask & 2) != 0);
                        support[2] = Support(projection, x + 1, b, z, (mask & 4) != 0);
                        support[3] = Support(projection, x, b, z, (mask & 8) != 0);
                        RefineBoundary(mask, recess);
                    }
                    if (start < Width - 1) Strip(start, Width - 1, top, bottom, depth, recess);
                }
            }
        }

        private void BuildRelief(SectionMask projection)
        {
            Strip(0, Width - 1, 0, -(Rows - .5f) * Step, Depth + .04f, .98f);
            ProjectNearFloor(projection);
            // Continue the darkening soil beyond the playable section at overview zoom.
            const int margin = 2000 * LiveColonySession.SoilDetail;
            const float floor = -(Rows - 0.5f) * Step;
            Strip(-margin, 0, 0, floor, -Depth, 0);
            Strip(Width - 1, Width + margin, 0, floor, -Depth, 0);
            Strip(-margin, Width + margin, floor, -margin * Step, -Depth, 0);
        }

        // Project the cut-away shoulder behind the occupants so both depths remain readable.
        // Only the relief is projected. Its crest follows the actual near-side floor.
        private void ProjectNearFloor(SectionMask projection)
        {
            for (int x = 1; x < Width; x++)
            {
                int a = projection.NearFloor(x - 1), b = projection.NearFloor(x);
                if (a == 0 || b == 0 || Math.Abs(a - b) > 5) continue;
                float left = (x - 1 - Width / 2) * Step;
                outline[0] = new Vector3(left, -a * Step, Depth * .53f);
                outline[1] = new Vector3(left + Step, -b * Step, Depth * .53f);
                var slope = new Vector3(0, -Step * 10 * LiveColonySession.SoilDetail, -.10f * Depth);
                outline[2] = outline[1] + slope;
                outline[3] = outline[0] + slope;
                Polygon(4, .75f, true);
            }
        }

        private void Strip(int from, int to, float top, float bottom, float z, float recess)
        {
            if (top == 0 && to - from > 1 && from >= 0 && to < Width)
            {
                for (int x = from; x < to; x++) Strip(x, x + 1, top, bottom, z, recess);
                return;
            }
            float left = (from - Width / 2) * Step, right = (to - Width / 2) * Step;
            outline[0] = new Vector3(left, top, z);
            outline[1] = new Vector3(right, top, z);
            outline[2] = new Vector3(right, bottom, z);
            outline[3] = new Vector3(left, bottom, z);
            Polygon(4, recess);
        }

        // Smooth only the magnitude of the signed air/soil samples. Keep their signs
        // even on isolated grains or one-cell passages so no connectivity changes.
        private static float Support(SectionMask projection, int x, int y, int z, bool air)
        {
            int value = 4;
            for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                if (dx == 0 && dy == 0) continue;
                int weight = dx == 0 || dy == 0 ? 2 : 1;
                value += projection.IsAir(x + dx, Math.Max(0, y + dy), z) == air ? weight : -weight;
            }
            float support = Math.Max(3, value);
            // Shift the zero crossing towards a worked solid sample without
            // opening a path until the last material has actually been collected.
            if (!air && z == 0) support *= 1 - projection.Profile(x, y).Detached / 256f;
            return support;
        }

        // Refine only mixed cells. Bilinear half-steps share edge crossings and
        // preserve isolated grains. In ambiguous saddles keep air corners separate.
        private readonly float[] field = new float[9];
        private void RefineBoundary(int air, float recess)
        {
            float Signed(int i) => (air & (1 << i)) == 0 ? support[i] : -support[i];
            field[0] = Signed(0);
            field[2] = Signed(1);
            field[8] = Signed(2);
            field[6] = Signed(3);
            field[1] = (field[0] + field[2]) * .5f;
            field[3] = (field[0] + field[6]) * .5f;
            field[5] = (field[2] + field[8]) * .5f;
            field[7] = (field[6] + field[8]) * .5f;
            field[4] = (field[1] + field[7]) * .5f;
            if (air == 5 || air == 10) field[4] = Math.Max(.5f, field[4]);

            var origin = corners[0];
            var half = (corners[2] - origin) * .5f;
            for (int row = 0; row < 2; row++)
            for (int col = 0; col < 2; col++)
            {
                int mask = 0;
                for (int i = 0; i < 4; i++)
                {
                    int x = col + (i == 1 || i == 2 ? 1 : 0), y = row + (i >= 2 ? 1 : 0);
                    corners[i] = origin + new Vector3(x * half.X, y * half.Y, 0);
                    float sample = field[3 * y + x];
                    if (sample < 0) mask |= 1 << i;
                    support[i] = Math.Max(.001f, Math.Abs(sample));
                }
                if (mask != 15) Boundary(mask, recess);
            }
        }

        private void Boundary(int air, float recess)
        {
            int count = 0;
            // Each air corner cuts a separate bevel in the diagonal cases.
            Vector3 enter = default, leave = default;
            for (int i = 0; i < 4; i++)
            {
                int next = (i + 1) % 4;
                bool solid = (air & (1 << i)) == 0;
                if (solid) outline[count++] = corners[i];
                if (solid == ((air & (1 << next)) == 0)) continue;
                // Use identical arithmetic on both sides of each shared edge.
                int a = solid ? i : next, b = solid ? next : i;
                var crossing = corners[a] + (corners[b] - corners[a]) * (support[a] / (support[a] + support[b]));
                outline[count++] = crossings[i] = crossing;
                if (solid) enter = crossing;
                else leave = crossing;
            }
            Polygon(count, recess);
            if (air == 0) return;
            if (air == 5 || air == 10)
            {
                for (int i = air == 5 ? 0 : 1; i < 4; i += 2)
                    Wall(crossings[i], crossings[(i + 3) % 4]);
            }
            else Wall(leave, enter);
        }

        private void Wall(Vector3 leave, Vector3 enter)
        {
            outline[0] = leave;
            outline[1] = enter;
            outline[2] = enter + Vector3.UnitZ * thickness;
            outline[3] = leave + Vector3.UnitZ * thickness;
            Polygon(4, 0.7f);
        }

        private void Polygon(int count, float recess, bool shoulder = false) =>
            surface.Polygon(outline.AsSpan(0, count), recess, shoulder);
    }
}
