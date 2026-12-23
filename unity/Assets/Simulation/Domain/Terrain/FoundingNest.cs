using System;
using System.Collections.Generic;
using System.Numerics;

namespace Superorganism.Domain
{
    internal sealed class FoundingNest
    {
        internal FoundingNest Copy(SurfaceHabitat surface, IReadOnlyList<Brood> young,
            Dictionary<SoilFace, SoilFace> faces)
        {
            var copy = (FoundingNest)MemberwiseClone();
            copy.Soil = Soil.Copy(surface);
            copy.brood = young;
            copy.air = air.Copy();
            copy.boundary = boundary.Copy();
            copy.Changed = null;
            copy.clearPaths = new();
            copy.pile = new(pile);
            copy.dropped = new(dropped);
            copy.plug = new(new Stack<Cell>(plug));
            copy.excavation = excavation?.Copy(copy.Soil);
            copy.freshSoil = new(freshSoil);
            copy.tracks = new();
            foreach (var item in tracks) copy.tracks.Add(item.Key, new(item.Value));
            copy.workplaces = new();
            foreach (var item in workplaces)
            {
                var face = item.Value.Soil.Copy(copy.Soil);
                faces.Add(item.Value.Soil, face);
                copy.workplaces.Add(item.Key, (item.Value.Centre, item.Value.Reach, face));
            }
            return copy;
        }

        // Existing biological distances are expressed in sixths of a millimetre.
        // Lengths scale linearly, pellet volumes with the cube of refinement.
#if SOIL_DETAIL_4
        public const int Detail = 4;
#else
        public const int Detail = 2;
#endif
        public const int Width = 540 * Detail + 1, Layers = 1440 * Detail, Slice = 0;
        public const int Stroke = 20 * Detail, PortionUnit = Stroke * Detail * Detail;
        public const float Spacing = 0.0125f / Detail, SliceDepth = 0.25f, Ground = 0.012f;
        public const int ChamberCentre = 220 * Detail;
        public NestSoil Soil { get; private set; }
        private IReadOnlyList<Brood> brood;
        public ExcavationRules Rules { get; private set; }
        public void SetExcavationRules(ExcavationRules rules) => Rules = rules ?? throw new ArgumentNullException(nameof(rules));

        public FoundingNest(SurfaceHabitat habitat, IReadOnlyList<Brood> brood, ExcavationRules rules)
        {
            Soil = new NestSoil(habitat);
            SetExcavationRules(rules);
            this.brood = brood;
        }
        public float ExcavatedDepth { get; private set; }
        public bool HasSite => excavation != null;
        public int RootContacts { get; private set; }
        public int RootTurns { get; private set; }
        public int RememberedTurns { get; private set; }
        public void RecordRememberedTurn() => RememberedTurns++;
        public void RecordDeflection() => RootTurns++;
        public Vector3 RootContact { get; private set; }
        public int RootGrips { get; private set; }
        private const int Neck = ChamberCentre - 26 * Detail;
        public const float ShaftBottom = -(Neck + 9 * Detail) * Spacing;
        private SoilVolume air = new();
        private SoilBoundary boundary = new();
        public IEnumerable<KeyValuePair<Cell, byte>> Scored => boundary.Contacts;
        public long LooseUnits => boundary.LooseUnits;

        public IEnumerable<(int x, int row, int first, int last)> AirRuns(int top = 0, int bottom = Layers - 1) =>
            air.Runs(top, bottom);
        private int FirstAir(int row, int z) => Bound(row, z, -1);
        private int LastAir(int row, int z) => Bound(row, z, 1);
        private int Bound(int row, int z, int sign)
        {
            int x = Entrance;
            while (IsOpen(new Cell(x, row, z))) x += sign;
            return x - sign;
        }

        internal event Action<TerrainChange> Changed;
        private TerrainRegion? changedRegion;

        private void ChangeSample(Cell p, bool open)
        {
            air.Set(p, open);
            changedRegion = changedRegion?.Include(p) ?? new TerrainRegion(p);
        }

        private void CompleteChange()
        {
            if (!changedRegion.HasValue) return;
            var change = new TerrainChange(++Revision, changedRegion.Value);
            changedRegion = null;
            Changed?.Invoke(change);
        }

        private void Remove(Cell p)
        {
            if (Soil.IsRoot(p)) throw new InvalidOperationException("Root is not soil");
            ChangeSample(p, true);
            boundary.Collect(p);
            ExcavatedDepth = Math.Max(ExcavatedDepth, (p.Layer + 1) * Spacing);
            extracted++;
            RemovedSamples++;
        }

        private List<int> pile = new();
        public int PortionMass(int index) => pile[index];
        private SoilFace excavation;
        private FoundingShaft shaft;
        private Stack<Cell> plug = new();
        private int loose, capacity;
        public int Entrance { get; private set; } = Width / 2;
        private int extracted, deposited, fallen;
        public int OpenSamples => extracted;
        public int RemovedSamples { get; private set; }
        public int Pile => pile.Count;
        public int Revision { get; private set; }
        public bool Sealed { get; private set; }
        public bool OpenedByWorker { get; private set; }
        public bool HasWork => excavation != null && !excavation.Clear;
        public float X => (Entrance - Width / 2) * Spacing;
        public Vector3 Chamber => new(X, -3f + 0.03f, 0);
        public Vector3 Mouth => new(X, Ground, 0);
        public Vector3 Spoil => new(X - 0.46f, Ground, 0);

        public readonly struct Cell : IEquatable<Cell>
        {
            public readonly int X, Layer, Z;
            public Cell(int x, int layer, int z = Slice) => (X, Layer, Z) = (x, layer, z);
            public Vector3 Centre => new((X - Width / 2) * Spacing, -(Layer + 0.5f) * Spacing, Z * Spacing);
            public bool Equals(Cell other) => X == other.X && Layer == other.Layer && Z == other.Z;
            public override bool Equals(object obj) => obj is Cell other && Equals(other);
            public override int GetHashCode() => HashCode.Combine(X, Layer, Z);
        }

        // Once the entrance has reopened, excavation can only add air.
        // Never cache a blocked path, or a founding path the plug could close.
        private HashSet<(Cell, Cell, int, bool)> clearPaths = new();
        internal bool PassageKnown(Cell a, Cell b, int radius, bool walking) =>
            clearPaths.Contains((a, b, radius, walking));
        internal void RememberPassage(Cell a, Cell b, int radius, bool walking)
        {
            if (!OpenedByWorker) return;
            if (clearPaths.Count >= 8192) clearPaths.Clear();
            clearPaths.Add((a, b, radius, walking));
        }

        public bool IsOpen(Cell p, int count = 1) => air.Contains(p, count);

        // A negative clearance means the first sample ahead is already solid.
        public int Clearance(Cell centre, int direction)
        {
            int free = 0;
            while (free < 26 * Detail && IsOpen(new Cell(centre.X, centre.Layer + direction * free, centre.Z))) free++;
            return free - 1;
        }

        // A cocoon needs a contiguous shelf across its whole length. A single
        // open centre sample can hide a projecting wall at either end.
        public bool FindShelf(Cell here, float length, out Cell shelf)
        {
            // The walk samples every fourth column. Feel for support between
            // waypoints and up to half a body length on either side.
            for (int dx = 0; dx <= 8 * Detail; dx++)
            {
                if (FitsAt(new Cell(here.X + dx, here.Layer, here.Z), length, out shelf) ||
                    (dx > 0 && FitsAt(new Cell(here.X - dx, here.Layer, here.Z), length, out shelf)))
                    return true;
            }
            shelf = default;
            return false;
        }

        internal static Cell GalleryCell(Vector3 p) => new(Width / 2 + (int)Math.Round(p.X / Spacing),
            (int)Math.Floor(-p.Y / Spacing), (int)Math.Round(p.Z / Spacing));

        // A lateral step enters the adjacent depth slice at the same x and y.
        public bool HasFlank(Vector3 position, int side, float size)
        {
            var here = GalleryCell(position);
            var there = new Cell(here.X, here.Layer, side * (int)Math.Round(.19f / Spacing));
            int radius = (int)Math.Ceiling(.058f * size / Spacing);
            return SoilFace.Passage(this, here, there, radius);
        }

        public bool WithinReach(Vector3 origin, Vector3 contact) =>
            Vector3.DistanceSquared(origin, contact) <= .0225f &&
            SoilFace.Passage(this, GalleryCell(origin), GalleryCell(contact), 0);

        public Vector3 Landing(Vector3 position, float length, out bool crosswise) =>
            Landing(position, length, out crosswise, out _);

        public Vector3 Landing(Vector3 position, float length, out bool crosswise, out bool upright)
        {
            var here = GalleryCell(position);
            upright = false;
            crosswise = !FitsAt(here, length, out var shelf) || shelf.Layer <= here.Layer;
            if (!crosswise) return shelf.Centre;

            // A narrow descending passage may fit the cocoon only lengthwise.
            // Test the initial orientation before letting it fall onto a shoulder.
            int radius = (int)Math.Ceiling(.205f * length / Spacing);
            // Slide by at most one body radius at a bend. Every candidate
            // must be connected to the release point through open soil.
            for (int distance = 0; distance <= radius; distance++)
            for (int dx = -distance; dx <= distance; dx++)
            for (int dz = -distance; dz <= distance; dz++)
            {
                if (Math.Max(Math.Abs(dx), Math.Abs(dz)) != distance ||
                    dx * dx + dz * dz > radius * radius) continue;
                var centre = new Cell(here.X + dx, here.Layer, here.Z + dz);
                if (distance > 0 && !SoilFace.Passage(this, here, centre, 0)) continue;
                if (FitsDropped(centre, radius, length, false))
                    return Settle(centre, radius, length, false);
                if (FitsDropped(centre, radius, length, true))
                {
                    upright = true;
                    crosswise = false;
                    return Settle(centre, radius, length, true);
                }
            }
            // In a steep bend the upper end may remain in the previous step.
            for (int rise = 1; rise <= radius; rise++)
            {
                var centre = new Cell(here.X, here.Layer - rise, here.Z);
                if (!FitsDropped(centre, radius, length, true)) continue;
                upright = true;
                crosswise = false;
                return Settle(centre, radius, length, true);
            }
            return Settle(here, radius, length, false);
        }

        public Vector3 SettleDropped(Vector3 bottom, float length, bool upright = false)
        {
            var floor = GalleryCell(bottom);
            int radius = (int)Math.Ceiling(.205f * length / Spacing);
            int offset = upright ? (int)(length / (2 * Spacing)) : radius;
            return Settle(new Cell(floor.X, floor.Layer - offset, floor.Z), radius, length, upright);
        }

        private Vector3 Settle(Cell here, int radius, float length, bool upright)
        {
            int layer = here.Layer;
            while (FitsDropped(new Cell(here.X, layer + 1, here.Z), radius, length, upright)) layer++;
            int offset = upright ? (int)(length / (2 * Spacing)) : radius;
            return new Cell(here.X, layer + offset, here.Z).Centre;
        }

        private bool FitsDropped(Cell centre, int radius, float length, bool upright)
        {
            double half = length / (2 * Spacing);
            for (int dx = -radius; dx <= radius; dx++)
            for (int dy = -radius; dy <= radius; dy++)
            {
                double square = 1 - (dx * dx + dy * dy) / (double)(radius * radius);
                if (square < 0) continue;
                int extent = (int)(half * Math.Sqrt(square));
                if (upright)
                {
                    for (int h = -extent; h <= extent; h++)
                        if (!IsOpen(new Cell(centre.X + dx, centre.Layer + h, centre.Z + dy))) return false;
                }
                else if (!IsOpen(new Cell(centre.X + dx, centre.Layer + dy, centre.Z - extent), 2 * extent + 1))
                    return false;
            }
            return true;
        }

        private bool FitsAt(Cell here, float length, out Cell shelf)
        {
            int half = (int)Math.Ceiling(length / (2 * Spacing));
            int height = (int)Math.Ceiling(.44f * length / Spacing);
            int floor = Clearance(here, 1);
            int roof = Clearance(here, -1);
            for (int dx = 1; dx <= half; dx++)
            {
                var left = new Cell(here.X - dx, here.Layer, here.Z);
                var right = new Cell(here.X + dx, here.Layer, here.Z);
                floor = Math.Min(floor, Math.Min(Clearance(left, 1), Clearance(right, 1)));
                roof = Math.Min(roof, Math.Min(Clearance(left, -1), Clearance(right, -1)));
                if (floor < 0 || roof < 0) break;
            }
            shelf = new Cell(here.X, here.Layer + floor, here.Z);
            if (floor < 0 || roof < 0 || floor + roof < height) return false;
            foreach (var work in workplaces.Values)
                if (work.Soil.Undercuts(shelf, half)) return false;
            // Uneven ground is fine, but a single high point near one end
            // would leave the cocoon balanced over a void.
            // Clearance is capped by the antenna range. Reaching that
            // range says nothing about whether a solid floor exists there.
            bool Supported(int x) => !IsOpen(new Cell(x, here.Layer + floor + 1, here.Z)) ||
                !IsOpen(new Cell(x, here.Layer + floor + 2, here.Z));
            bool supportedLeft = false, supportedRight = false;
            for (int dx = 1; dx <= half * 2 / 3; dx++)
            {
                supportedLeft |= Supported(here.X - dx);
                supportedRight |= Supported(here.X + dx);
                if (supportedLeft && supportedRight) return true;
            }
            return false;
        }

        public void ChooseSite(int x, int seed = 0)
        {
            Entrance = x;
            shaft = new FoundingShaft(x, seed);
            excavation = SoilFace.Founding(shaft, x, Soil, seed);
        }

        public Vector3 DigTarget => excavation.Next.Centre;
        public Vector3 WorkFace
        {
            get
            {
                var target = DigTarget;
                // Keep the jaws near the advancing wall, with the abdomen in the void.
                if (excavation.Next.Layer < Neck + 3 * Detail)
                    return shaft.Axis(Math.Min(Ground, target.Y + 0.28f));
                return new Vector3(X + Math.Sign(target.X - X) * Math.Max(0, Math.Abs(target.X - X) - .27f),
                    -ChamberCentre * Spacing, 0);
            }
        }

        public bool Excavate()
        {
            if (!HasWork) return false;
            if (loose == 0) capacity = PortionUnit * (255 + (extracted / PortionUnit * 37 + Entrance / Detail * 23) % 115);
            loose += Scrape(excavation, Math.Min(capacity - loose, excavation.SweepBudget(20 * PortionUnit, 1.65f)), Rules.Geometry.QueenGrip, 1);
            return loose == capacity || !HasWork;
        }

        private int Scrape(SoilFace section, int limit, GripRange range, float size)
        {
            int amount = 0;
            // One simulated sweep integrates multiple small contacts. Stop
            // when the next contact requires the animal to reposition.
            float sweep = section == excavation ? Rules.Geometry.QueenSweep : Rules.Geometry.WorkerSweep;
            float reach = sweep * WorldScale.Millimetre * size;
            section.BeginSweep(reach);
            while (amount < limit && section.TryTake(this, range, size, amount == 0, out var sample))
            {
                Remove(sample);
                amount++;
            }

            // The edge of the final bite is fractured before the next
            // closing stroke collects it. Preserve this material on interruption.
            foreach (var p in section.Unfinished)
                Score(p, 96);
            section.EndSweep(this);
            if (amount > 0) CompleteChange();
            return amount;
        }

        private void Score(Cell p, byte amount)
        {
            if (IsOpen(p) || Soil.IsRoot(p)) throw new InvalidOperationException("No soil at contact");
            boundary.Score(p, amount);
            changedRegion = changedRegion?.Include(p) ?? new TerrainRegion(p);
        }

        public void Loosen(Cell here, SoilFace section)
        {
            if (!workplaces.TryGetValue(here, out var current) || current.Soil != section || section.Clear)
                throw new InvalidOperationException("No reserved contact");
            Score(section.Next, (byte)(180 / Math.Max(1, section.Resistance)));
            CompleteChange();
        }

        public void Deposit()
        {
            if (loose == 0) return;
            pile.Add(loose);
            deposited += loose;
            loose = 0;
        }

        public void DropFoundingLoad(Vector3 position)
        {
            if (loose == 0) return;
            fallen += loose;
            dropped.Add((position, loose));
            loose = 0;
        }

        public void FetchPlugMaterial()
        {
            if (HasWork || Sealed || Pile == 0 || loose != 0) return;
            foreach (var run in AirRuns(Neck, Neck + 3 * Detail - 1))
            for (int z = run.first; z <= run.last; z++)
                plug.Push(new Cell(run.x, run.row, z));
            loose = plug.Count;
            deposited -= loose;
            int needed = loose;
            for (int i = 0; needed > 0; i++)
            {
                int taken = Math.Min(needed, pile[i]);
                pile[i] -= taken;
                needed -= taken;
            }
        }

        public Vector3 SealPosition => new(X, -(Neck + 3 * Detail) * Spacing - 0.28f, 0);
        public Vector3 OpeningPosition => new(X, -(Neck + 3 * Detail) * Spacing - 0.16f, 0);

        public bool Seal()
        {
            if (HasWork || Sealed || loose == 0) return false;
            foreach (Cell p in plug) ChangeSample(p, false);
            extracted -= loose;
            loose = 0;
            CompleteChange();
            Sealed = true;
            return true;
        }

        public bool ClearPlug()
        {
            if (!Sealed) return false;
            for (int i = 0; i < 4 * PortionUnit && plug.Count > 0; i++)
            {
                Remove(plug.Pop());
                loose++;
            }
            CompleteChange();
            if (plug.Count > 0) return false;
            Sealed = false;
            OpenedByWorker = true;
            return true;
        }

        public int FoundingLoad => loose;
        private Dictionary<Cell, (Vector3 Centre, float Reach, SoilFace Soil)> workplaces = new();
        private int inTransit;
        private List<(Vector3 Position, int Mass)> dropped = new();
        public IReadOnlyList<(Vector3 Position, int Mass)> Dropped => dropped;
        public double DiggingEnergy { get; private set; }
        public double LoadedDistance { get; private set; }
        public int WallSamples { get; private set; }
        public int WidenedSamples { get; private set; }
        public int TrafficYields { get; private set; }
        internal void RecordYield() => TrafficYields++;
        internal void RecordHaul(float distance) => LoadedDistance += distance;
        internal void RecordEffort(double energy, int flankSamples, int wallSamples)
        {
            DiggingEnergy += energy;
            WidenedSamples += flankSamples;
            WallSamples += wallSamples;
        }

        public int Departures { get; private set; }
        public int Recalls { get; private set; }
        public int Arrivals { get; private set; }
        public int Retries { get; private set; }
        public int EmptyTrips { get; private set; }
        public int RecallLoads { get; private set; }
        public int RetryLoads { get; private set; }
        internal void Depart(bool recalled)
        {
            Departures++;
            if (recalled) Recalls++;
        }
        internal void Revisit() => Arrivals++;
        internal void Retry() => Retries++;
        internal void FinishTrip(bool loaded, bool revisited, bool retried)
        {
            if (!loaded) EmptyTrips++;
            else
            {
                if (revisited) RecallLoads++;
                if (retried) RetryLoads++;
            }
        }

        public int ExpansionCuts { get; private set; }
        // Adjacent footholds worn into a route. A partly cleared step is a
        // local notch, never permission to enter without checking clearance.
        private Dictionary<Cell, List<Cell>> tracks = new();
        // A fresh edge can only be sensed at its adjacent foothold. Permanent
        // tracks remain navigable after the transient disturbance has faded.
        private Dictionary<Cell, (Cell Target, int Tick)> freshSoil = new();
        public void MarkDisturbance(Cell here, Cell target, int tick) => freshSoil[here] = (target, tick);
        public double Disturbance(Cell here, int tick, out Cell target)
        {
            target = default;
            if (!freshSoil.TryGetValue(here, out var edge)) return 0;
            target = edge.Target;
            return Rules.Attraction(tick - edge.Tick);
        }

        // Sample perpendicular to the horizontal travel direction, in soil units.
        internal int SideSpace(Cell here, int dx, int dz, int side, int limit = 25 * Detail)
        {
            double scale = side / Math.Sqrt(dx * dx + dz * dz);
            for (int i = 1; i <= limit; i++)
                if (!IsOpen(new Cell(here.X - (int)Math.Round(dz * i * scale),
                    here.Layer, here.Z + (int)Math.Round(dx * i * scale)))) return i - 1;
            return limit;
        }

        public void Trace(Cell here, Cell next)
        {
            if (!tracks.TryGetValue(here, out var choices)) tracks.Add(here, choices = new());
            if (!choices.Contains(next)) choices.Add(next);
        }
        public int Options(Cell here) => tracks.TryGetValue(here, out var paths) ? paths.Count : 0;
        public Cell Follow(Cell here, int choice) => tracks[here][choice % tracks[here].Count];

        public Cell Nursery => new(Entrance, ChamberCentre + 6 * Detail);
        public bool MaterialBalanced => boundary.Balanced(RemovedSamples) && extracted == deposited + loose + inTransit + fallen;

        public bool StartCut(Cell here, Cell face, int radius, out SoilFace section)
        {
            return StartCut(here, face, radius, out section, out _);
        }

        public bool StartCut(Cell here, Cell face, int radius, out SoilFace section, out Cell? blocked)
        {
            blocked = null;
            section = null;
            if (!OpenedByWorker || radius < 1 || radius > 8 * Detail ||
                face.Layer < radius || face.Layer >= Layers - radius || Math.Abs(here.Z - face.Z) > 6 * Detail ||
                Math.Max(Math.Abs(here.X - face.X), Math.Abs(here.Layer - face.Layer)) > 6 * Detail ||
                !SoilFace.Passage(this, here, here, radius)) return false;
            // Bound the swept volume, including the lateral clearance and rounding
            // of intermediate cell centres. Two reserved faces cannot share soil.
            Vector3 centre = (here.Centre + face.Centre) * .5f;
            float reach = (radius + 3 * Detail + 1) * Spacing + Vector3.Distance(here.Centre, face.Centre) * .5f;
            foreach (var active in workplaces.Values)
                if (Vector3.Distance(active.Centre, centre) <= active.Reach + reach) return false;
            var proposal = new SoilFace(Soil);
            if (SoilFace.Passage(this, here, face, radius, proposal)) return false;
            if (proposal.FirstRoot is Cell tissue)
            {
                RootContacts++;
                RootContact = tissue.Centre;
                blocked = tissue;
                return false;
            }
            foreach (var young in brood)
            {
                if (young.CarrierId != 0) continue;
                var p = young.Position;
                var floor = new Cell(Width / 2 + (int)Math.Round(p.X / Spacing),
                    (int)Math.Floor(-p.Y / Spacing), Slice + (int)Math.Round(p.Z / Spacing));
                if (proposal.Undercuts(floor, (int)Math.Ceiling(young.Length / (2 * Spacing)))) return false;
            }
            if (!proposal.Prepare(this)) return false;
            section = proposal;
            workplaces.Add(here, (centre, reach, section));
            return true;
        }

        public void CancelCut(Cell here) => workplaces.Remove(here);

        public int Bite(Cell here, SoilFace section, int capacity, float size)
        {
            if (!workplaces.TryGetValue(here, out var current) || current.Soil != section ||
                capacity <= 0 || section.Clear) throw new InvalidOperationException("No reserved soil face");
            if (Soil.RootBinding(section.Next.Centre) > .25) RootGrips++;
            int amount = Scrape(section, section.SweepBudget(capacity, size), Rules.Geometry.WorkerGrip, size);
            // A dropped cocoon may rest on the edge of a cut already in progress.
            foreach (var young in brood)
                if (young.Displaced) young.Settle(this);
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


        public Vector3 ShaftAxis(float y) => shaft.Axis(y);

        public float ShaftOffset(float y, float size, float flank)
        {
            if (flank == 0) return 0;
            int row = Math.Clamp((int)(-y / Spacing), 0, Layers - 1);
            int cells = flank < 0 ? Entrance - FirstAir(row, Slice) : LastAir(row, Slice) - Entrance;
            float margin = (cells + .5f) * Spacing - .058f * size;
            return flank * Math.Clamp(margin, 0, .068f);
        }

        public Vector3 NextLeg(Vector3 from, Vector3 target)
        {
            if (from.Y < -0.002f && target.Y < -0.002f && from.Y > -ChamberCentre * Spacing && target.Y < -ChamberCentre * Spacing)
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
