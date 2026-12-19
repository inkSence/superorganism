using System;
using System.Collections.Generic;
using System.Numerics;
using static Superorganism.Domain.FoundingNest;

namespace Superorganism.Domain
{
    // One worker's short excursion from the nursery, retracing only visited points.
    internal sealed class NestExpansion
    {
        private readonly Stack<Cell> route = new();
        private int side, alongX, alongZ, reach, cuts, restUntil, radius;
        private int confinedSteps, stepsToTurn, inclination, wall;
        private Cell? obstruction, tissue;
        private int probing;
        private int lastTurn, forgetAt;
        private const int NarrowSpan = 19, WallReach = 16;
        private bool returning;
        private SoilFace front;
        private Cell goal;
        private int capacity;
        public int Mass { get; private set; }
        public bool Carrying => Mass > 0;
        public bool Busy => route.Count > 0 || returning;

        public void Consider(ColonyAnt ant, FoundingNest nest, int neighbours, Random random)
        {
            if (Busy || !nest.OpenedByWorker || ant.Load > 0 || ant.Energy < 0.38 ||
                ant.Age < restUntil || neighbours < 2 + ant.Id % 3) return;
            restUntil = ant.Age + 90;
            double departure = random.NextDouble();
            if (departure > 0.81) return;
            if (side == 0 || random.NextDouble() < 0.3) side = random.Next(2) == 0 ? -1 : 1;
            // Persist on one bearing during the excursion. A minority of
            // exploratory departures cross the familiar lateral track.
            bool transverse = departure < .12;
            alongX = transverse ? (departure < .02 ? side : 0) : side;
            alongZ = transverse ? side : 0;
            reach = Math.Min(56, (neighbours + 1) * 5);
            radius = (int)Math.Ceiling(ant.Size * 0.058f / Spacing) + ant.Id % 2;
            confinedSteps = stepsToTurn = wall = 0;
            inclination = random.Next(-2, 3);
            if (ant.Action == AntAction.Rest) ant.Act(AntAction.Explore);
            route.Push(nest.Nursery);
        }

        public void Step(ColonyAnt ant, FoundingNest nest, Random random, IReadOnlyList<ColonyAnt> traffic = null)
        {
            if (returning)
            {
                ant.Act(Carrying ? AntAction.CarrySoil : AntAction.Explore);
                if (route.Count > 0)
                {
                    if (ant.Move(route.Peek().Centre, Carrying ? 0.031f : 0.046f)) route.Pop();
                    return;
                }
                if (Carrying)
                {
                    if (!ant.Walk(nest, nest.Spoil, .031f, traffic)) return;
                    nest.UnloadPortion(Mass);
                    Mass = 0;
                }
                returning = false;
                restUntil = ant.Age + 180;
                return;
            }

            var here = route.Peek();
            if (tissue is Cell target)
            {
                if (--probing > 0)
                {
                    Inspect(ant, target);
                    return;
                }
                tissue = null;
                ant.Act(AntAction.Explore);
                if (!SkirtRoot(ant, nest, random, here)) returning = true;
                return;
            }
            if (front != null)
            {
                ant.Act(AntAction.Dig);
                ant.FaceSoil(front.Next.Centre);
                if (--cuts > 0) return;
                int amount = nest.Bite(here, front, capacity - Mass, ant.Size);
                Mass += amount;
                ant.PayForDigging(amount / (double)capacity);
                if (Mass < capacity && !front.Clear)
                {
                    cuts = 2 + front.Resistance;
                    return;
                }
                nest.CancelCut(here);
                front = null;

                // Advance into a cleared notch while the same pellet is still small.
                double advanceLimit = wall == 0 ? 0.75 : 0.4;
                if (Mass < capacity * advanceLimit && reach > 0) route.Push(goal);
                else returning = true;
                return;
            }

            ant.Act(AntAction.Explore);
            if (!ant.Move(here.Centre, 0.046f)) return;
            if (--reach < 0) { returning = true; return; }

            if (wall != 0)
            {
                if (!ProbeWall(ant, nest, random, here)) returning = true;
                return;
            }

            // Start the bend just before the remembered impassable face.
            // A new return route may miss that spot entirely.
            if (obstruction is Cell p && ant.Age < forgetAt && alongX * (p.X - here.X) + alongZ * (p.Z - here.Z) is >= 0 and <= 6 &&
                Math.Abs(alongX * (p.Z - here.Z) - alongZ * (p.X - here.X)) <= radius &&
                Math.Abs(here.Layer - p.Layer) <= radius + 3)
            {
                obstruction = null;
                wall = lastTurn;
                if (ProbeWall(ant, nest, random, here))
                {
                    nest.RecordRememberedTurn();
                    return;
                }
                wall = 0;
            }

            // Steer between the walls rather than shaving off every bend.
            var ahead = new Cell(here.X + alongX * 4, here.Layer, here.Z + alongZ * 4);
            int above = nest.Clearance(ahead, -1), below = nest.Clearance(ahead, 1);
            int width = above + below + 1;
            if (TurnsAside(width, ant.Id, random))
            {
                wall = ChooseWall(nest, here, random);
                if (wall != 0 && ProbeWall(ant, nest, random, here)) return;
                wall = 0;
            }

            int slope = above < 0 ? inclination : Math.Clamp((below - above) / 2, -4, 4);
            var next = new Cell(ahead.X, here.Layer + slope, ahead.Z);
            if (SoilFace.Passage(nest, here, next, radius))
            {
                if (slope != 0) inclination = slope;
                route.Push(next);
                return;
            }
            if (width < radius * 2 + 1)
            {
                inclination = Math.Clamp(inclination + random.Next(-3, 4), -5, 5);
                next = new Cell(ahead.X, here.Layer + inclination, ahead.Z);
            }
            if (!TryCut(ant, nest, random, here, next)) returning = true;
        }

        // A transition from a tight passage to a recess encourages turning.
        // Prolonged confinement can also start a recess in an unworked wall.
        private bool TurnsAside(int span, int id, Random random)
        {
            if (stepsToTurn == 0 && span > 0 && span <= NarrowSpan) confinedSteps++;
            if ((confinedSteps >= 4 && span > NarrowSpan) ||
                (confinedSteps >= 7 + id % 8 && random.NextDouble() < 0.28))
            {
                // Scatter turns around the opening rather than eroding its lip.
                if (random.NextDouble() < 0.84) stepsToTurn = random.Next(2, 8) + random.Next(0, 7);
                confinedSteps = 0;
            }
            if (span > NarrowSpan) confinedSteps = 0;
            return stepsToTurn > 0 && --stepsToTurn == 0;
        }

        private static int ChooseWall(FoundingNest nest, Cell here, Random random)
        {
            int up = nest.Clearance(here, -1), down = nest.Clearance(here, 1);
            int direction = random.Next(2) == 0 ? 1 : -1;
            if (up + down >= 36 || (up > WallReach && down > WallReach)) return 0;
            if (up > WallReach) return 1;
            if (down > WallReach) return -1;
            return direction;
        }

        private bool ProbeWall(ColonyAnt ant, FoundingNest nest, Random random, Cell here)
        {
            if (nest.Clearance(here, wall) > 20) return false;
            int drift = random.Next(-2, 3);
            var next = new Cell(here.X + drift * alongX, here.Layer + wall * 5, here.Z + drift * alongZ);
            if (SoilFace.Passage(nest, here, next, radius))
            {
                route.Push(next);
                return true;
            }
            return TryCut(ant, nest, random, here, next);
        }

        private bool TryCut(ColonyAnt ant, FoundingNest nest, Random random, Cell here, Cell face)
        {
            if (nest.StartCut(here, face, radius, out var work, out Cell? blocked))
                return BeginCut(ant, random, face, work);
            if (blocked is not Cell root || wall != 0) return false;
            tissue = root;
            // A loaded worker makes only brief contact before turning back to the wall.
            probing = Carrying ? 3 : 5;
            Inspect(ant, root);
            return true;
        }

        private static void Inspect(ColonyAnt ant, Cell root)
        {
            ant.Act(AntAction.InspectRoot);
            ant.FaceSoil(root.Centre);
        }

        private bool SkirtRoot(ColonyAnt ant, FoundingNest nest, Random random, Cell here)
        {
            // Recheck local clearance after probing. Other workers may have
            // taken the available face during the inspection.
            int turn = inclination == 0 ? (ant.Id % 2 == 0 ? -1 : 1) : Math.Sign(inclination);
            obstruction = here;
            lastTurn = turn;
            forgetAt = ant.Age + 3200;
            for (int i = 0; i < 2; i++, turn = -turn)
            {
                var other = new Cell(here.X - alongX * 2, here.Layer + turn * 5, here.Z - alongZ * 2);
                if (route.Contains(other)) continue;
                if (SoilFace.Passage(nest, here, other, radius))
                {
                    lastTurn = wall = turn;
                    route.Push(other);
                    return true;
                }
                if (!nest.StartCut(here, other, radius, out var work)) continue;
                nest.RecordDeflection();
                lastTurn = wall = turn;
                return BeginCut(ant, random, other, work);
            }
            return false;
        }

        private bool BeginCut(ColonyAnt ant, Random random, Cell face, SoilFace work)
        {
            goal = face;
            front = work;
            ant.FaceSoil(front.Next.Centre);
            ant.Act(AntAction.Dig);
            if (!Carrying) capacity = Stroke * Math.Max(12, (int)(ant.Size * random.Next(36, 76)));
            cuts = 5;
            return true;
        }

        public void Interrupt(FoundingNest nest, Vector3 position)
        {
            if (front != null) nest.CancelCut(route.Peek());
            if (Carrying) nest.DropPortion(position, Mass);
            front = null;
            Mass = 0;
            tissue = null;
            route.Clear();
            returning = false;
        }
    }
}
