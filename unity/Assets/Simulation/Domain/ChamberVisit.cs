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
        public bool Busy => path.Count > 0;
        public bool Resting => Busy && remaining == 0 && !returning;

        public void Start(ColonyAnt ant, FoundingNest nest, Random random)
        {
            direction = random.Next(2) == 0 ? 1 : -1;
            remaining = random.Next(15, 44);
            until = ant.Age + random.Next(150, 500);
            path.Push(nest.Nursery);
        }

        public void Step(ColonyAnt ant, FoundingNest nest, IReadOnlyList<ColonyAnt> neighbours)
        {
            var here = path.Peek();
            if (returning)
            {
                ant.Act(AntAction.Explore);
                if (ant.Move(here.Centre, .038f)) path.Pop();
                if (!Busy) returning = false;
                return;
            }
            if (remaining > 0)
            {
                ant.Act(AntAction.Explore);
                if (!ant.Move(here.Centre, .034f)) return;
                int above = nest.Clearance(here, -1), below = nest.Clearance(here, 1);
                int radius = (int)Math.Ceiling(ant.Size * .058f / Spacing);
                bool niche = path.Count > 10 && above + below >= 22 && !Occupied(here, ant, neighbours);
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
                if (Occupied(here, ant, neighbours)) { returning = true; return; }
                var floor = new Cell(here.X, here.Layer + Math.Max(0, below - radius));
                if (!floor.Equals(here) && SoilFace.Passage(nest, here, floor, radius))
                    path.Push(floor);
                return;
            }

            if (!ant.Move(here.Centre, .027f)) return;
            ant.Face(here.Centre - direction * Vector3.UnitX);
            ant.Act(AntAction.Rest);
            returning = ant.Age >= until || ant.Energy < .32;
        }

        private static bool Occupied(Cell here, ColonyAnt self, IReadOnlyList<ColonyAnt> neighbours)
        {
            foreach (var other in neighbours)
                if (other != self && other.VisitChamber.Resting &&
                    Vector3.DistanceSquared(other.Position, here.Centre) < .092f) return true;
            return false;
        }
    }
}
