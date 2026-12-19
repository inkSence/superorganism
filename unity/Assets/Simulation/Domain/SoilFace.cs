using System;
using System.Collections.Generic;
using static Superorganism.Domain.FoundingNest;

namespace Superorganism.Domain
{
    // An ordered set of exposed samples, not a tile that must be removed as a unit.
    internal sealed class SoilFace
    {
        private readonly Queue<Cell> front = new();
        public Cell? FirstRoot
        {
            get
            {
                foreach (var sample in front)
                    if (soil.IsRoot(sample)) return sample;
                return null;
            }
        }
        public bool Clear => front.Count == 0;
        public Cell Next => front.Peek();
        private readonly NestSoil soil;
        public SoilFace(NestSoil soil) => this.soil = soil;
        public int Resistance => 1 + Texture(Next) % 3 + soil.ExtraResistance(Next.Centre);
        private static int Texture(Cell p) =>
            ((p.X / 4 * 73 ^ p.Layer / 5 * 157 ^ p.Z * 31) & 0x7fffffff);

        private static int Shoulder(int x, int row, int side)
        {
            double contour = Math.Sin(row * 0.21 + x + side) + 0.65 * Math.Sin(row * 0.41 + side * 2);
            return 10 + (int)Math.Round(contour);
        }

        public static SoilFace Founding(int x, NestSoil soil)
        {
            var face = new SoilFace(soil);
            // The queen makes a slightly uneven shaft, then widens the chamber from inside.
            // Work in small neighbouring patches. The middle leads the shoulders.
            for (int band = 0; band < ChamberCentre + 9; band += 3)
            for (int u = -12; u <= 12; u++)
            {
                int i = band % 2 == 0 ? u : -u;
                int delay = i * i / 18;
                for (int j = 0; j < 3; j++)
                {
                    int y = band + j - delay;
                    if (y < 0 || y >= ChamberCentre || Math.Abs(i) > Shoulder(x, y, Math.Sign(i))) continue;
                    var sample = new Cell(x + i, y);
                    if (!soil.IsRoot(sample)) face.front.Enqueue(sample);
                }
            }
            foreach (int z in new[] { Slice, Slice + 1, Slice - 1 })
            {
                int width = z == Slice ? 34 : 24;
                int height = z == Slice ? 20 : 16;
                // Sweep adjacent strips outwards from the shaft on each side.
                for (int side = 1; side >= -1; side -= 2)
                for (int i = side == 1 ? 0 : 1; i <= width; i++)
                {
                    int h = (int)(height * Math.Sqrt(1 - (double)i * i / (width * width)));
                    for (int j = -h; j <= h; j++)
                    {
                        int y = ChamberCentre + (i % 2 == 0 ? j : -j);
                        int column = x + side * i;
                        if (z == Slice && y < ChamberCentre &&
                            i <= Shoulder(x, y, side)) continue;
                        var sample = new Cell(column, y, z);
                        if (soil.IsRoot(sample)) break;
                        face.front.Enqueue(sample);
                    }
                }
            }
            return face;
        }

        // Sweep a body-width corridor between two nearby positions. The same samples
        // govern both movement and excavation, including diagonal steps and corners.
        public static bool Passage(FoundingNest nest, Cell from, Cell to, int radius, SoilFace cut = null)
        {
            int dx = to.X - from.X, dy = to.Layer - from.Layer;
            int steps = Math.Max(Math.Abs(dx), Math.Abs(dy));
            var selected = cut == null ? null : new HashSet<Cell>();
            for (int i = 0; i <= steps; i++)
            {
                int x = from.X + (int)Math.Round((double)dx * i / Math.Max(1, steps));
                int y = from.Layer + (int)Math.Round((double)dy * i / Math.Max(1, steps));
                for (int u = -radius; u <= radius; u++)
                for (int v = -radius; v <= radius; v++)
                {
                    if (u * u + v * v > radius * radius) continue;
                    var p = new Cell(x + u, y + v, from.Z);
                    if (nest.IsOpen(p)) continue;
                    if (cut == null) return false;
                    if (selected.Add(p)) cut.front.Enqueue(p);
                }
            }
            return cut == null || cut.Clear;
        }

        // A coarse inclusion pulls free in one grip. Fine soil takes several scrapes.
        public int Grip(int free, float size)
        {
            int texture = Texture(Next);
            int grains = texture % 4 == 0 ? 8 + texture % 5 : 3 + texture % 4;
            return Math.Min(free, Math.Max(1, (int)(grains * size / Math.Sqrt(Resistance))));
        }

        public Cell Take() => front.Dequeue();

        // Reserve only the support immediately under the brood. The same
        // test works whether the digger or the nurse arrived first.
        public bool Undercuts(Cell floor, int halfLength)
        {
            foreach (var sample in front)
                if (sample.Z == floor.Z && Math.Abs(sample.X - floor.X) <= halfLength &&
                    sample.Layer > floor.Layer && sample.Layer <= floor.Layer + 2)
                    return true;
            return false;
        }
    }
}
