using System;
using System.Collections.Generic;
using System.Numerics;

namespace Superorganism.Domain
{
    // One worker's short excursion from the nursery, retracing only visited cells.
    internal sealed class NestExpansion
    {
        private readonly Stack<FoundingNest.Cell> route = new();
        private int side, reach, cuts, restUntil;
        private bool returning;
        private FoundingNest.Cell face;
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
            reach = Math.Min(14, neighbours + 1);
            route.Push(nest.Nursery);
        }

        public void Step(ColonyAnt ant, FoundingNest nest, Random random)
        {
            if (returning)
            {
                ant.Act(Carrying ? AntAction.CarrySoil : AntAction.Explore);
                if (route.Count > 0)
                {
                    if (ant.Move(Foot(route.Peek()), Carrying ? 0.031f : 0.046f)) route.Pop();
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
            if (!ant.Move(Foot(here), 0.046f))
            {
                ant.Act(AntAction.Explore);
                return;
            }
            if (cuts > 0)
            {
                ant.Act(AntAction.Dig);
                if (--cuts > 0) return;
                var soil = nest.Section(face.X, face.Layer, face.Z);
                int bite = Math.Min(capacity - Mass, random.Next(2, 6) - (soil.Resistance - 1) / 2);
                Mass += nest.Bite(here, face, bite);
                if (Mass < capacity && !soil.Clear)
                {
                    cuts = 2 + soil.Resistance;
                    return;
                }
                nest.CancelCut(here, face);
                ant.PayForDigging();
                returning = true;
                return;
            }

            // Inspect the wall one step at a time. Open space dissipates the stimulus.
            if (--reach < 0) { returning = true; return; }
            var ahead = new FoundingNest.Cell(here.X + side, here.Layer, here.Z);
            bool passage = nest.IsOpen(ahead.X, ahead.Layer, ahead.Z);
            // An open side branch offers room and can lead to another face.
            int vertical = random.Next(2) == 0 ? -1 : 1;
            var branch = new FoundingNest.Cell(here.X, here.Layer + vertical, here.Z);
            if (route.Count > 1 && nest.IsOpen(branch.X, branch.Layer, branch.Z))
            {
                reach--;
                if (!route.Contains(branch) && (!passage || random.NextDouble() < 0.32))
                {
                    route.Push(branch);
                    return;
                }
            }
            if (passage && (route.Count == 1 || random.NextDouble() < 0.82))
            {
                route.Push(ahead);
                return;
            }
            face = passage || random.NextDouble() < 0.25 ? branch : ahead;
            if (!nest.StartCut(here, face))
            {
                if (passage) route.Push(ahead);
                else returning = true;
                return;
            }
            ant.FaceSoil(Foot(face));
            ant.Act(AntAction.Dig);
            capacity = Math.Max(5, (int)(ant.Size * random.Next(12, 21)));
            cuts = 5;
        }

        public void Interrupt(FoundingNest nest, Vector3 position)
        {
            if (cuts > 0) nest.CancelCut(route.Peek(), face);
            if (Carrying) nest.DropPortion(position, Mass);
        }

        private static Vector3 Foot(FoundingNest.Cell cell) =>
            FoundingNest.Centre(cell.X, cell.Layer, cell.Z) - Vector3.UnitY * (FoundingNest.CellSize / 2 - 0.03f);
    }
}
