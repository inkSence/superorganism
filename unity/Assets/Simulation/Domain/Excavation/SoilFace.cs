using System;
using System.Collections.Generic;
using static Superorganism.Domain.FoundingNest;

namespace Superorganism.Domain
{
    // An ordered set of exposed samples, not a tile that must be removed as a unit.
    internal sealed class SoilFace
    {
        internal SoilFace Copy(NestSoil ground) => new(ground) { front = new(front), gripSpan = gripSpan };

        private Queue<Cell> front = new();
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
        public int Resistance => (int)Math.Round(soil.Material(Next.Centre).resistance);

        private static int Shoulder(int x, int row, int side)
        {
            double contour = Math.Sin(row * 0.21 / Detail + x / (double)Detail + side) + 0.65 * Math.Sin(row * 0.41 / Detail + side * 2);
            return (int)Math.Round((10 + contour) * Detail);
        }

        public static SoilFace Founding(int x, NestSoil soil, int seed)
        {
            var face = new SoilFace(soil);
            // The queen makes a slightly uneven shaft, then widens the chamber from inside.
            // Work in small neighbouring patches. The middle leads the shoulders.
            for (int band = 0; band < ChamberCentre + 9 * Detail; band += 3)
            for (int u = -12 * Detail; u <= 12 * Detail; u++)
            {
                int i = band % 2 == 0 ? u : -u;
                int delay = i * i / (18 * Detail);
                for (int j = 0; j < 3; j++)
                {
                    int y = band + j - delay;
                    if (y < 0 || y >= ChamberCentre || Math.Abs(i) > Shoulder(x, y, Math.Sign(i))) continue;
                    var sample = new Cell(x + i, y);
                    if (!soil.RootInStroke(sample))
                        for (int z = -Stroke / 2; z < Stroke / 2; z++) face.front.Enqueue(new Cell(x + i, y, z));
                }
            }
            // Work out from the shaft in short overlapping arcs. The two
            // flanks have independent reach, pitch and soil irregularities.
            var random = new Random(seed);
            double phase = random.NextDouble() * 2 * Math.PI;
            for (int side = 1; side >= -1; side -= 2)
            {
                double reach = random.Next(29, 38) * Detail;
                double pitch = random.NextDouble() * .24 - .12;
                for (int i = side == 1 ? 0 : 1; i < reach; i++)
                {
                    int dx = side * i;
                    double taper = Math.Sqrt(1 - Math.Pow(i / reach, 2.6));
                    double horizontal = dx / (double)Detail;
                    double axis = Math.Sin(horizontal * .16 + phase) * 3 * Detail;
                    int mid = ChamberCentre + (int)Math.Round(i * pitch + 1.5 * Detail * Math.Sin(horizontal * .19 + phase));
                    int roof = (int)Math.Round((18 + 2.5 * Math.Sin(.32 * horizontal + phase)) * taper * Detail);
                    int floor = (int)Math.Round((19 + 1.8 * Math.Cos(.23 * horizontal + phase)) * taper * Detail);
                    for (int j = -roof; j <= floor; j++)
                    {
                        int dy = i % 2 == 0 ? j : floor - roof - j;
                        int y = mid + dy;
                        double height = dy / (double)(Detail + (dy > 0 ? floor : roof));
                        double sweep = taper * Math.Sqrt(1 - height * height);
                        int left = (int)Math.Round(axis - (29 + 3 * Math.Cos(.21 * horizontal + phase + .13 * dy / Detail)) * sweep * Detail);
                        int right = (int)Math.Round(axis + (27 + 2 * Math.Sin(.28 * horizontal - phase + .21 * dy / Detail)) * sweep * Detail);
                        bool shaft = y < ChamberCentre && i <= Shoulder(x, y, side);
                        for (int flank = -1; flank <= 1; flank += 2)
                        {
                            int z = flank < 0 ? -1 : 0;
                            if (shaft) z = flank < 0 ? -Stroke / 2 - 1 : Stroke / 2;
                            for (; z >= left && z <= right; z += flank)
                            {
                                var sample = new Cell(x + dx, y, z);
                                if (soil.IsRoot(sample)) break;
                                face.front.Enqueue(sample);
                            }
                        }
                    }
                }
            }
            face.GroupGrips(8 * Detail);
            return face;
        }

        // Sweep a body-width corridor between two nearby positions. The same samples
        // govern both movement and excavation, including diagonal steps and corners.
        public static bool Passage(FoundingNest nest, Cell from, Cell to, int radius, SoilFace cut = null, bool walking = false)
        {
            if (radius > 0 && nest.PassageKnown(from, to, radius, walking)) return true;
            int dx = to.X - from.X, dy = to.Layer - from.Layer, dz = to.Z - from.Z;
            int steps = Math.Max(Math.Abs(dz), Math.Max(Math.Abs(dx), Math.Abs(dy)));
            var selected = cut == null ? null : new HashSet<Cell>();
            for (int i = 0; i <= steps; i++)
            {
                int x = from.X + (int)Math.Round((double)dx * i / Math.Max(1, steps));
                int y = from.Layer + (int)Math.Round((double)dy * i / Math.Max(1, steps));
                int z = from.Z + (int)Math.Round((double)dz * i / Math.Max(1, steps));
                // A rounded horizontal footprint gives a turn the same
                // clearance in either direction, including oblique steps.
                int breadth = radius == 0 || walking ? radius : radius + 3 * Detail;
                for (int v = -radius; v <= radius; v++)
                for (int u = -breadth; u <= breadth; u++)
                {
                    int square = breadth * breadth - u * u - v * v;
                    if (square < 0) continue;
                    int width = 2 * (int)Math.Sqrt(square) + 1;
                    var first = new Cell(x + u, y + v, z - width / 2);
                    if (nest.IsOpen(first, width)) continue;
                    if (cut == null) return false;
                    for (int j = 0; j < width; j++)
                    {
                        var p = new Cell(first.X, first.Layer, first.Z + j);
                        if (!nest.IsOpen(p) && selected.Add(p)) cut.front.Enqueue(p);
                    }
                }
            }
            if (cut != null && !cut.Clear) return false;
            if (radius > 0) nest.RememberPassage(from, to, radius, walking);
            return true;
        }

        // Visit nearby exposed samples together. Preserve encounter order between
        // patches and within each patch, even for negative world coordinates.
        private int gripSpan;
        public void GroupGrips(int span)
        {
            gripSpan = span;
            var patches = new Dictionary<Cell, List<Cell>>();
            var order = new List<List<Cell>>();
            int Index(int position) => (int)Math.Floor(position / (double)span);
            foreach (var p in front)
            {
                var key = new Cell(Index(p.X), Index(p.Layer), Index(p.Z));
                if (!patches.TryGetValue(key, out var patch))
                {
                    patches.Add(key, patch = new List<Cell>());
                    order.Add(patch);
                }
                patch.Add(p);
            }
            front.Clear();
            foreach (var patch in order)
                foreach (var p in patch) front.Enqueue(p);
        }

        public bool WithinGrip(Cell start) => Math.Abs(Next.X - start.X) < gripSpan &&
            Math.Abs(Next.Layer - start.Layer) < gripSpan && Math.Abs(Next.Z - start.Z) < gripSpan;

        // A coarse inclusion pulls free in one grip. Fine soil takes several scrapes.
        public int Grip(int free, float size)
        {
            double amount = soil.Material(Next.Centre).grains * size;
            return Math.Min(free, Math.Max(1, (int)Math.Round(PortionUnit * amount)));
        }

        public Cell Take()
        {
            var sample = front.Dequeue();
            if (front.Count == 0) front.TrimExcess();
            return sample;
        }

        // Reserve only the support immediately under the brood. The same
        // test works whether the digger or the nurse arrived first.
        public bool Undercuts(Cell floor, int halfLength)
        {
            foreach (var sample in front)
                if (Math.Abs(sample.Z - floor.Z) <= 4 * Detail && Math.Abs(sample.X - floor.X) <= halfLength &&
                    sample.Layer > floor.Layer && sample.Layer <= floor.Layer + 2 * Detail)
                    return true;
            return false;
        }
    }
}
