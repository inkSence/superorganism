using System;
using System.Collections.Generic;
using System.Numerics;
using static Superorganism.Domain.FoundingNest;

namespace Superorganism.Domain
{
    // Follow open passages, pause away from the busiest traffic, then retrace the walk.
    internal sealed class ChamberVisit
    {
        private readonly Stack<Cell> path = new();
        private int direction, remaining, until;
        private bool returning;
        private Brood cocoon;
        private Vector3 pickupPoint;
        private int knownSide, lifting;
        public bool KnowsNiche => knownSide != 0;

        public bool Relocate(ColonyAnt ant, FoundingNest nest, Brood young)
        {
            if (!KnowsNiche || Busy) return false;
            pickupPoint = young.Position;
            if (!young.PickUp(ant)) return false;
            cocoon = young;
            direction = knownSide;
            knownSide = 0;
            remaining = 44;
            path.Push(nest.Nursery);
            lifting = 5;
            ant.Act(AntAction.CarryBrood);
            return true;
        }

        // The corridor describes the open gallery at the emergence site.
        // No behavioural memory or food locations pass to the new worker.
        public void FollowCorridor(Cell[] corridor)
        {
            for (int i = corridor.Length - 1; i >= 0; i--) path.Push(corridor[i]);
            returning = Busy;
            if (Busy) direction = Math.Sign(corridor[0].X - corridor[^1].X);
        }

        public void Interrupt(ColonyAnt ant, FoundingNest nest)
        {
            if (cocoon == null) return;
            if (path.Count == 1) cocoon.SetDown(ant, pickupPoint, null);
            else cocoon.Drop(ant, nest, path.ToArray());
            cocoon = null;
        }
        public bool Busy => path.Count > 0;
        public bool Resting => Busy && remaining == 0 && !returning;

        public void Start(ColonyAnt ant, FoundingNest nest, Random random)
        {
            direction = random.Next(2) == 0 ? 1 : -1;
            remaining = random.Next(15, 44);
            until = ant.Age + random.Next(150, 500);
            if (ant.Action == AntAction.Rest) ant.Act(AntAction.Explore);
            path.Push(nest.Nursery);
        }

        public void Step(ColonyAnt ant, FoundingNest nest, IReadOnlyList<ColonyAnt> neighbours, IReadOnlyList<Brood> brood)
        {
            if (cocoon != null && lifting-- > 0) { ant.Act(AntAction.CarryBrood); return; }
            var here = path.Peek();
            if (returning)
            {
                ant.Act(cocoon == null ? AntAction.Explore : AntAction.CarryBrood);
                // On an unsuccessful relocation, finish at the original
                // clutch position instead of releasing at the nursery waypoint.
                var target = path.Count == 1 && cocoon != null ? pickupPoint : here.Centre;
                if (Walk(ant, target, neighbours, .038f))
                {
                    if (TryRetrieve(ant, nest, brood)) return;
                    path.Pop();
                    if (!Busy && cocoon != null)
                    {
                        cocoon.SetDown(ant, pickupPoint, null);
                        cocoon = null;
                    }
                }
                if (!Busy) returning = false;
                return;
            }
            if (remaining > 0)
            {
                ant.Act(cocoon == null ? AntAction.Explore : AntAction.CarryBrood);
                if (!Walk(ant, here.Centre, neighbours, .034f)) return;
                if (TryRetrieve(ant, nest, brood)) return;
                int above = nest.Clearance(here, -1), below = nest.Clearance(here, 1);
                int radius = (int)Math.Ceiling(ant.Size * .058f / Spacing);
                if (cocoon != null) radius = Math.Max(5, radius);
                bool niche = path.Count > 10 && above + below >= 22 && !Occupied(here, ant, neighbours, brood);
                Cell shelf = default;
                if (niche && cocoon != null) niche = nest.FindShelf(here, cocoon.Length, out shelf);
                if (niche) niche = nest.Soil.SuitableForCocoon(cocoon == null ? here.Centre : shelf.Centre);
                if (niche) knownSide = direction;
                if (--remaining > 0 && !niche)
                {
                    var ahead = new Cell(here.X + 4 * direction, here.Layer);
                    int slope = Math.Clamp((nest.Clearance(ahead, 1) - nest.Clearance(ahead, -1)) / 2, -4, 4);
                    var next = new Cell(ahead.X, here.Layer + slope);
                    if (SoilFace.Passage(nest, here, next, radius))
                    {
                        path.Push(next);
                        return;
                    }
                }
                remaining = 0;
                if (cocoon != null)
                {
                    if (niche)
                    {
                        cocoon.SetDown(ant, shelf.Centre, path.ToArray());
                        cocoon = null;
                    }
                    // If the niche has filled up, take the same cocoon back.
                    returning = true;
                    return;
                }
                if (Occupied(here, ant, neighbours, brood)) { returning = true; return; }
                var floor = new Cell(here.X, here.Layer + Math.Max(0, below - radius));
                if (!floor.Equals(here) && SoilFace.Passage(nest, here, floor, radius))
                    path.Push(floor);
                return;
            }

            var restingSite = here.Centre + Vector3.UnitZ * (direction * Margin(ant));
            if (!ant.Move(restingSite, .027f)) return;
            if (TryRetrieve(ant, nest, brood)) return;
            ant.Face(restingSite - direction * Vector3.UnitX);
            ant.Act(AntAction.Rest);
            returning = ant.Age >= until || ant.Energy < .32;
        }

        private static float Margin(ColonyAnt ant) => Math.Max(0, SliceDepth * .5f - .058f * ant.Size);

        // Stay inside the excavated slice. A resting body takes precedence
        // over passing on opposite flanks in a head-on encounter.
        private bool Walk(ColonyAnt ant, Vector3 target, IReadOnlyList<ColonyAnt> neighbours, float stride)
        {
            if (cocoon != null) return ant.Move(target, .026f);
            if (path.Count == 1) return ant.Move(target, stride);
            int heading = returning ? -direction : direction;
            float flank = 0, nearest = .34f;
            foreach (var other in neighbours)
            {
                if (other == ant) continue;
                var gap = other.Position - ant.Position;
                if (Math.Abs(gap.Y) > .12f || Math.Abs(gap.Z) > SliceDepth || Math.Abs(gap.X) > .34f) continue;
                if (other.VisitChamber.Resting)
                {
                    if (Math.Abs(gap.X) >= nearest) continue;
                    nearest = Math.Abs(gap.X);
                    flank = other.Position.Z > 0 ? -1 : 1;
                }
                else if (heading * other.Heading.X < 0)
                {
                    if (flank == 0) flank = heading;
                }
                else if (gap.X * heading > 0 && gap.LengthSquared() < .021f)
                    stride = Math.Min(stride, Math.Max(.016f, gap.X * heading * .18f));
            }
            target.Z = ant.Position.Z + Math.Clamp(flank * Margin(ant) - ant.Position.Z, -.014f, .014f);
            return ant.Move(target, stride);
        }

        // Local contact works on both legs of a visit, including the resting site.
        private bool TryRetrieve(ColonyAnt ant, FoundingNest nest, IReadOnlyList<Brood> brood)
        {
            if (cocoon != null || path.Count <= 1) return false;
            foreach (var young in brood)
            {
                if (!young.Retrieve(ant, nest)) continue;
                cocoon = young;
                pickupPoint = nest.Landing(nest.Nursery.Centre, young.Length, out _);
                lifting = 5;
                returning = true;
                ant.Act(AntAction.CarryBrood);
                return true;
            }
            return false;
        }

        private static bool Occupied(Cell here, ColonyAnt self, IReadOnlyList<ColonyAnt> neighbours, IReadOnlyList<Brood> brood)
        {
            foreach (var young in brood)
                if (young.CarrierId == 0 && Vector3.DistanceSquared(young.Position, here.Centre) < .064f) return true;
            foreach (var other in neighbours)
                if (other != self && other.VisitChamber.Resting &&
                    Vector3.DistanceSquared(other.Position, here.Centre) < .092f) return true;
            return false;
        }
    }
}
