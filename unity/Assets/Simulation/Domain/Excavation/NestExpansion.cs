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
        private bool returning, widening, reachedPassage, inspectRim;
        private SoilFace front;
        private Cell goal;
        private bool successful, touching;
        private double activation;
        private int lastObservation, lastContact = -100;

        // Count one bout of close encounters, even if a neighbour remains
        // alongside for several steps. Remember the stimulus across trips.
        internal double ObserveContact(int age, bool contact)
        {
            activation *= Math.Pow(.5, (age - lastObservation) / 160.0);
            lastObservation = age;
            if (contact && !touching && age - lastContact >= 20)
            {
                activation = Math.Min(2, activation + 1);
                lastContact = age;
            }
            touching = contact;
            return activation;
        }

        private static int Nearby(ColonyAnt ant, FoundingNest nest, IReadOnlyList<ColonyAnt> traffic)
        {
            int count = 0;
            if (traffic != null)
                for (int i = 0; i < traffic.Count; i++)
                    if (traffic[i] != ant && nest.WithinReach(ant.Position, traffic[i].Position)) count++;
            return count;
        }

        private int capacity, clearanceCost;
        public int Mass { get; private set; }
        public bool Carrying => Mass > 0;
        public bool Busy => route.Count > 0 || returning;

        public void Consider(ColonyAnt ant, FoundingNest nest, int neighbours, Random random, bool contact = false)
        {
            var response = nest.Rules.Passage;
            double stimulus = response == null ? 0 : response.ContactGain * ObserveContact(ant.Age, contact);
            if (Busy || !nest.OpenedByWorker || ant.Load > 0 || ant.Energy < 0.38 ||
                ant.Age < restUntil || neighbours + stimulus < 2 + ant.Id % 3) return;
            restUntil = ant.Age + 90;
            double departure = random.NextDouble();
            if (departure > 0.81) return;
            double change = response == null ? .32 : successful ? 1 - response.Fidelity : .80;
            if (choice == 0 || random.NextDouble() < change) choice = random.Next(1, int.MaxValue);
            successful = widening = reachedPassage = false;
            var chamber = nest.Rules.Chamber;
            inspectRim = chamber != null && chamber.RimChance > 0 &&
                (chamber.ProbeSteps > 0 || neighbours <= chamber.MaxNeighbours);
            bearing = random.NextDouble() * 2 * Math.PI;
            alongX = alongZ = lateral = sweeps = 0;
            // Remember the departure stimulus until the first visit to the nursery.
            reach = neighbours + 1;
            clearanceCost = nest.Rules.SearchCost(neighbours);
            radius = (int)Math.Ceiling(ant.Size * 0.058f / Spacing) + ant.Id % 2 * Detail;
            confinedSteps = stepsToTurn = wall = 0;
            inclination = random.NextDouble() * 4 - 2;
            if (ant.Action == AntAction.Rest) ant.Act(AntAction.Explore);
            var recall = nest.Rules.Recall;
            commuting = recall != null && memory != null &&
                random.NextDouble() < memory.Confidence(ant.Age, recall);
            revisited = retried = false;
            turnStart = backTo = 0;
            atFork = false;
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
                    if (ant.Move(route.Peek(), Carrying ? 0.031f : 0.046f)) route.Pop();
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
                if (amount > 0 && nest.Rules.Passage != null) nest.MarkDisturbance(here, goal, tick);
                Mass += amount;
                if (amount > 0 && nest.Rules.Recall != null && route.Count <= 256)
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
            var descent = nest.Rules.Descent;
            if (route.Count == 1)
            {
                reach = Probes * Math.Min(descent == null ? 56 : 240, nest.Rules.StepsPerContact * reach);
                if (descent != null) inclination = 4 * Math.Tan(descent.Pitch);
            }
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
                if (nest.Rules.Recall?.Retry == true && !retried && !Carrying &&
                    turnStart > 1 && route.Count > turnStart && reach > route.Count - turnStart + 1)
                {
                    backTo = turnStart;
                    retried = true;
                    wall = lateral = 0;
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
            int span = nest.Clearance(here, -1) + nest.Clearance(here, 1) + 1;
            if (descent != null && !start)
            {
                int dx = (int)Math.Round(16 * Math.Cos(bearing)), dz = (int)Math.Round(16 * Math.Sin(bearing));
                int width = 1 + nest.SideSpace(here, dx, dz, -1) + nest.SideSpace(here, dx, dz, 1);
                span = Math.Min(span, width);
            }
            // The open nursery alone says nothing about space beyond the passage.
            // After confinement, each roomy step reduces the urge to keep searching.
            if (clearanceCost > 0)
            {
                if (span <= NarrowSpan) reachedPassage = true;
                else if (reachedPassage && (alongX != 0 || alongZ != 0))
                {
                    int width = 1 + nest.SideSpace(here, alongX, alongZ, -1) + nest.SideSpace(here, alongX, alongZ, 1);
                    if (width >= rules.RecessWidth * Detail) reach -= clearanceCost;
                    if (reach < 0) { returning = true; return; }
                }
            }
            var response = rules.Passage;
            Cell fresh = default;
            double attraction = 0;
            if (response != null)
            {
                int encounters = Nearby(ant, nest, traffic);
                ObserveContact(ant.Age, encounters > 0);
                // Give way in a passage, not in the open centre of the nursery.
                if (!start && span <= NarrowSpan && encounters >= response.CrowdLimit)
                {
                    nest.RecordYield();
                    returning = true;
                    return;
                }
                attraction = nest.Disturbance(here, tick, out fresh);
                if (!start && (alongX != 0 || alongZ != 0) && (activation > .01 || attraction > .01))
                {
                    int left = nest.SideSpace(here, alongX, alongZ, -1);
                    int right = nest.SideSpace(here, alongX, alongZ, 1);
                    // A close wall can impede passing on one side even when the
                    // opposite side opens into a chamber. Use the centred clearance.
                    int clearance = 2 * Math.Min(left, right) + 1;
                    double probability = response.Widening(clearance, radius, activation, attraction);
                    if (probability > 0 && random.NextDouble() < probability / Probes)
                    {
                        int side = left == right ? (random.Next(2) == 0 ? -1 : 1) : left < right ? -1 : 1;
                        // Lateral jaw reach is independent of the forward sampling interval.
                        var flank = GalleryCell(here.Centre + side * (4 * Detail * Spacing) *
                            new Vector3((float)-Math.Sin(bearing), 0, (float)Math.Cos(bearing)));
                        // Work only a reachable bite. Never add a through route
                        // for a shallow passing recess or tunnel into a root.
                        if (nest.StartCut(here, flank, radius, out var work))
                        {
                            widening = true;
                            BeginCut(ant, random, flank, work);
                            return;
                        }
                    }
                }
            }
            // Additional local ways out reduce the urge to look for more space.
            if (options > 1 && (reach -= rules.JunctionCost * (options - 1)) < 0)
            {
                returning = true;
                return;
            }
            // A bud needs a run of close walls. Avoid forking again immediately
            // inside an existing chamber or at an occupied junction.
            bool canBud = rules.LocalForks ? confinedSteps >= 3 * Probes && span <= NarrowSpan : route.Count > 23 * Probes;
            double readiness = descent?.SideReadiness((route.Count - 1) / (double)Probes) ?? 1;
            bool branch = options > 0 && (start ? random.NextDouble() < (descent?.DepartureFork ?? .32) / Math.Pow(options, rules.ForkPenalty)
                : options == 1 && canBud && random.NextDouble() < rules.BudChance * readiness / Probes);
            Cell next;
            Vector3 point;
            if (options > 0 && !branch)
            {
                next = nest.Follow(here, options == 1 ? choice : rules.Preference(choice, here));
                if (options > 1 && attraction > .01 && random.NextDouble() < attraction)
                    for (int i = 0; i < options; i++)
                        if (nest.Follow(here, i).Equals(fresh)) { next = fresh; break; }
                alongX = next.X - here.X;
                alongZ = next.Z - here.Z;
                point = next.Centre;
                inclination = Math.Clamp((next.Layer - here.Layer) * (double)Probes / Detail,
                    -rules.PitchLimit, rules.PitchLimit);
                if (descent != null)
                {
                    double run = Math.Sqrt(alongX * alongX + alongZ * alongZ);
                    inclination = Math.Clamp(4 * (next.Layer - here.Layer) / Math.Max(.5, run),
                        -rules.PitchLimit, rules.PitchLimit);
                    if (run > 0) bearing = Math.Atan2(alongZ, alongX);
                }
                else bearing = Math.Atan2(alongZ, alongX);
            }
            else
            {
                if (branch && !start) bearing += (random.Next(2) == 0 ? -1 : 1) * 1.15;
                bearing += (random.NextDouble() - .5) * (descent?.Spread ?? response?.AngularSpread ?? .55) / Math.Sqrt(Probes);
                double turn = (random.NextDouble() * 2 - 1) / Math.Sqrt(Probes);
                if (rules.LocalForks && turn < 0 && nest.Soil.Water(here.Centre) < .42) turn = 0;
                inclination = descent?.Inclination(inclination, turn, branch) ??
                    Math.Clamp(inclination + turn, -rules.PitchLimit, rules.PitchLimit);
                // Only collision and material queries snap to samples. Retain the
                // fractional displacement for the next turn and the return trip.
                float step = descent == null ? Advance : Advance / (float)Math.Sqrt(1 + inclination * inclination / 16);
                point = route.Peek() + step * new Vector3((float)Math.Cos(bearing),
                    (float)(-inclination / 4), (float)Math.Sin(bearing));
                next = GalleryCell(point);
                alongX = next.X - here.X;
                alongZ = next.Z - here.Z;
            }
            if (Visited(next)) { returning = true; return; }
            // Sample the first low rim once per trip. Repeated rolls would erode every neck.
            if (inspectRim && span <= NarrowSpan)
            {
                inspectRim = false;
                int steps = rules.Chamber.ProbeSteps;
                var ahead = new Cell(here.X + alongX * steps * Probes, here.Layer + (int)Math.Round(inclination * steps * Detail), here.Z + alongZ * steps * Probes);
                if ((steps == 0 || !SoilFace.Passage(nest, here, ahead, 0)) &&
                    random.NextDouble() < rules.Chamber.RimChance)
                {
                    lateral = random.Next(2) == 0 ? -1 : 1;
                    wall = random.Next(2) == 0 ? -1 : 1;
                    sweeps = 2 * Probes;
                    if (StartSideProbe(ant, nest, random, here)) return;
                    wall = lateral = 0;
                }
            }
            int opening = span;
            if (rules.Recall?.SenseWidth == true && (alongX != 0 || alongZ != 0) && confinedSteps >= 4 * Probes)
            {
                int width = 1 + nest.SideSpace(here, alongX, alongZ, -1) + nest.SideSpace(here, alongX, alongZ, 1);
                if (width >= rules.RecessWidth * Detail) opening = Math.Max(width, span);
            }
            bool turnAside = !resume && TurnsAside(opening, ant.Id, random, rules);
            if (descent?.Selective == true && !resume && !start && !Carrying)
            {
                // Where paths meet, test a short ray around the junction.
                // Repeated visits can enlarge a turning space. Travelling the
                // entire ray without touching soil ends the probe empty.
                if (options > 1 && descent.JunctionProbe > 0 && route.Count > 10 * Probes &&
                    random.NextDouble() < descent.JunctionProbe * readiness)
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
                turnAside = false;
                if (mm <= 3 && (confinedSteps >= 4 * Probes || stepsToTurn > 0) && random.NextDouble() < .08 * readiness)
                {
                    var face = here.Centre + offset * Spacing * flank;
                    double stimulus = descent.LateralResponse(nest.Soil.Material(face).resistance, 2 * mm);
                    if (random.NextDouble() < stimulus)
                    {
                        lateral = side;
                        wall = random.Next(2) == 0 ? -1 : 1;
                        sweeps = descent.SweepSteps * Probes;
                        bearing += (random.NextDouble() - .5) * 1.3;
                        if (StartSideProbe(ant, nest, random, here)) return;
                        wall = lateral = 0;
                    }
                }
            }
            if (turnAside)
            {
                wall = ChooseWall(nest, here, random);
                // Near a tall recess, spread work across the flanks rather
                // than repeatedly drilling straight into the roof or floor.
                lateral = opening > NarrowSpan ? (random.Next(2) == 0 ? -1 : 1) : random.Next(-1, 2);
                sweeps = 3 * Probes;
                if (rules.Chamber != null && opening > NarrowSpan && rules.Chamber.FanAngle > 0)
                {
                    bearing += (2 * random.NextDouble() - 1) * rules.Chamber.FanAngle;
                }
                if (descent != null)
                {
                    // Fan out from the side of a shaft, even where the ceiling
                    // is out of reach. Each trip can clear only its own load.
                    wall = random.Next(2) == 0 ? 1 : -1;
                    lateral = random.Next(2) == 0 ? 1 : -1;
                    bearing += (random.NextDouble() - .5) * 2.4;
                    sweeps = descent.SweepSteps * Probes;
                }
                if (wall != 0 && StartSideProbe(ant, nest, random, here)) return;
                wall = lateral = 0;
            }

            if (SoilFace.Passage(nest, here, next, radius))
            {
                nest.Trace(here, next);
                route.Push(point);
                return;
            }
            if (!TryCut(ant, nest, random, here, next, point)) returning = true;
        }

        // A transition from a tight passage to a recess encourages turning.
        // Prolonged confinement can also start a recess in an unworked wall.
        private bool TurnsAside(int span, int id, Random random, ExcavationRules rules)
        {
            if (stepsToTurn == 0 && span > 0 && span <= NarrowSpan) confinedSteps++;
            if ((confinedSteps >= 4 * Probes && span > NarrowSpan) ||
                (confinedSteps >= (7 + id % 8) * Probes && random.NextDouble() < 0.28 / Probes))
            {
                // Scatter turns around the opening rather than eroding its lip.
                if (random.NextDouble() < rules.RecessResponse)
                    stepsToTurn = Probes * (random.Next(1, 5) + (rules.Chamber?.ExtraSteps ?? 0));
                confinedSteps = 0;
            }
            if (span > NarrowSpan) confinedSteps = 0;
            return stepsToTurn > 0 && --stepsToTurn == 0;
        }

        private static int ChooseWall(FoundingNest nest, Cell here, Random random)
        {
            int up = nest.Clearance(here, -1), down = nest.Clearance(here, 1);
            int direction = random.Next(2) == 0 ? 1 : -1;
            if (up + down >= 38 * Detail) return 0;
            if (up > WallReach) return 1;
            if (down > WallReach) return -1;
            return direction;
        }

        private bool FollowMemory(ColonyAnt ant, FoundingNest nest, Random random, Cell here)
        {
            bool arrived = route.Count == memory.Count;
            var point = arrived ? memory.Target : memory.Step(route.Count);
            var next = GalleryCell(point);
            if (!arrived && route.Count % nest.Rules.Recall.StepsPerProbe == 0 && --reach < 0)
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
            alongX = next.X - here.X;
            alongZ = next.Z - here.Z;
            if (alongX != 0 || alongZ != 0) bearing = Math.Atan2(alongZ, alongX);
            inclination = Math.Clamp((next.Layer - here.Layer) * (double)Probes / Detail,
                -nest.Rules.PitchLimit, nest.Rules.PitchLimit);
            inspectRim = false;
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

        private bool ProbeWall(ColonyAnt ant, FoundingNest nest, Random random, Cell here)
        {
            var descent = nest.Rules.Descent;
            // Keep a root detour in contact with the wall, even in a steep shaft.
            if ((descent == null || (lateral == 0 && descent.JunctionProbe > 0)) &&
                nest.Clearance(here, wall) > WallReach) return false;
            if ((lateral != 0 || descent?.JunctionProbe > 0) && sweeps-- <= 0) return false;
            int rise = lateral == 0 ? 4 : nest.Rules.ShoulderRise + random.Next(-1, 2);
            if (lateral != 0 && nest.Rules.LocalForks && sweeps < 2 * Probes)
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
            if (nest.Rules.Descent?.JunctionProbe > 0) sweeps = 2 * Probes;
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
