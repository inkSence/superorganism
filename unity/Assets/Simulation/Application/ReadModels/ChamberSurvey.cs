using System.Collections.Generic;
using Superorganism.Domain;
using static Superorganism.Domain.FoundingNest;

namespace Superorganism.Application
{
    // Observation only. Connect broad interiors on a sparse 3D grid and exclude
    // the founding cavity. Narrow passages separate neighbouring interiors.
    public static class ChamberSurvey
    {
        public static int Count(LiveColonySession colony)
        {
            if (colony.ExpansionCuts == 0) return 0;
            const int stride = 4 * Detail;
            int origin = FoundingNest.GalleryCell(colony.Chamber).X;
            var wide = new HashSet<Cell>();
            foreach (var (x, y, first, last) in colony.AirRuns())
            {
                if ((x - origin) % stride != 0 || y % stride != 0) continue;
                for (int z = (first + stride - 1) & -stride; z <= last; z += stride)
                {
                    var p = new Cell(x, y, z);
                    if (Clearance(colony, p, 9 * Detail)) wide.Add(p);
                }
            }

            var pending = new Stack<Cell>();
            int count = 0;
            foreach (var start in new List<Cell>(wide))
            {
                if (!wide.Remove(start)) continue;
                pending.Push(start);
                bool main = false, chamber = false;
                while (pending.Count > 0)
                {
                    var p = pending.Pop();
                    main |= p.X == origin && p.Z == 0 && p.Layer == ChamberCentre;
                    chamber |= !chamber && Clearance(colony, p, 12 * Detail);
                    Visit(new Cell(p.X + stride, p.Layer, p.Z));
                    Visit(new Cell(p.X - stride, p.Layer, p.Z));
                    Visit(new Cell(p.X, p.Layer + stride, p.Z));
                    Visit(new Cell(p.X, p.Layer - stride, p.Z));
                    Visit(new Cell(p.X, p.Layer, p.Z + stride));
                    Visit(new Cell(p.X, p.Layer, p.Z - stride));
                }
                if (!main && chamber) count++;
            }
            return count;

            void Visit(Cell cell)
            {
                if (wide.Remove(cell)) pending.Push(cell);
            }
        }

        internal static bool Clearance(LiveColonySession colony, Cell p, int radius)
        {
            for (int i = radius; i > 0; i--)
                if (!colony.IsAir(p.X, p.Layer + i, p.Z) || !colony.IsAir(p.X, p.Layer - i, p.Z) ||
                    !colony.IsAir(p.X + i, p.Layer, p.Z) || !colony.IsAir(p.X - i, p.Layer, p.Z) ||
                    !colony.IsAir(p.X, p.Layer, p.Z + i) || !colony.IsAir(p.X, p.Layer, p.Z - i)) return false;
            return true;
        }
    }
}
