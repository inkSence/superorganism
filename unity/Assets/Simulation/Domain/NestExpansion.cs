using System;
using System.Collections.Generic;
using System.Numerics;
using static Superorganism.Domain.FoundingNest;

namespace Superorganism.Domain
{
    // One worker's short excursion from the nursery, retracing only visited points.
    internal sealed class NestExpansion
    {
        internal NestExpansion Copy(Dictionary<SoilFace, SoilFace> faces)
        {
            var copy = (NestExpansion)MemberwiseClone();
            copy.route = new(new Stack<Cell>(route));
            copy.front = front == null ? null : faces[front];
            return copy;
        }

        private Stack<Cell> route = new();
        private double bearing;
        private int alongX, alongZ, reach, cuts, restUntil, radius;
        private int confinedSteps, stepsToTurn, inclination, wall, lateral, sweeps;
        private int choice;
        private Cell? obstruction, tissue;
        private int probing;
        private int lastTurn, forgetAt;
        private const int NarrowSpan = 19, WallReach = 19;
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
            if (choice == 0 || random.NextDouble() < .32) choice = random.Next(1, int.MaxValue);
            bearing = random.NextDouble() * 2 * Math.PI;
            alongX = alongZ = lateral = sweeps = 0;
            // Remember the departure stimulus until the first visit to the nursery.
            reach = neighbours + 1;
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
                if (amount > 0 && wall == 0) nest.Trace(here, goal);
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
            if (route.Count == 1) reach = Math.Min(56, nest.Rules.StepsPerContact * reach);
            if (--reach < 0) { returning = true; return; }

            if (wall != 0)
            {
                if (!ProbeWall(ant, nest, random, here)) returning = true;
                return;
            }

            // Start the bend just before the remembered impassable face.
            // A new return route may miss that spot entirely.
            if (route.Count > 1 && obstruction is Cell p && ant.Age < forgetAt && alongX * (p.X - here.X) + alongZ * (p.Z - here.Z) is >= 0 and <= 24 &&
                Math.Abs(alongX * (p.Z - here.Z) - alongZ * (p.X - here.X)) <= 4 * radius &&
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

            // Follow local footholds, occasionally opening a new bearing.
            // Repeated visits to the same fork tend to take the same exit.
            int options = nest.Options(here);
            bool start = route.Count == 1;
            var rules = nest.Rules;
            // Additional local ways out reduce the urge to look for more space.
            if (options > 1 && (reach -= rules.JunctionCost * (options - 1)) < 0)
            {
                returning = true;
                return;
            }
            int span = nest.Clearance(here, -1) + nest.Clearance(here, 1) + 1;
            // A bud needs a run of close walls. Avoid forking again immediately
            // inside an existing chamber or at an occupied junction.
            bool canBud = rules.LocalForks ? confinedSteps >= 3 && span <= NarrowSpan : route.Count > 23;
            bool branch = options > 0 && (start ? random.NextDouble() < .32 / Math.Pow(options, rules.ForkPenalty)
                : options == 1 && canBud && random.NextDouble() < rules.BudChance);
            Cell next;
            if (options > 0 && !branch)
            {
                next = nest.Follow(here, options == 1 ? choice : rules.Preference(choice, here));
                alongX = next.X - here.X;
                alongZ = next.Z - here.Z;
                inclination = next.Layer - here.Layer;
                bearing = Math.Atan2(alongZ, alongX);
            }
            else
            {
                if (branch && !start) bearing += (random.Next(2) == 0 ? -1 : 1) * 1.15;
                bearing += (random.NextDouble() - .5) * .55;
                alongX = (int)Math.Round(4 * Math.Cos(bearing));
                alongZ = (int)Math.Round(4 * Math.Sin(bearing));
                int turn = random.Next(-1, 2);
                // Bias an exploratory step downwards in dry soil.
                if (rules.LocalForks && turn < 0 && nest.Soil.Water(here.Centre) < .42) turn = 0;
                inclination = Math.Clamp(inclination + turn, -rules.PitchLimit, rules.PitchLimit);
                next = new Cell(here.X + alongX, here.Layer + inclination, here.Z + alongZ);
            }
            if (route.Contains(next)) { returning = true; return; }
            if (TurnsAside(span, ant.Id, random, rules))
            {
                wall = ChooseWall(nest, here, random);
                // Near a tall recess, spread work across the flanks rather
                // than repeatedly drilling straight into the roof or floor.
                lateral = span > NarrowSpan ? (random.Next(2) == 0 ? -1 : 1) : random.Next(-1, 2);
                sweeps = 3;
                if (wall != 0 && ProbeWall(ant, nest, random, here)) return;
                wall = lateral = 0;
            }

            if (SoilFace.Passage(nest, here, next, radius))
            {
                nest.Trace(here, next);
                route.Push(next);
                return;
            }
            if (!TryCut(ant, nest, random, here, next)) returning = true;
        }

        // A transition from a tight passage to a recess encourages turning.
        // Prolonged confinement can also start a recess in an unworked wall.
        private bool TurnsAside(int span, int id, Random random, ExcavationRules rules)
        {
            if (stepsToTurn == 0 && span > 0 && span <= NarrowSpan) confinedSteps++;
            if ((confinedSteps >= 4 && span > NarrowSpan) ||
                (confinedSteps >= 7 + id % 8 && random.NextDouble() < 0.28))
            {
                // Scatter turns around the opening rather than eroding its lip.
                if (random.NextDouble() < rules.RecessResponse) stepsToTurn = random.Next(1, 5);
                confinedSteps = 0;
            }
            if (span > NarrowSpan) confinedSteps = 0;
            return stepsToTurn > 0 && --stepsToTurn == 0;
        }

        private static int ChooseWall(FoundingNest nest, Cell here, Random random)
        {
            int up = nest.Clearance(here, -1), down = nest.Clearance(here, 1);
            int direction = random.Next(2) == 0 ? 1 : -1;
            if (up + down >= 38) return 0;
            if (up > WallReach) return 1;
            if (down > WallReach) return -1;
            return direction;
        }

        private bool ProbeWall(ColonyAnt ant, FoundingNest nest, Random random, Cell here)
        {
            if (nest.Clearance(here, wall) > WallReach) return false;
            if (lateral != 0 && sweeps-- <= 0) return false;
            int rise = lateral == 0 ? 4 : nest.Rules.ShoulderRise + random.Next(-1, 2);
            if (lateral != 0 && nest.Rules.LocalForks && sweeps < 2)
                rise = Math.Max(1, rise - 2);
            var next = new Cell(here.X - lateral * alongZ, here.Layer + wall * rise, here.Z + lateral * alongX);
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
                var other = new Cell(here.X - alongX / 2, here.Layer + turn * 5, here.Z - alongZ / 2);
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
