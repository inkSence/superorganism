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
        private int side, reach, cuts, restUntil, radius;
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
            if (random.NextDouble() > 0.65) return;
            if (side == 0 || random.NextDouble() < 0.3) side = random.Next(2) == 0 ? -1 : 1;
            reach = Math.Min(56, (neighbours + 1) * 4);
            radius = (int)Math.Ceiling(ant.Size * 0.065f / Spacing) + ant.Id % 2;
            route.Push(nest.Nursery);
        }

        public void Step(ColonyAnt ant, FoundingNest nest, Random random)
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
                    if (!ant.Move(nest.NextLeg(ant.Position, nest.Spoil), 0.031f) ||
                        Vector3.DistanceSquared(ant.Position, nest.Spoil) > 0.00001f) return;
                    nest.UnloadPortion(Mass);
                    Mass = 0;
                }
                returning = false;
                restUntil = ant.Age + 180;
                return;
            }

            var here = route.Peek();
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
                if (Mass < capacity * 0.75 && reach > 0) route.Push(goal);
                else returning = true;
                return;
            }

            ant.Act(AntAction.Explore);
            if (!ant.Move(here.Centre, 0.046f)) return;
            if (--reach < 0) { returning = true; return; }

            // Probe a short fan. A clear route is more attractive than a fresh wall,
            // but some workers widen the shoulders or start a new branch.
            int tilt = random.Next(-2, 3);
            int step = random.Next(4, 7);
            var ahead = new Cell(here.X + side * step, here.Layer + tilt);
            var level = new Cell(ahead.X, here.Layer);
            var other = new Cell(ahead.X, here.Layer - tilt);
            var branch = new Cell(here.X + side * 2, here.Layer + (random.Next(2) == 0 ? -step : step));
            bool pass = SoilFace.Passage(nest, here, ahead, radius);
            if (!pass && SoilFace.Passage(nest, here, level, radius)) { ahead = level; pass = true; }
            if (!pass && SoilFace.Passage(nest, here, other, radius)) { ahead = other; pass = true; }
            // Stay in a narrow channel by feeling for a little more room ahead.
            if (pass)
            {
                int clearance = 0;
                for (int probe = 0; probe < 5; probe++)
                {
                    int slope = probe switch { 0 => tilt, 1 => 0, 2 => -tilt, 3 => -3, _ => 3 };
                    var candidate = new Cell(ahead.X, here.Layer + slope);
                    int free = 0;
                    while (free < 8 && nest.IsOpen(new Cell(candidate.X + side * (radius + free), candidate.Layer)))
                        free++;
                    if (free <= clearance || !SoilFace.Passage(nest, here, candidate, radius)) continue;
                    clearance = free;
                    ahead = candidate;
                    if (free == 8) break;
                }
            }
            if (SoilFace.Passage(nest, here, branch, radius))
            {
                reach--;
                if (random.NextDouble() < (pass ? 0.025 : 0.12)) { route.Push(branch); return; }
            }
            if (pass && random.NextDouble() < 0.99) { route.Push(ahead); return; }
            var face = pass || random.NextDouble() < 0.10 ? branch : ahead;
            if (!nest.StartCut(here, face, radius, out var work))
            {
                if (pass) route.Push(ahead);
                else returning = true;
                return;
            }
            goal = face;
            front = work;
            ant.FaceSoil(front.Next.Centre);
            ant.Act(AntAction.Dig);
            if (!Carrying) capacity = Math.Max(12, (int)(ant.Size * random.Next(36, 76)));
            cuts = 5;
        }

        public void Interrupt(FoundingNest nest, Vector3 position)
        {
            if (front != null) nest.CancelCut(route.Peek());
            if (Carrying) nest.DropPortion(position, Mass);
            front = null;
            Mass = 0;
            route.Clear();
            returning = false;
        }
    }
}
