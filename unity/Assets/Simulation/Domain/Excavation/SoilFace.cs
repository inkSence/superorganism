using System;
using System.Collections.Generic;
using static Superorganism.Domain.FoundingNest;

namespace Superorganism.Domain
{
    // An ordered set of exposed samples, not a tile that must be removed as a unit.
    internal sealed class SoilFace
    {
        internal SoilFace Copy(NestSoil ground) => new(ground) { front = new(front), portion = new(portion), grip = grip?.Copy() };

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
        private Queue<Cell> portion = new();
        public IReadOnlyCollection<Cell> Unfinished => portion;
        private MandibleGrip grip;
        private Cell last;
        internal void Add(Cell cell) => front.Enqueue(cell);
        public bool Clear => front.Count == 0 && portion.Count == 0;
        public Cell Next => portion.Count > 0 ? portion.Peek() : front.Peek();
        private readonly NestSoil soil;
        public SoilFace(NestSoil soil) => this.soil = soil;
        public int Resistance => (int)Math.Round(soil.Material(Next.Centre).resistance);

        public static SoilFace Founding(FoundingShaft shaft, int x, NestSoil soil, int seed)
        {
            var face = new SoilFace(soil);
            shaft.Extend(face, soil);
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
                        int dy = j < 0 ? -roof - j - 1 : j;
                        int y = mid + dy;
                        double height = dy / (double)(Detail + (dy > 0 ? floor : roof));
                        double sweep = taper * Math.Sqrt(1 - height * height);
                        int left = (int)Math.Round(axis - (29 + 3 * Math.Cos(.21 * horizontal + phase + .13 * dy / Detail)) * sweep * Detail);
                        int right = (int)Math.Round(axis + (27 + 2 * Math.Sin(.28 * horizontal - phase + .21 * dy / Detail)) * sweep * Detail);

                        for (int flank = -1; flank <= 1; flank += 2)
                        {
                            for (int z = flank < 0 ? -1 : 0; z >= left && z <= right; z += flank)
                            {
                                var sample = new Cell(x + dx, y, z);
                                if (soil.IsRoot(sample)) break;
                                face.front.Enqueue(sample);
                            }
                        }
                    }
                }
            }
            face.Prepare(null);
            return face;
        }

        // Sweep a body-width corridor between two nearby positions. The same samples
        // govern both movement and excavation, including diagonal steps and corners.
        public static bool Passage(FoundingNest nest, Cell from, Cell to, int radius, SoilFace cut = null, bool walking = false)
        {
            if (radius > 0 && nest.PassageKnown(from, to, radius, walking)) return true;
            int dx = to.X - from.X, dy = to.Layer - from.Layer, dz = to.Z - from.Z;
            int steps = Math.Max(Math.Abs(dz), Math.Max(Math.Abs(dx), Math.Abs(dy)));
            // Keep the biological stride, but sample oblique paths at least
            // twice per nominal stride, even when crossing voxel corners.
            double length = Math.Sqrt((double)dx * dx + (double)dy * dy + (double)dz * dz);
            steps = Math.Max(steps, (int)Math.Ceiling(length * Spacing / nest.Rules.Geometry.ProbeSpacing));
            var selected = cut == null ? null : new HashSet<Cell>();
            for (int i = 0; i <= steps; i++)
            {
                int x = from.X + (int)Math.Round((double)dx * i / Math.Max(1, steps));
                int y = from.Layer + (int)Math.Round((double)dy * i / Math.Max(1, steps));
                int z = from.Z + (int)Math.Round((double)dz * i / Math.Max(1, steps));
                // A rounded horizontal footprint gives a turn the same
                // clearance in either direction, including oblique steps.
                // In the selective trials a worker tucks its legs in while
                // advancing and gains passing space through separate wall work.
                int extra = nest.Rules.Descent?.Selective == true ? Detail : 3 * Detail;
                int breadth = radius == 0 || walking ? radius : radius + extra;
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

        public bool Prepare(FoundingNest nest)
        {
            grip = new MandibleGrip(front);
            SeekContact(nest);
            return !Clear;
        }

        // Skip duplicates in the bell of the shaft. Revisit overhangs only
        // after their neighbours have become accessible.
        private void SeekContact(FoundingNest nest)
        {
            for (int i = front.Count; i > 0; i--)
            {
                var cell = front.Peek();
                if (!grip.Pending(cell)) { front.Dequeue(); continue; }
                if (grip.Exposed(cell, nest)) return;
                front.Enqueue(front.Dequeue());
            }
            if (portion.Count > 0) return;
            // Isolated inclusions behind roots stay in the ground.
            front.Clear();
            front.TrimExcess();
            grip = null;
        }

        public int SweepBudget(int free, float size)
        {
            double amount = soil.Material(Next.Centre).grains * size;
            return Math.Min(free, Math.Max(1, (int)Math.Round(PortionUnit * amount)));
        }

        public void BeginSweep(float reach)
        {
            grip.Begin(Next, reach);
            foreach (var cell in portion) grip.Resume(cell);
        }

        public void EndSweep(FoundingNest nest)
        {
            if (Clear) return;
            grip.End();
            SeekContact(nest);
        }

        public bool TryTake(FoundingNest nest, GripRange range, float relativeSize, bool first, out Cell sample)
        {
            if (portion.Count == 0)
            {
                Cell contact;
                if (first) contact = front.Peek();
                else if (grip.Adjacent() is Cell adjacent) contact = adjacent;
                else if (grip.NearbySurface(last) is Cell crumb) contact = crumb;
                else
                {
                    SeekContact(nest);
                    if (Clear || !grip.Near(Next)) { sample = default; return false; }
                    contact = Next;
                }
                grip.Close(contact, range.Diameter(soil.Material(contact.Centre).grains, relativeSize), portion);
            }
            last = sample = portion.Dequeue();
            return true;
        }

        // Reserve only the support immediately under the brood. The same
        // test works whether the digger or the nurse arrived first.
        public bool Undercuts(Cell floor, int halfLength)
        {
            foreach (var sample in portion)
                if (Below(sample)) return true;
            foreach (var sample in front)
                if ((grip == null || grip.Pending(sample)) && Below(sample)) return true;
            return false;
            bool Below(Cell sample) => Math.Abs(sample.Z - floor.Z) <= 4 * Detail && Math.Abs(sample.X - floor.X) <= halfLength &&
                sample.Layer > floor.Layer && sample.Layer <= floor.Layer + 2 * Detail;
        }
    }
}
