using System;
using System.Collections.Generic;
using static Superorganism.Domain.FoundingNest;

namespace Superorganism.Domain
{
    internal readonly struct GripRange
    {
        public readonly double Small, Large;
        public GripRange(double small, double large)
        {
            if (!(small > 0 && large >= small)) throw new ArgumentOutOfRangeException(nameof(small));
            (Small, Large) = (small, large);
        }

        public double Diameter(double yield, float size) =>
            (Small + (Large - Small) * Math.Clamp((yield - 1) / 7, 0, 1)) * size;
    }

    // Temporary membership map of a single work face. A bite grows through
    // face neighbours only, from exposed soil inward, never across an air gap.
    internal sealed class MandibleGrip
    {
        private readonly int x0, y0, z0, width, plane;
        private readonly byte[] state;
        private readonly Queue<Cell> wave = new();
        private readonly Queue<Cell> edge = new();
        private Cell origin;
        private double sweepSquared;

        public void Begin(Cell start, float sweep)
        {
            origin = start;
            sweepSquared = sweep * sweep / (Spacing * Spacing);
        }

        public bool Near(Cell p)
        {
            int x = p.X - origin.X, y = p.Layer - origin.Layer, z = p.Z - origin.Z;
            return x * x + y * y + z * z <= sweepSquared;
        }

        public Cell? Adjacent()
        {
            while (edge.Count > 0)
            {
                var cell = edge.Dequeue();
                if (Pending(cell)) return cell;
            }
            return null;
        }

        // When the connected portion runs out, feel along the same wall
        // for exposed crumbs within the current sweep before repositioning.
        public Cell? NearbySurface(Cell last)
        {
            int span = 2 * Detail;
            for (int dy = -span; dy <= span; dy++)
            {
                int row = last.Layer + dy;
                if (row <= y0 || row - y0 >= state.Length / plane - 1) continue;
                for (int dx = -span; dx <= span; dx++)
                {
                    int x = last.X + dx;
                    if (x <= x0 || x - x0 >= plane / width - 1) continue;
                    int first = Math.Max(last.Z - span, z0 + 1);
                    int end = Math.Min(last.Z + span, z0 + width - 2);
                    int k = Index(new Cell(x, row, first));
                    for (int z = first; z <= end; z++, k++)
                    {
                        if (state[k] != 1) continue;
                        var p = new Cell(x, row, z);
                        if (Near(p) && Exposed(p, null)) return p;
                    }
                }
            }
            return null;
        }

        public void End() => edge.Clear();

        public void Resume(Cell p)
        {
            edge.Enqueue(new Cell(p.X - 1, p.Layer, p.Z));
            edge.Enqueue(new Cell(p.X + 1, p.Layer, p.Z));
            edge.Enqueue(new Cell(p.X, p.Layer - 1, p.Z));
            edge.Enqueue(new Cell(p.X, p.Layer + 1, p.Z));
            edge.Enqueue(new Cell(p.X, p.Layer, p.Z - 1));
            edge.Enqueue(new Cell(p.X, p.Layer, p.Z + 1));
        }

        private int Index(Cell p) => (p.Layer - y0) * plane + (p.X - x0) * width + p.Z - z0;

        public MandibleGrip(Queue<Cell> candidates)
        {
            int x1, y1, z1;
            x0 = y0 = z0 = int.MaxValue;
            x1 = y1 = z1 = int.MinValue;
            foreach (var p in candidates)
            {
                x0 = Math.Min(x0, p.X - 1); x1 = Math.Max(x1, p.X + 1);
                y0 = Math.Min(y0, p.Layer - 1); y1 = Math.Max(y1, p.Layer + 1);
                z0 = Math.Min(z0, p.Z - 1); z1 = Math.Max(z1, p.Z + 1);
            }
            width = z1 - z0 + 1;
            plane = width * (x1 - x0 + 1);
            state = new byte[plane * (y1 - y0 + 1)];
            foreach (var p in candidates) state[Index(p)] = 1;
        }

        public MandibleGrip Copy() => new(this);
        private MandibleGrip(MandibleGrip other)
        {
            (x0, y0, z0, width, plane) = (other.x0, other.y0, other.z0, other.width, other.plane);
            state = (byte[])other.state.Clone();
        }

        public bool Pending(Cell p) => state[Index(p)] == 1;

        public bool Exposed(Cell p, FoundingNest nest)
        {
            int k = Index(p);
            if (p.Layer == 0 || state[k - plane] == 2 || state[k + plane] == 2 ||
                state[k - width] == 2 || state[k + width] == 2 || state[k - 1] == 2 || state[k + 1] == 2) return true;
            return nest != null && (nest.IsOpen(new Cell(p.X - 1, p.Layer, p.Z)) ||
                nest.IsOpen(new Cell(p.X + 1, p.Layer, p.Z)) || nest.IsOpen(new Cell(p.X, p.Layer - 1, p.Z)) ||
                nest.IsOpen(new Cell(p.X, p.Layer + 1, p.Z)) || nest.IsOpen(new Cell(p.X, p.Layer, p.Z - 1)) ||
                nest.IsOpen(new Cell(p.X, p.Layer, p.Z + 1)));
        }

        public void Close(Cell contact, double diameterMm, Queue<Cell> portion)
        {
            double radius = diameterMm * WorldScale.Millimetre / (2 * Spacing);
            double square = radius * radius;
            state[Index(contact)] = 2;
            wave.Enqueue(contact);
            while (wave.Count > 0)
            {
                var p = wave.Dequeue();
                portion.Enqueue(p);
                TryAdd(new Cell(p.X - 1, p.Layer, p.Z));
                TryAdd(new Cell(p.X + 1, p.Layer, p.Z));
                TryAdd(new Cell(p.X, p.Layer - 1, p.Z));
                TryAdd(new Cell(p.X, p.Layer + 1, p.Z));
                TryAdd(new Cell(p.X, p.Layer, p.Z - 1));
                TryAdd(new Cell(p.X, p.Layer, p.Z + 1));
            }

            void TryAdd(Cell q)
            {
                int k = Index(q);
                if (state[k] != 1) return;
                int x = q.X - contact.X, y = q.Layer - contact.Layer, z = q.Z - contact.Z;
                if (x * x + y * y + z * z > square)
                {
                    x = q.X - origin.X;
                    y = q.Layer - origin.Layer;
                    z = q.Z - origin.Z;
                    if (x * x + y * y + z * z <= sweepSquared) edge.Enqueue(q);
                    return;
                }
                state[k] = 2;
                wave.Enqueue(q);
            }
        }
    }
}
