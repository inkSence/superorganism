using System;
using System.Collections.Generic;
using System.Numerics;

namespace Superorganism.Domain
{
    internal sealed class FoundingNest
    {
        public const int Width = 27, Layers = ChamberFloor + 4, Depth = 5;
        public const float CellSize = 0.25f, Ground = 0.012f;
        // Chamber centre at 11 cells, about 4.33 queen lengths (37 mm).
        private const int ChamberFloor = 12, ChamberRoof = ChamberFloor - 2;
        private readonly SoilFace[,,] soil = new SoilFace[Width, Layers, Depth];
        private readonly List<int> pile = new();
        public int PortionMass(int index) => pile[index];
        public SoilFace Section(int x, int layer, int z) => soil[x, layer, z];
        private readonly Queue<Cell> excavation = new();
        private Cell plug;
        private int loose;
        public int Entrance { get; private set; }
        private int extracted, deposited, fallen;
        public int Pile => pile.Count;
        public int Revision { get; private set; }
        public bool Sealed { get; private set; }
        public bool OpenedByWorker { get; private set; }
        public bool HasWork => excavation.Count > 0;
        public float X => (Entrance - Width / 2) * CellSize;
        public Vector3 Chamber => new(X, -ChamberFloor * CellSize + 0.03f, 0);
        public Vector3 Mouth => new(X, Ground, 0);
        public Vector3 Spoil => new(X - 0.46f, Ground, 0);

        public readonly struct Cell
        {
            public readonly int X, Layer, Z;
            public Cell(int x, int layer, int z) => (X, Layer, Z) = (x, layer, z);
        }

        public static Vector3 Centre(int x, int layer, int z) =>
            new((x - Width / 2) * CellSize, -(layer + 0.5f) * CellSize, (z - Depth / 2) * CellSize);

        public bool IsOpen(int x, int layer, int z) => soil[x, layer, z]?.Clear == true;

        public void ChooseSite(int x)
        {
            Entrance = x;
            plug = new Cell(x, 0, Depth / 2);
            for (int h = 0; h < ChamberFloor; h++) excavation.Enqueue(new Cell(x, h, Depth / 2));
            for (int h = ChamberRoof; h < ChamberFloor; h++)
            for (int offset = -1; offset <= 1; offset++)
            for (int z = 1; z <= 3; z++)
                if (offset != 0 || z != Depth / 2) excavation.Enqueue(new Cell(x + offset, h, z));
        }

        public Vector3 DigTarget
        {
            get
            {
                var cell = excavation.Peek();
                return Centre(cell.X, cell.Layer, cell.Z);
            }
        }

        public Vector3 WorkFace
        {
            get
            {
                Cell c = excavation.Peek();
                return new Vector3(X, -c.Layer * CellSize + Ground, 0);
            }
        }

        public bool Excavate()
        {
            if (!HasWork) return false;
            Cell c = excavation.Peek();
            var section = soil[c.X, c.Layer, c.Z] ??= new SoilFace(c, 0, 1, true);
            loose += Scrape(section, 3 + (c.Layer + section.Mass) % 3);
            if (!section.Clear) return false;
            excavation.Dequeue();
            return true;
        }

        private int Scrape(SoilFace section, int capacity)
        {
            int amount = section.Scrape(capacity);
            extracted += amount;
            if (amount > 0) Revision++;
            return amount;
        }

        public void Deposit()
        {
            if (loose == 0) return;
            pile.Add(loose);
            deposited += loose;
            loose = 0;
        }

        public void FetchPlugMaterial()
        {
            if (HasWork || Sealed || Pile == 0 || loose != 0) return;
            loose = pile[0];
            deposited -= loose;
            pile.RemoveAt(0);
        }

        public bool Seal()
        {
            if (HasWork || Sealed || loose == 0) return false;
            extracted -= loose;
            loose = 0;
            soil[plug.X, plug.Layer, plug.Z] = null;
            Revision++;
            Sealed = true;
            return true;
        }

        public bool ClearPlug()
        {
            if (!Sealed) return false;
            var section = soil[plug.X, plug.Layer, plug.Z] ??= new SoilFace(plug, 0, -1, true);
            loose += Scrape(section, 3);
            if (!section.Clear) return false;
            Sealed = false;
            OpenedByWorker = true;
            return true;
        }

        public int FoundingLoad => loose;
        private readonly Dictionary<Cell, Cell> workplaces = new();
        private int inTransit;
        private readonly List<(Vector3 Position, int Mass)> dropped = new();
        public IReadOnlyList<(Vector3 Position, int Mass)> Dropped => dropped;
        public int ExpansionCuts { get; private set; }
        public Cell Nursery => new(Entrance, ChamberFloor - 1, Depth / 2);
        public bool MaterialBalanced => extracted == deposited + loose + inTransit + fallen;

        public bool StartCut(Cell here, Cell face)
        {
            if (!OpenedByWorker || face.X < 1 || face.X >= Width - 1 ||
                face.Layer < 1 || face.Layer >= Layers - 1 || face.Z != Depth / 2 ||
                here.Z != face.Z || Math.Abs(here.X - face.X) + Math.Abs(here.Layer - face.Layer) != 1 ||
                !IsOpen(here.X, here.Layer, here.Z) || IsOpen(face.X, face.Layer, face.Z) ||
                workplaces.ContainsKey(here) || workplaces.ContainsValue(face)) return false;
            soil[face.X, face.Layer, face.Z] ??= new SoilFace(face, face.X - here.X, face.Layer - here.Layer, false);
            workplaces.Add(here, face);
            return true;
        }

        public bool CancelCut(Cell here, Cell face) =>
            workplaces.TryGetValue(here, out Cell target) && target.Equals(face) && workplaces.Remove(here);

        public int Bite(Cell here, Cell face, int capacity)
        {
            if (!workplaces.TryGetValue(here, out Cell target) || !target.Equals(face) || capacity <= 0)
                throw new InvalidOperationException("No reserved soil face");
            int amount = Scrape(Section(face.X, face.Layer, face.Z), capacity);
            inTransit += amount;
            return amount;
        }

        public void UnloadPortion(int mass)
        {
            if (mass <= 0 || mass > inTransit) throw new InvalidOperationException("Invalid soil load");
            inTransit -= mass;
            deposited += mass;
            pile.Add(mass);
            ExpansionCuts++;
        }

        public void DropPortion(Vector3 position, int mass)
        {
            if (mass <= 0 || mass > inTransit) throw new InvalidOperationException("Invalid soil load");
            inTransit -= mass;
            fallen += mass;
            dropped.Add((position, mass));
        }


        public Vector3 NextLeg(Vector3 from, Vector3 target)
        {
            if (from.Y < -0.002f && target.Y < -0.002f && from.Y > -ChamberRoof * CellSize && target.Y < -ChamberRoof * CellSize)
                return new Vector3(X, target.Y, 0);
            if ((from.Y < -0.002f) == (target.Y < -0.002f)) return target;
            // Keep the crossing within the vertical shaft.
            if (from.Y < -0.002f)
            {
                var shaft = new Vector3(X, from.Y, 0);
                if (Vector3.DistanceSquared(from, shaft) > 0.000001f) return shaft;
                return Mouth;
            }
            if (from.Y > 0.08f) return new Vector3(from.X, Ground, from.Z);
            return Vector3.DistanceSquared(from, Mouth) > 0.000001f
                ? Mouth : new Vector3(X, target.Y, 0);
        }
    }
}
