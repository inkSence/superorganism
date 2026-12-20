using System;
using System.Collections.Generic;
using System.Numerics;
using static Superorganism.Domain.FoundingNest;

namespace Superorganism.Domain
{
    // Follow open passages, pause away from the busiest traffic, then retrace the walk.
    internal sealed class ChamberVisit
    {
        internal ChamberVisit Copy(Func<Brood, Brood> young)
        {
            var copy = (ChamberVisit)MemberwiseClone();
            copy.path = new(new Stack<Cell>(path));
            copy.cocoon = young(cocoon);
            return copy;
        }

        private Stack<Cell> path = new();
        private int choice, remaining, until;
        private bool returning;
        private Brood cocoon;
        private Vector3 pickupPoint, restingSite;
        private int knownRoute, lifting;
        // A bounded, immutable snapshot in reverse order. Adding a new fork
        // must not redirect a loaded nurse to a different branch.
        private Cell[] nichePath;
        public bool KnowsNiche => knownRoute != 0;

        public bool Relocate(ColonyAnt ant, FoundingNest nest, Brood young)
        {
            if (!KnowsNiche || Busy) return false;
            pickupPoint = young.Position;
            if (!young.PickUp(ant)) return false;
            cocoon = young;
            choice = knownRoute;
            knownRoute = 0;
            remaining = 44 * NestExpansion.Probes;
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
            if (corridor.Length > 1) SetTangent(corridor[1], corridor[0]);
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
            choice = random.Next(1, int.MaxValue);
            remaining = random.Next(15, 44) * NestExpansion.Probes;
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
                if (Walk(ant, nest, target, neighbours, .038f))
                {
                    if (TryRetrieve(ant, nest, brood)) return;
                    path.Pop();
                    if (Busy) SetTangent(path.Peek(), here);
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
                if (!Walk(ant, nest, here.Centre, neighbours, .034f)) return;
                if (TryRetrieve(ant, nest, brood)) return;
                int above = nest.Clearance(here, -1), below = nest.Clearance(here, 1);
                int radius = (int)Math.Ceiling(ant.Size * .058f / Spacing);
                // Allow the load to turn across the gallery without clipping a bend.
                if (cocoon != null)
                    radius = Math.Max(radius, Math.Max(5 * Detail, (int)Math.Ceiling(cocoon.Length / (2 * Spacing)) - 3 * Detail));
                bool niche = path.Count > 12 * NestExpansion.Probes && above + below >= 22 * Detail && !Occupied(here, ant, neighbours, brood);
                Cell shelf = default;
                if (niche && cocoon != null) niche = nest.FindShelf(here, cocoon.Length, out shelf);
                if (niche) niche = nest.Soil.SuitableForCocoon(cocoon == null ? here.Centre : shelf.Centre);
                if (niche)
                {
                    knownRoute = choice;
                    nichePath = path.ToArray();
                }
                if (--remaining > 0 && !niche && nest.Options(here) > 0)
                {
                    var next = cocoon != null && path.Count < nichePath.Length
                        ? nichePath[nichePath.Length - path.Count - 1]
                        : nest.Follow(here, choice);
                    if (!path.Contains(next) && SoilFace.Passage(nest, here, next, radius))
                    {
                        SetTangent(here, next);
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
                if (path.Count < 10 * NestExpansion.Probes || Occupied(here, ant, neighbours, brood)) { returning = true; return; }
                var floor = new Cell(here.X, here.Layer + Math.Max(0, below - radius), here.Z);
                if (!floor.Equals(here) && SoilFace.Passage(nest, here, floor, radius))
                    path.Push(floor);
                restingSite = Offset(nest, path.Peek().Centre, ant, ant.Id % 2 == 0 ? 1 : -1, 10);
                return;
            }

            if (!ant.Move(restingSite, .027f)) return;
            if (TryRetrieve(ant, nest, brood)) return;
            ant.Face(restingSite - tangent);
            ant.Act(AntAction.Rest);
            returning = ant.Age >= until || ant.Energy < .32;
        }

        private Vector3 tangent = Vector3.UnitX;
        private void SetTangent(Cell from, Cell to)
        {
            if (from.X != to.X || from.Z != to.Z)
                tangent = Vector3.Normalize(new Vector3(to.X - from.X, 0, to.Z - from.Z));
        }

        private Vector3 Offset(FoundingNest nest, Vector3 target, ColonyAnt ant, int side, int reach = 6)
        {
            var flank = Vector3.Cross(tangent, Vector3.UnitY) * side;
            int radius = (int)Math.Floor(.058f * ant.Size / Spacing);
            for (int step = reach * Detail; step >= 2 * Detail; step--)
            {
                var point = target + step * Spacing * flank;
                if (SoilFace.Passage(nest, GalleryCell(target), GalleryCell(point), radius, walking: true)) return point;
            }
            return target;
        }

        private bool Walk(ColonyAnt ant, FoundingNest nest, Vector3 target, IReadOnlyList<ColonyAnt> neighbours, float stride)
        {
            if (cocoon != null) return ant.Move(target, .026f);
            if (path.Count == 1) return ant.Move(target, stride);
            var heading = returning ? -tangent : tangent;
            int flank = 0;
            foreach (var other in neighbours)
            {
                if (other == ant) continue;
                var gap = other.Position - ant.Position;
                if (Math.Abs(gap.Y) > .12f || gap.LengthSquared() > .34f * .34f) continue;
                if (other.VisitChamber.Resting)
                {
                    flank = Vector3.Dot(other.Position - target, Vector3.Cross(tangent, Vector3.UnitY)) > 0 ? -1 : 1;
                    break;
                }
                if (Vector3.Dot(heading, other.Heading) < 0) flank = returning ? -1 : 1;
                else if (Vector3.Dot(gap, heading) > 0 && gap.LengthSquared() < .021f)
                    stride = Math.Min(stride, .016f);
            }
            if (flank != 0) target = Offset(nest, target, ant, flank);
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
