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
            copy.route = new(new Stack<Vector3>(route));
            copy.front = front == null ? null : faces[front];
            return copy;
        }

        private Stack<Vector3> route = new();
        private ExcavationMemory memory;
        private bool commuting, revisited, retried;
        private int turnStart, backTo;
        private bool atFork;
        // Direction of work inside a niche, and strides since the last roomy place.
        private Vector3? ray;
        private int sinceRoom;

        // Preserve the physical search range while probing three times per former stride.
        internal const int Probes = 3;
        private const float Advance = 4 * Detail * Spacing / Probes;
        private double bearing, inclination;
        private Vector3 destination;

        private bool Visited(Cell cell)
        {
            foreach (var point in route)
                if (GalleryCell(point).Equals(cell)) return true;
            return false;
        }
        private int alongX, alongZ, reach, cuts, restUntil, radius;
        private int confinedSteps, stepsToTurn, wall, lateral, sweeps;
        private int choice;
        private Cell? obstruction, tissue;
        private int probing;
        private int lastTurn, forgetAt;
        private const int NarrowSpan = 19 * Detail, WallReach = 19 * Detail;
        private bool returning, widening, reachedPassage;
        private SoilFace front;
        private Cell goal;
        private bool successful;
        private ExcavationActivity activity;

        private int capacity, clearanceCost;
        public int Mass { get; private set; }
        public bool Carrying => Mass > 0;
        public bool Busy => route.Count > 0 || returning;

        public void Consider(ColonyAnt ant, FoundingNest nest, int neighbours, Random random, bool contact = false)
        {
            var rules = nest.Rules;
            double stimulus = activity.Observe(ant.Age, contact, rules);
            if (Busy || !nest.OpenedByWorker || ant.Load > 0 || ant.Age < restUntil ||
                !rules.Motivated(ant.Id, neighbours, stimulus, ant.Energy)) return;
            restUntil = ant.Age + 90;
            if (random.NextDouble() > .81) return;
            if (choice == 0 || random.NextDouble() < (successful ? .32 : .80)) choice = random.Next(1, int.MaxValue);
            successful = widening = reachedPassage = false;
            bearing = random.NextDouble() * 2 * Math.PI;
            alongX = alongZ = lateral = sweeps = 0;
            // Remember the departure stimulus until the first visit to the nursery.
            reach = rules.SearchBudget(neighbours, ant.Energy);
            clearanceCost = nest.Rules.SearchCost(neighbours);
            radius = (int)Math.Ceiling(ant.Size * 0.058f / Spacing) + ant.Id % 2 * Detail;
            confinedSteps = stepsToTurn = wall = 0;
            inclination = 4 * Math.Tan(rules.GravityPitch);
            if (ant.Action == AntAction.Rest) ant.Act(AntAction.Explore);
            commuting = memory != null && random.NextDouble() < memory.Confidence(ant.Age, rules);
            revisited = retried = false;
            turnStart = backTo = 0;
            atFork = false;
            ray = null;
            sinceRoom = 0;
            nest.Depart(commuting);
            route.Push(nest.Nursery.Centre);
        }

        public void Step(ColonyAnt ant, FoundingNest nest, Random random, IReadOnlyList<ColonyAnt> traffic = null, int tick = 0)
        {
            if (returning)
            {
                ant.Act(Carrying ? AntAction.CarrySoil : AntAction.Explore);
                if (route.Count > 0)
                {
                    float travel = ant.Travel;
                    bool arrived = ant.Move(route.Peek(), Carrying ? 0.031f : 0.046f);
                    if (arrived && !Carrying && nest.Rules.Chambers.Active && TurnToNiche(ant, nest, random, traffic)) return;
                    if (arrived) route.Pop();
                    if (Carrying) nest.RecordHaul(ant.Travel - travel);
                    return;
                }
                if (Carrying)
                {
                    float travel = ant.Travel;
                    bool arrived = ant.Walk(nest, nest.Spoil, .031f, traffic);
                    nest.RecordHaul(ant.Travel - travel);
                    if (!arrived) return;
                    nest.UnloadPortion(Mass);
                    successful = true;
                    Mass = 0;
                }
                nest.FinishTrip(successful, revisited, retried);
                if (!successful && revisited) memory = memory?.Miss();
                returning = false;
                restUntil = ant.Age + 180;
                return;
            }

            var here = GalleryCell(route.Peek());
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
                if (--cuts > 0)
                {
                    if (cuts <= 2) nest.Loosen(here, front);
                    return;
                }
                ant.CloseJaws();
                int amount = nest.Bite(here, front, capacity - Mass, ant.Size);
                if (amount > 0 && wall == 0 && !widening) nest.Trace(here, goal);
                if (amount > 0) nest.MarkDisturbance(here, goal, tick);
                Mass += amount;
                if (amount > 0 && route.Count <= 256 && !widening)
                    memory = new ExcavationMemory(route, destination, ant.Age, Mass / (double)capacity);
                double before = ant.Energy;
                ant.PayForDigging(amount / (double)capacity);
                nest.RecordEffort(before - ant.Energy, widening ? amount : 0, wall != 0 ? amount : 0);
                if (Mass < capacity && !front.Clear)
                {
                    // A thin sliver at the edge of a patch takes less work
                    // than a full grip. Keep at least one tick of jaw contact.
                    double fraction = Math.Min(1, amount / (4.0 * PortionUnit));
                    cuts = 1 + (int)Math.Round((1 + front.Resistance) * fraction);
                    return;
                }
                nest.CancelCut(here);
                front = null;

                // Advance into a cleared notch while the same pellet is still small.
                // A sequence of fine bites can fill the same pellet along a flank.
                const double advanceLimit = .75;
                if (!widening && Mass < capacity * advanceLimit && reach > 0) route.Push(destination);
                else returning = true;
                return;
            }

            ant.Act(AntAction.Explore);
            if (!ant.Move(route.Peek(), 0.046f)) return;
            var rules = nest.Rules;
            if (ant.Energy < .30) { returning = true; return; }
            // The approach still costs time and movement. Recheck each segment
            // against the living worker's own clearance. Never jump to a face.
            if (commuting && FollowMemory(ant, nest, random, here)) return;
            if (--reach < 0) { returning = true; return; }
            bool resume = backTo != 0;
            if (resume)
            {
                if (route.Count > backTo) { route.Pop(); return; }
                backTo = 0;
            }

            if (wall != 0)
            {
                if (ProbeWall(ant, nest, random, here)) return;
                // Only an empty worker can retreat from a side probe and try
                // the main route once. Budget the steps back to the turn too.
                if (!retried && !Carrying &&
                    turnStart > 1 && route.Count > turnStart && reach > route.Count - turnStart + 1)
                {
                    backTo = turnStart;
                    retried = true;
                    wall = lateral = 0;
                    ray = null;
                    nest.Retry();
                    route.Pop();
                }
                else returning = true;
                return;
            }

            // Start the bend just before the remembered impassable face.
            // A new return route may miss that spot entirely.
            if (route.Count > 1 && obstruction is Cell p && ant.Age < forgetAt && alongX * (p.X - here.X) + alongZ * (p.Z - here.Z) is >= 0 and <= 24 * Detail * Detail / Probes &&
                Math.Abs(alongX * (p.Z - here.Z) - alongZ * (p.X - here.X)) <= 4 * Detail * radius / Probes &&
                Math.Abs(here.Layer - p.Layer) <= radius + 3 * Detail)
            {
                obstruction = null;
                sweeps = 2 * Probes;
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
            int span = nest.Clearance(here, -1) + nest.Clearance(here, 1) + 1;
            int dx = (int)Math.Round(16 * Math.Cos(bearing)), dz = (int)Math.Round(16 * Math.Sin(bearing));
            int left = nest.SideSpace(here, dx, dz, -1);
            int right = nest.SideSpace(here, dx, dz, 1);
            int width = 1 + left + right;
            if (!start) span = Math.Min(span, width);
            // The open nursery alone says nothing about space beyond the passage.
            // After confinement, each roomy step reduces the urge to keep searching.
            if (clearanceCost > 0)
            {
                if (span <= NarrowSpan) reachedPassage = true;
                else if (reachedPassage && width >= 22 * Detail && (reach -= clearanceCost) < 0)
                {
                    returning = true;
                    return;
                }
            }
            var local = new ExcavationPerception(ant, nest, traffic, contactsOnly: true);
            double activation = activity.Observe(ant.Age, local.Touching, rules);
            if (!start && span <= NarrowSpan && local.Congested)
            {
                nest.RecordYield();
                returning = true;
                return;
            }
            double attraction = nest.Disturbance(here, tick, out Cell fresh);
            if (!start && !Carrying && !resume && local.Touching)
            {
                int clearance = 2 * Math.Min(left, right) + 1;
                double probability = rules.Widening(clearance, radius, activation, attraction);
                if (probability > 0 && random.NextDouble() < probability / Probes)
                {
                    int side = left == right ? (random.Next(2) == 0 ? -1 : 1) : left < right ? -1 : 1;
                    var flank = GalleryCell(here.Centre + side * (4 * Detail * Spacing) *
                        new Vector3((float)-Math.Sin(bearing), 0, (float)Math.Cos(bearing)));
                    // A passing bay is not a through route.
                    if (nest.StartCut(here, flank, radius, out var work))
                    {
                        widening = true;
                        BeginCut(ant, random, flank, work);
                        return;
                    }
                }
            }
            // A bud needs a run of close walls. Avoid forking again immediately
            // inside an existing chamber or at an occupied junction.
            bool canBud = confinedSteps >= 3 * Probes && span <= NarrowSpan;
            double strides = (route.Count - 1) / (double)Probes;
            double readiness = rules.SideReadiness(strides);
            bool branch = options > 0 && (start ? random.NextDouble() < .001 / Math.Pow(options, 5)
                : options == 1 && canBud && random.NextDouble() < rules.ExplorationTendency * readiness / Probes);
            Cell next;
            Vector3 point;
            if (options > 0 && !branch)
            {
                next = nest.Follow(here, options == 1 ? choice : rules.Preference(choice, here));
                if (options > 1 && attraction > .01 && random.NextDouble() < attraction)
                    for (int i = 0; i < options; i++)
                        if (nest.Follow(here, i).Equals(fresh)) { next = fresh; break; }
                if (options > 1 && rules.Descent > 0 && random.NextDouble() < rules.Descent)
                    for (int i = 0; i < options; i++)
                        if (nest.Follow(here, i).Layer > next.Layer) next = nest.Follow(here, i);
                point = next.Centre;
                FaceStep(here, next);
            }
            else
            {
                if (branch && !start) bearing += (random.Next(2) == 0 ? -1 : 1) * 1.15;
                bearing += (random.NextDouble() - .5) * .58 / Math.Sqrt(Probes);
                double turn = (random.NextDouble() * 2 - 1) / Math.Sqrt(Probes);
                if (turn < 0 && nest.Soil.Water(here.Centre) < .42) turn = 0;
                inclination = rules.Inclination(inclination, turn, branch);
                // Only collision and material queries snap to samples. Retain the
                // fractional displacement for the next turn and the return trip.
                float step = Advance / (float)Math.Sqrt(1 + inclination * inclination / 16);
                point = route.Peek() + step * new Vector3((float)Math.Cos(bearing),
                    (float)(-inclination / 4), (float)Math.Sin(bearing));
                next = GalleryCell(point);
                alongX = next.X - here.X;
                alongZ = next.Z - here.Z;
            }
            if (Visited(next)) { returning = true; return; }
            // A constriction can lead to a lateral search. Room resets the stimulus.
            if (span <= NarrowSpan) confinedSteps++;
            else
            {
                if (confinedSteps >= 4 * Probes) stepsToTurn = 3 * Probes;
                confinedSteps = 0;
            }
            if (stepsToTurn > 0) stepsToTurn--;
            if (!resume && !start && !Carrying)
            {
                if (rules.Chambers.Active &&
                    OpenNiche(ant, nest, random, here, activation, rules.Chambers.Outbound)) return;
                // Where paths meet, test a short ray around the junction.
                // Repeated visits can enlarge a turning space. Travelling the
                // entire ray without touching soil ends the probe empty.
                if (options > 1 && route.Count > 10 * Probes &&
                    random.NextDouble() < rules.JunctionInterest(strides, activation, attraction, width, radius))
                {
                    atFork = true;
                    wall = random.Next(2) == 0 ? -1 : 1;
                    lateral = 1;
                    sweeps = 5 * Probes;
                    bearing = 2 * Math.PI * random.NextDouble();
                    if (StartSideProbe(ant, nest, random, here)) return;
                    atFork = false;
                    wall = lateral = 0;
                }
                // Short repeated probes concentrate around workable patches.
                // Exposed walls are sensed at head height, on the side selected for this visit.
                int side = (choice & 1) == 0 ? -1 : 1;
                var flank = new Vector3((float)-Math.Sin(bearing), 0, (float)Math.Cos(bearing)) * side;
                int offset = 1 + nest.SideSpace(here, (int)Math.Round(16 * Math.Cos(bearing)),
                    (int)Math.Round(16 * Math.Sin(bearing)), side);
                double mm = offset * Spacing / WorldScale.Millimetre;
                if (mm <= 3 && (confinedSteps >= 4 * Probes || stepsToTurn > 0) && random.NextDouble() < .08 * readiness)
                {
                    var face = here.Centre + offset * Spacing * flank;
                    double stimulus = rules.LateralResponse(nest.Soil.Material(face).resistance, 2 * mm);
                    if (random.NextDouble() < stimulus)
                    {
                        lateral = side;
                        wall = random.Next(2) == 0 ? -1 : 1;
                        sweeps = 3 * Probes;
                        bearing += (random.NextDouble() - .5) * 1.3;
                        if (StartSideProbe(ant, nest, random, here)) return;
                        wall = lateral = 0;
                    }
                }
            }
            if (SoilFace.Passage(nest, here, next, radius))
            {
                nest.Trace(here, next);
                route.Push(point);
                return;
            }
            if (!TryCut(ant, nest, random, here, next, point)) returning = true;
        }

        private void FaceStep(Cell here, Cell next)
        {
            alongX = next.X - here.X;
            alongZ = next.Z - here.Z;
            double run = Math.Sqrt(alongX * alongX + alongZ * alongZ);
            inclination = Math.Clamp(4 * (next.Layer - here.Layer) / Math.Max(.5, run), -19, 19);
            if (run > 0) bearing = Math.Atan2(alongZ, alongX);
        }

        private bool FollowMemory(ColonyAnt ant, FoundingNest nest, Random random, Cell here)
        {
            bool arrived = route.Count == memory.Count;
            var point = arrived ? memory.Target : memory.Step(route.Count);
            var next = GalleryCell(point);
            if (!arrived && route.Count % 2 == 0 && --reach < 0)
            {
                memory = memory.Miss();
                commuting = false;
                returning = true;
                return true;
            }
            if (arrived)
            {
                commuting = false;
                revisited = true;
                nest.Revisit();
            }
            if (!SoilFace.Passage(nest, here, next, radius))
            {
                // A failed approach is forgotten gradually. Only try to bite
                // at the actual remembered face, under normal reservation rules.
                if (arrived && !Visited(next) && TryCut(ant, nest, random, here, next, point)) return true;
                if (!arrived) memory = memory.Miss();
                commuting = false;
                return false;
            }
            FaceStep(here, next);
            route.Push(point);
            return true;
        }

        private bool StartSideProbe(ColonyAnt ant, FoundingNest nest, Random random, Cell here)
        {
            int start = route.Count;
            if (!ProbeWall(ant, nest, random, here)) return false;
            turnStart = start;
            return true;
        }

        // A worker who found no room at the front turns to the walls on the way home.
        private bool TurnToNiche(ColonyAnt ant, FoundingNest nest, Random random, IReadOnlyList<ColonyAnt> traffic)
        {
            if (route.Count < 2 || ant.Energy < .30) return false;
            var point = route.Pop();
            var ahead = route.Peek() - point;
            route.Push(point);
            if (ahead.X != 0 || ahead.Z != 0) bearing = Math.Atan2(ahead.Z, ahead.X);
            double activation = activity.Observe(ant.Age,
                new ExcavationPerception(ant, nest, traffic, contactsOnly: true).Touching, nest.Rules);
            lateral = 0;
            retried = true;
            returning = false;
            if (OpenNiche(ant, nest, random, GalleryCell(point), activation, 1))
            {
                reach = Math.Max(reach, sweeps + 2 * Probes);
                return true;
            }
            returning = true;
            return false;
        }

        // Feel both side walls, then work outwards in a random direction. Every
        // visit ends at the first wall, so repeated visits round out a chamber.
        private bool OpenNiche(ColonyAnt ant, FoundingNest nest, Random random, Cell here,
            double activation, double share)
        {
            var response = nest.Rules.Chambers;
            const double unit = Spacing / WorldScale.Millimetre;
            int limit = (int)Math.Ceiling(response.Span / unit);
            int dx = (int)Math.Round(16 * Math.Cos(bearing)), dz = (int)Math.Round(16 * Math.Sin(bearing));
            double width = (1 + nest.SideSpace(here, dx, dz, -1, limit) + nest.SideSpace(here, dx, dz, 1, limit)) * unit;
            double passage = 2.5 * (2 * radius + 1) * unit;
            if (width >= 1.2 * passage) sinceRoom = 0;
            else sinceRoom++;
            // The surroundings of the nursery keep their shape.
            if (route.Count <= response.Interval * Probes) return false;
            double interest = share * response.Interest(width, passage, sinceRoom / (double)Probes, activation);
            if (random.NextDouble() >= interest / Probes) return false;
            // One place tends to be extended in one direction, which draws out a lobe.
            bool lobe = random.NextDouble() < response.Elongation;
            double around = 2 * Math.PI * (lobe
                ? Heading(here, nest.Rules) + .12 * (random.NextDouble() - .5) : random.NextDouble());
            double pitch = (2 * random.NextDouble() - 1) * response.Pitch;
            ray = new Vector3((float)(Math.Cos(around) * Math.Cos(pitch)), (float)Math.Sin(pitch),
                (float)(Math.Sin(around) * Math.Cos(pitch)));
            wall = 1;
            sweeps = 1 + (int)((lobe ? 1 : .5) * response.Span * WorldScale.Millimetre / Advance);
            if (StartSideProbe(ant, nest, random, here)) return true;
            ray = null;
            wall = 0;
            return false;
        }

        // Fraction of a turn, shared by all workers within the same 6 mm of depth.
        private static double Heading(Cell here, ExcavationRules rules) =>
            rules.Preference(0x2545f49, new Cell(0, here.Layer / (36 * Detail), 0)) / (double)int.MaxValue;

        private bool ProbeWall(ColonyAnt ant, FoundingNest nest, Random random, Cell here)
        {
            if (ray is Vector3 outward)
            {
                if (sweeps-- <= 0) return false;
                var ahead = route.Peek() + Advance * outward;
                var cell = GalleryCell(ahead);
                if (!SoilFace.Passage(nest, here, cell, radius)) return TryCut(ant, nest, random, here, cell, ahead);
                route.Push(ahead);
                return true;
            }
            if (lateral == 0 && nest.Clearance(here, wall) > WallReach) return false;
            if (sweeps-- <= 0) return false;
            int rise = lateral == 0 ? 4 : 2 + random.Next(-1, 2);
            if (lateral != 0 && sweeps < 2 * Probes)
                rise = Math.Max(1, rise - 2);
            if (atFork) rise = 1 + choice % 3;
            var point = route.Peek() + Advance * new Vector3((float)(-lateral * Math.Sin(bearing)),
                -wall * rise / 4f, (float)(lateral * Math.Cos(bearing)));
            var next = GalleryCell(point);
            if (SoilFace.Passage(nest, here, next, radius))
            {
                route.Push(point);
                return true;
            }
            return TryCut(ant, nest, random, here, next, point);
        }

        private bool TryCut(ColonyAnt ant, FoundingNest nest, Random random, Cell here, Cell face, Vector3 point)
        {
            if (nest.StartCut(here, face, radius, out var work, out Cell? blocked))
                return BeginCut(ant, random, face, work, point);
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
            sweeps = 2 * Probes;
            for (int i = 0; i < 2; i++, turn = -turn)
            {
                var other = new Cell(here.X - alongX / 2, here.Layer + turn * 5 * Detail, here.Z - alongZ / 2);
                if (Visited(other)) continue;
                if (SoilFace.Passage(nest, here, other, radius))
                {
                    lastTurn = wall = turn;
                    route.Push(other.Centre);
                    return true;
                }
                if (!nest.StartCut(here, other, radius, out var work)) continue;
                nest.RecordDeflection();
                lastTurn = wall = turn;
                return BeginCut(ant, random, other, work);
            }
            return false;
        }

        private bool BeginCut(ColonyAnt ant, Random random, Cell face, SoilFace work, Vector3? point = null)
        {
            goal = face;
            destination = point ?? face.Centre;
            front = work;
            ant.FaceSoil(front.Next.Centre);
            ant.Act(AntAction.Dig);
            if (!Carrying) capacity = PortionUnit * Math.Max(12, (int)(ant.Size * random.Next(36, 76)));
            cuts = 5;
            return true;
        }

        public void Interrupt(FoundingNest nest, Vector3 position)
        {
            if (front != null) nest.CancelCut(GalleryCell(route.Peek()));
            if (Carrying) nest.DropPortion(position, Mass);
            front = null;
            Mass = 0;
            tissue = null;
            route.Clear();
            returning = false;
        }
    }
}
