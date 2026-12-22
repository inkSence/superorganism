using System.Numerics;
using System;
using System.Collections.Generic;
using Superorganism.Domain;

namespace Superorganism.Application
{
    public static class LiveColonyExperiments
    {
        private static readonly int[] GallerySeeds = { 17, 42, 73, 43, 49, 40, 41, 44, 45, 46, 47, 48 };

        // The interaction between older galleries and new clutches is rare
        // in a founding run. Keep this longer regression separately runnable.
        public static string VerifyNiches()
        {
            int total = 0, returns = 0;
            var noNiche = new List<int>();
            foreach (int seed in GallerySeeds)
            {
                var colony = new LiveColonySession();
                colony.Reset(seed);
                var placed = new HashSet<int>();
                var previous = new Dictionary<int, Vector3>();
                var carried = new HashSet<int>();
                int restored = 0;
                while (colony.Tick < 60000)
                {
                    colony.Step();
                    Require(colony.MaterialBalanced, "Excavated soil accounted for");
                    for (int i = 0; i < colony.BroodCount; i++)
                    {
                        var young = colony.Young(i);
                        if (young.CarrierId != 0)
                        {
                            carried.Add(young.Id);
                            continue;
                        }
                        if (carried.Remove(young.Id) && !young.InNiche && !young.Displaced)
                        {
                            Require(previous.TryGetValue(young.Id, out var pickup) && pickup == young.Position,
                                $"Unsuccessful relocation returns to the clutch, seed {seed}, brood {young.Id}");
                            restored++;
                        }
                        previous[young.Id] = young.Position;
                        if (!young.InNiche) continue;
                        placed.Add(young.Id);
                        try { CheckCocoonShelf(colony, young); }
                        catch (InvalidOperationException failure)
                        {
                            throw new InvalidOperationException($"Seed {seed}, tick {colony.Tick}, brood {young.Id}", failure);
                        }
                    }
                }
                Require(placed.Count + restored > 0 && colony.QueenAlive, $"No completed transport or queen loss, seed {seed}");
                if (placed.Count == 0) noNiche.Add(seed);
                returns += restored;
                total += placed.Count;
            }
            Require(total > 0 && returns > 0, "Exercise both deposition and an unsuccessful search");
            return $"{total} supported cocoons, {returns} returns to pickup in {GallerySeeds.Length} colonies through tick 60000, no deposition at [{string.Join(", ", noNiche)}]";
        }

        private static float Horizontal(Vector3 a, Vector3 b) =>
            new Vector2(a.X - b.X, a.Z - b.Z).Length();

        public static string Verify()
        {
            CheckNursing();
            CheckDevelopment();
            CheckLitter();
            CheckAphidTemperature();
            CheckQueenCrop();
            CheckReturnCrop();
            CheckSharing();
            CheckTrail();
            CheckSoil();
            CheckOpeningInterruption(false);
            CheckOpeningInterruption(true);
            CheckHost();
            CheckPassingOnStem();
            CheckRoots();
            CheckNestSoil();
            CheckPigmentation();
            var summaries = new List<string>();
            int first = 0, second = 0;
            foreach (int seed in GallerySeeds)
            {
                var pair = CheckTransportPair(seed);
                if (pair.first) first++;
                if (pair.second) second++;
            }
            Require(first + second > 0, "A nearby visitor can return displaced brood");
            summaries.Add($"Returned cocoons {first}/{GallerySeeds.Length} first, {second}/{GallerySeeds.Length} second");
            int sideEmergences = 0;
            int relayCount = 0;
            int probes = 0, turns = 0, recalls = 0;
            int forward = 0, backward = 0, broadChambers = 0;
            foreach (int seed in new[] { 17, 42, 73 })
            {
                var colony = new LiveColonySession();
                colony.Reset(seed);
                var hunting = new LiveColonySession { AphidPredation = true };
                hunting.Reset(seed);
                int seenPrey = 0, flyVisits = 0;
                int controlCount = 0, trialCount = 0, samples = 0;
                var received = new HashSet<int>();
                int exchanges = 0, relays = 0;
                void StepTrial(int tick)
                {
                    if (colony.WorkerExchanges != exchanges)
                    {
                        exchanges = colony.WorkerExchanges;
                        for (int j = 0; j < colony.WorkerCount; j++)
                        {
                            var ant = colony.Worker(j);
                            if (ant.Id != colony.LastDonorId) continue;
                            Require(ant.RecipientId != 0 && ant.CropFraction > 0, "Contact at first sip");
                            if (received.Contains(ant.Id)) relays++;
                            received.Add(ant.RecipientId);
                        }
                    }
                    if (received.Count > 0)
                        for (int j = 0; j < colony.WorkerCount; j++)
                        {
                            var ant = colony.Worker(j);
                            if (ant.CropFraction == 0) received.Remove(ant.Id);
                        }
                    int beforeHunt = hunting.Captures;
                    hunting.Step();
                    if (beforeHunt < hunting.Captures)
                    {
                        for (int i = 0; i < hunting.WorkerCount; i++)
                        {
                            var ant = hunting.Worker(i);
                            if (ant.PreyLength <= 0 || ant.Action != AntAction.Collect) continue;
                            Require(ant.Load > 0 && ant.Load <= .34 * ant.Size && ant.Food == SurfaceFood.Insect &&
                                ant.ActionTicks >= 8 && ant.SupportNormal.HasValue, "Prey remains with the visiting ant");
                            seenPrey++;
                        }
                    }
                    if (tick <= 5400 || (tick + 1) % LiveColonySession.TicksPerSurfaceDay != 0) return;
                    samples++;
                    for (int i = 0; i < colony.Surface.PatchCount; i++)
                    {
                        controlCount += colony.Surface.Observe(i).Aphids;
                        trialCount += hunting.Surface.Observe(i).Aphids;
                    }
                }
                var repeated = new LiveColonySession();
                repeated.Reset(seed);
                int sealedAt = 0, hatchAt = 0, openedAt = 0, deliveryAt = 0;
                var contacts = new HashSet<int>();
                int honeydewVisits = 0, additionalDrops = 0;
                int[] nectarPickups = new int[2];
                void ObserveNectar(LiveColonySession.AntView worker)
                {
                    if (worker.Action == AntAction.Collect && worker.Food == SurfaceFood.Nectar &&
                        worker.Load > 0 && worker.SupportNormal.HasValue)
                    {
                        int side = worker.SupportNormal.Value.X < 0 ? 0 : 1;
                        Require(worker.ActionTicks >= 5 && worker.ActionTicks <= 8 && Math.Abs(worker.Position.Y + .164f * worker.Size -
                            SurfaceExperiment.Nectary(side).Y) < .004f, "Nectar only after contact at the node");
                        if (worker.ActionTicks == 8) nectarPickups[side]++;
                    }
                }
                var partFilled = new HashSet<int>();
                int nearSupports = 0, centreSupports = 0, maxDrop = 0;
                double foundingReserve = colony.Reserves;
                Require(colony.WorkerCount == 0 && colony.BroodCount == 0, "Start with queen alone");
                for (int tick = 1; tick <= 8500; tick++)
                {
                    double priorSugar = colony.DeliveredSugar;
                    double priorFood = colony.FoodStock;
                    int priorFeeds = colony.WorkerFeeds;
                    int priorExchanges = colony.WorkerExchanges;
                    colony.Step();
                    repeated.Step();
                    StepTrial(tick);
                    if (tick % 10 == 0 && !colony.Opened)
                    for (int i = 0; i < colony.BroodCount; i++)
                    {
                        var p = colony.Young(i).Position;
                        int x = FoundingNest.Width / 2 + (int)Math.Round(p.X / FoundingNest.Spacing);
                        int y = (int)Math.Floor(-p.Y / FoundingNest.Spacing);
                        int z = FoundingNest.Slice + (int)Math.Round(p.Z / FoundingNest.Spacing);
                        Require(colony.IsAir(x, y, z) && !colony.IsAir(x, y + 1, z), "Clutch on exposed soil");
                        if (z == FoundingNest.Slice) { centreSupports++; continue; }
                        nearSupports++;
                        int drop = 0;
                        while (colony.IsAir(x, y + drop + 1, FoundingNest.Slice)) drop++;
                        maxDrop = Math.Max(maxDrop, drop);
                    }
                    Require(colony.MaterialBalanced, "Soil mass");
                    if (colony.WorkerExchanges > priorExchanges)
                    {
                        bool sharing = false;
                        for (int j = 0; j < colony.WorkerCount; j++)
                        {
                            var donor = colony.Worker(j);
                            if (donor.Id != colony.LastDonorId || !colony.TryShaftPartner(j, out var partner)) continue;
                            sharing = donor.RecipientId == partner.Id && partner.Id != 1 &&
                                donor.Action == AntAction.Share && partner.Action == AntAction.Share &&
                                (donor.Heading + partner.Heading).Length() < .001f &&
                                Math.Abs((donor.Position - partner.Position).Length() - .164f * (donor.Size + partner.Size)) <= .046f;
                        }
                        Require(sharing, "Worker exchange starts between facing partners within reach");
                    }
                    var queen = colony.Queen();
                    if (colony.DeferringEgg)
                        Require((queen.Action == AntAction.Rest || queen.Action == AntAction.Share) &&
                            colony.FoodStock + .15 * (colony.WorkerFeeds - priorFeeds) >= priorFood - 1e-8,
                            "The queen defers even an affordable egg while protecting meals");
                    if (colony.DeliveredSugar > priorSugar)
                        Require(queen.Action == AntAction.Share, "No feeding during brood care or laying");
                    if (colony.QueenDonorId != 0)
                    {
                        bool close = false;
                        for (int j = 0; j < colony.WorkerCount; j++)
                        {
                            var giver = colony.Worker(j);
                            if (giver.Id != colony.QueenDonorId) continue;
                            var offset = giver.Position - queen.Position;
                            offset.Y = 0;
                            close = giver.RecipientId == queen.Id && giver.Action == AntAction.Share &&
                                (giver.Heading + queen.Heading).Length() < .001f &&
                                (offset - .164f * (giver.Size + queen.Size) * queen.Heading).Length() < .004f;
                        }
                        Require(close, "Both ants face a common contact point within mouth reach");
                    }
                    Require(queen.Load + 1e-10 >= colony.DeliveredSugar - priorSugar,
                        "A new liquid donation goes into the queen's crop");
                    Require(colony.Energy >= 0 && colony.Energy <= 1 && (float)colony.Energy == queen.Energy &&
                        queen.CropFraction >= 0 && queen.CropFraction <= 1, "Separate energy and liquid stores");
                    Require(colony.Queen().Position == repeated.Queen().Position &&
                        colony.Hatched == repeated.Hatched && colony.Donations == repeated.Donations,
                        "Replay experiment with the same seed");
                    for (int i = 0; i < colony.WorkerCount; i++)
                    {
                        var worker = colony.Worker(i);
                        if (worker.Food == SurfaceFood.Insect && worker.Action == AntAction.Collect &&
                            worker.ActionTicks == 5)
                        {
                            bool reaching = false;
                            for (int patch = 0; patch < colony.Surface.PatchCount; patch++)
                            for (int site = 0; site < SurfaceExperiment.FallSites; site++)
                            {
                                var delta = SurfaceExperiment.PatchPosition(patch) + colony.Surface.FlyFeedingPoint(patch, site) - worker.Position;
                                reaching |= colony.Surface.TissueFraction(patch, site) > 0 &&
                                    Math.Abs(delta.Length() - .16f * worker.Size) < .004f &&
                                    System.Numerics.Vector3.Dot(worker.Heading, delta) > .99f * delta.Length();
                            }
                            Require(reaching, "Insect at the mandibles, clear of the body");
                            flyVisits++;
                        }
                        ObserveNectar(worker);
                        if (worker.AttendedId > 0)
                        {
                            Require(worker.SupportNormal.HasValue && worker.Action == AntAction.Collect,
                                "Aphid contact on the stem");
                            if (worker.ActionTicks == 4)
                                Require(colony.Surface.FindAphid(worker.FoodPatch, worker.AttendedId) is { } source &&
                                    source.Presented > source.Honeydew * .5 && source.Presented <= source.Honeydew,
                                    "The attended aphid presents its own honeydew");
                            contacts.Add(worker.Id);
                            if (worker.Load > 0) partFilled.Add(worker.Id);
                            else partFilled.Remove(worker.Id);
                        }
                        if (worker.Action != AntAction.Collect || worker.AttendedId > 0 ||
                            worker.Food != SurfaceFood.Honeydew || worker.Load <= 0)
                            continue;
                        Require(worker.ActionTicks >= 8 && contacts.Remove(worker.Id) && worker.Position.Y > 2,
                            "Honeydew only after a sustained visit");
                        if (partFilled.Remove(worker.Id)) additionalDrops++;
                        honeydewVisits++;
                    }
                    if (colony.Sealed && sealedAt == 0)
                    {
                        sealedAt = tick;
                        var loads = new HashSet<int>();
                        for (int i = 0; i < colony.SoilPile; i++) loads.Add(colony.SoilMass(i));
                        Require(colony.Queen().Position.Y < -2.5f && loads.Count > 3,
                            "Queen reached the chamber with varying portions");
                        CheckBalance(colony);
                    }
                    if (colony.Hatched > 0 && hatchAt == 0) hatchAt = tick;
                    if (colony.Opened && openedAt == 0) openedAt = tick;
                    if (colony.Donations > 0 && deliveryAt == 0) deliveryAt = tick;
                    if (colony.Sealed)
                        Require(colony.Queen().Position.Y < 0 && colony.Donations == 0, "Claustral phase");
                }

                Require(colony.HeatDeaths == 0, "No heat losses in the control");
                summaries.Add($"{seed} near/centre brood samples {nearSupports}/{centreSupports}, relief {maxDrop} cells");
                Require(honeydewVisits > 0 && additionalDrops > 0, "Foragers collect successive individual drops");
                summaries.Add($"{seed} additional drops {additionalDrops} of {honeydewVisits}");
                Require(nectarPickups[0] + nectarPickups[1] > 0, "Early nectar pickup");
                Require(sealedAt > 0 && hatchAt > sealedAt && openedAt >= hatchAt + 35 &&
                    deliveryAt > openedAt, "Founding milestones in order");
                Require(colony.Reserves < foundingReserve && colony.QueenAlive &&
                    colony.QueenFeeds > 0 && colony.WorkerFeeds > 0 && colony.DeliveredSugar > 0,
                    "Reserve depletion, shared brood care and food transfer");
                CheckHeat(seed, hatchAt, summaries);
                int before = colony.SoilPile;
                bool digging = false, hauling = false;
                var masses = new HashSet<int>();
                for (int tick = 8501; tick <= 18000; tick++)
                {
                    colony.Step();
                    StepTrial(tick);
                    Require(colony.MaterialBalanced, "Expansion soil mass");
                    for (int i = 0; i < colony.WorkerCount; i++)
                    {
                        var worker = colony.Worker(i);
                        ObserveNectar(worker);
                        digging |= worker.Action == AntAction.Dig;
                        if (worker.Soil && worker.Action == AntAction.CarrySoil)
                        {
                            hauling = true;
                            masses.Add(worker.Mass);
                        }
                        Require(!worker.Soil || worker.Load == 0, "Exclusive mandible load");
                    }
                }
                Require(nectarPickups[0] > 0 && nectarPickups[1] > 0, "Forage at both stipules");
                summaries.Add($"{seed} left/right nectar {nectarPickups[0]}/{nectarPickups[1]}");
                Require(digging && hauling && masses.Count > 1 && colony.SoilPile > before, "Worker excavation and deposition");
                CheckBalance(colony);
                int resting = 0, inspections = 0;
                var sectors = new HashSet<int>();
                var blades = new HashSet<int>();
                var lower = new HashSet<int>();
                var upper = new HashSet<int>();
                var scouts = new HashSet<int>();
                int returns = 0, stalkSamples = 0;
                var carried = new HashSet<int>();
                var placed = new Dictionary<int, Vector3>();
                int passing = 0, separated = 0, restingPairs = 0, clearPairs = 0;
                for (int tick = 18001; tick <= 36000; tick++)
                {
                    colony.Step();
                    StepTrial(tick);
                    Require(colony.MaterialBalanced, "Late excavation soil mass");
                    for (int i = 0; i < colony.BroodCount; i++)
                    {
                        var young = colony.Young(i);
                        if (young.CarrierId != 0)
                        {
                            bool matched = false;
                            for (int j = 0; j < colony.WorkerCount; j++)
                            {
                                var ant = colony.Worker(j);
                                if (ant.Id != young.CarrierId) continue;
                                matched = ant.Position == young.Position && ant.Action == AntAction.CarryBrood &&
                                    !ant.Soil && ant.Load == 0;
                            }
                            Require(matched && young.Stage == BroodStage.Pupa, "Exclusive cocoon carrier");
                            carried.Add(young.Id);
                        }
                        else if (young.InNiche && carried.Contains(young.Id))
                        {
                            placed[young.Id] = young.Position;
                            CheckCocoonShelf(colony, young);
                        }
                    }
                    if (tick % 20 != 0) continue;
                    for (int i = 0; i < colony.WorkerCount; i++)
                    {
                        var ant = colony.Worker(i);
                        if (ant.Action == AntAction.InspectRoot)
                        {
                            Require(ant.Contact.HasValue && ant.ActionTicks < 6 && ant.InPassage &&
                                (ant.Contact.Value - ant.Position).Length() < .18f,
                                "Probe only a local root from the passage");
                            inspections++;
                        }
                        if (ant.InPassage && ant.Action == AntAction.Rest)
                        {
                            var site = FoundingNest.GalleryCell(ant.Position);
                            int r = (int)Math.Floor(.058f * ant.Size / FoundingNest.Spacing);
                            Require(SphereFits(colony, site.X, site.Layer, site.Z, r),
                                "A resting worker fits inside the excavated gallery");
                            for (int j = 0; j < colony.WorkerCount; j++)
                            {
                                var visitor = colony.Worker(j);
                                if (!visitor.InPassage || visitor.Action != AntAction.Explore) continue;
                                var gap = visitor.Position - ant.Position;
                                if (Math.Abs(Vector3.Dot(gap, ant.Heading)) > .06f ||
                                    Math.Abs(gap.Y) > .07f || gap.LengthSquared() > .34f * .34f) continue;
                                restingPairs++;
                                if (Horizontal(visitor.Position, ant.Position) > .09f) clearPairs++;
                            }
                        }
                        if (!ant.InPassage && ant.Position.Y < -.32f && ant.Position.Y > -2.35f)
                        {
                            int column = FoundingNest.Width / 2 + (int)Math.Round(ant.Position.X / FoundingNest.Spacing);
                            int row = (int)(-ant.Position.Y / FoundingNest.Spacing);
                            Require(colony.IsAir(column, row, FoundingNest.Slice) &&
                                Math.Abs(ant.Position.Z) < FoundingNest.SliceDepth * .5f, "Stay in the open shaft");
                            for (int j = 0; j < i; j++)
                            {
                                var other = colony.Worker(j);
                                if (ant.Heading.Y * other.Heading.Y >= 0 ||
                                    Math.Abs(other.Position.Y - ant.Position.Y) >= .09f) continue;
                                passing++;
                                if ((ant.Position - other.Position).Length() >= .09f) separated++;
                            }
                        }
                        if (ant.SupportNormal is { } normal)
                        {
                            Require(Math.Abs(normal.Length() - 1) < .001f, "Unit plant support");
                            if (!ant.OnPetiole)
                            {
                                var plant = colony.Surface.Observe(ant.FoodPatch).Canopy;
                                var offset = ant.Position - SurfaceExperiment.PatchPosition(ant.FoodPatch) -
                                    plant.Centre(ant.Position.Y);
                                Require(Math.Abs(offset.Length() - plant.Radius(ant.Position.Y, normal)) < .005f,
                                    "Follow the growing stem without crossing the axis");
                                sectors.Add((int)((Math.PI + Math.Atan2(normal.Z, normal.X)) * 6 / Math.PI) % 12);
                            }
                            else if (ant.BladeProgress == 0)
                            {
                                var branch = colony.Surface.Observe(ant.FoodPatch).Canopy.At(ant.Leaf / 2);
                                var offset = ant.Position - SurfaceExperiment.PatchPosition(ant.FoodPatch) - branch.Base;
                                var axis = branch.Joint - branch.Base;
                                float t = System.Numerics.Vector3.Dot(offset, axis) / axis.LengthSquared();
                                // Exclude the overlapping shoot and the fork into two petiolules.
                                if (t >= .32f && t <= .93f)
                                {
                                    Require(Math.Abs((offset - t * axis).Length() - branch.Radius(t)) < .004f,
                                        "Contact follows the tapered petiole");
                                    stalkSamples++;
                                }
                            }
                            if (ant.BladeProgress > .2f && ant.BladeProgress < .8f)
                            {
                                Require(ant.Load == 0 && ant.OnPetiole && ant.Leaf >= 0 &&
                                    ant.Action == AntAction.Explore, "Scout returns without invented sugar");
                                scouts.Add(ant.Id);
                                blades.Add(ant.Leaf);
                                (ant.Underside ? lower : upper).Add(ant.Leaf);
                            }
                        }
                        else if (scouts.Remove(ant.Id)) returns++;
                        if (!ant.Hardened && placed.TryGetValue(ant.Id, out var shelf))
                        {
                            Require(ant.Position == shelf, "Emergence at deposition site");
                            placed.Remove(ant.Id);
                            sideEmergences++;
                        }
                        if (ant.Action == AntAction.Rest && Vector3.Distance(ant.Position, colony.Chamber) > .52f)
                        {
                            int x = LiveColonySession.SoilWidth / 2 + (int)Math.Round(ant.Position.X / LiveColonySession.SoilSpacing);
                            int y = (int)(-ant.Position.Y / LiveColonySession.SoilSpacing);
                            Require(colony.IsAir(x, y, FoundingNest.GalleryCell(ant.Position).Z), "Rest in an excavated cavity");
                            resting++;
                        }
                    }
                }
                CheckBalance(colony);
                int nearest = 0, farthest = 0;
                foreach (var run in colony.AirRuns())
                {
                    nearest = Math.Min(nearest, run.first);
                    farthest = Math.Max(farthest, run.last);
                }
                // An individual nest may extend only to one side of the shaft.
                forward = Math.Max(forward, farthest);
                backward = Math.Min(backward, nearest);
                Require(farthest - nearest > 100, "Excavation leaves the founding slice");
                summaries.Add($"{seed} depth cells {nearest}..{farthest}");
                Require(sectors.Count == 12 && blades.Count >= 8 && returns > 0, "Explore around the stem and return from leaves");
                Require(lower.Count >= 4 && upper.Count >= 4, "Both leaflet faces are explored");
                Require(stalkSamples > 0, "Sample live petiole crossings");
                summaries.Add($"{seed} petiole contacts {stalkSamples}");
                summaries.Add($"{seed} stem sectors {sectors.Count}, leaflets {blades.Count}, upper/lower {upper.Count}/{lower.Count}, observed returns {returns}");
                Require(resting > 0 && colony.QueenAlive, "Occupied side passages and surviving queen");
                Require(clearPairs * 2 > restingPairs, $"Workers step around resting bodies {seed} {clearPairs}/{restingPairs}");
                summaries.Add($"{seed} clear resting pairs {clearPairs}/{restingPairs}");
                Require(separated * 2 > passing, "Opposing workers usually pass on separate flanks");
                summaries.Add($"{seed} separated shaft samples {separated}/{passing}");
                Require(colony.MarkedReturns > 0 && colony.MarkedReturns < colony.SugarReturns,
                    "Both silent and recruiting sugar returns");
                Require(colony.WorkerExchanges > 0 && colony.SharedSugar > 0 && colony.TrailChoices > 0,
                    "Local exchanges and recruitment");
                int diameter = SideChamberDiameter(colony, out double alignment);
                Require(alignment < .8, $"Excavation concentrated on world axes {seed} {alignment:P1}");
                var front = VisitFront(seed, 4);
                Require(front.early > front.late && VisitFront(seed, 0).total == 0, "Space and contact feedback");
                Require(flyVisits > 0 && hunting.Captures > 0 && hunting.Captures == seenPrey &&
                    colony.Captures == 0, $"Optional predation {seed} fly {flyVisits}, captures {hunting.Captures}, seen {seenPrey}");
                Require(hunting.QueenAlive && hunting.DeliveredProtein > 0 && colony.DeliveredProtein > 0 &&
                    trialCount > 0 && trialCount < controlCount, "Paired aphid occupancy and protein returns");
                Require(colony.RootContacts >= colony.RootTurns, "Deflection follows root contact");
                probes += inspections;
                turns += colony.RootTurns;
                recalls += colony.RememberedTurns;
                for (int i = 0; i < colony.Surface.PatchCount; i++)
                for (int y = 0; y < FoundingNest.Layers; y++)
                {
                    float depth = (y + .5f) * FoundingNest.Spacing / WorldScale.Millimetre;
                    var sample = colony.Surface.RootSample(i, 0, depth);
                    var centre = SurfaceExperiment.PatchPosition(i) + sample.point;
                    for (int x = 0; x < FoundingNest.Width; x++)
                    {
                        var cell = new FoundingNest.Cell(x, y, (int)Math.Round(centre.Z / FoundingNest.Spacing));
                        if (System.Numerics.Vector3.DistanceSquared(cell.Centre, centre) < sample.radius * sample.radius)
                            Require(!colony.IsAir(x, y, cell.Z), "Taproot core remains intact");
                    }
                }
                relayCount += relays;
                summaries.Add($"{seed} onward transfers {relays}");
                summaries.Add($"{seed} inspection samples {inspections}, rooted grips {colony.RootGrips}, recalled {colony.RememberedTurns}, turns {colony.RootTurns}/{colony.RootContacts}, prey trial {seenPrey}/{hunting.Captures}, aphids {trialCount}/{controlCount} in {samples} samples, carried {carried.Count}, shares {colony.WorkerExchanges}, cues {colony.TrailChoices}, resting samples {resting}, honeydew pickups {honeydewVisits}, pile {colony.SoilPile}, side diameter {diameter} samples, axis share {alignment:P1}, cuts per 60 visits {front.early}/{front.late}, sealed {sealedAt}, hatch {hatchAt}, opened {openedAt}, fed {deliveryAt}");
                // A vertical advance can precede widening. Measure the same
                // mature nest age across all three seeds, including late failures.
                while (colony.Tick < 60000)
                {
                    colony.Step();
                    Require(colony.MaterialBalanced && colony.QueenAlive, $"Late chamber growth {seed}");
                }
                CheckBalance(colony);
                int matureDiameter = SideChamberDiameter(colony, out _);
                int niches = ChamberSurvey.Count(colony);
                Require(niches > 0, $"No widening at tick 60000, seed {seed}");
                if (matureDiameter >= 27) broadChambers++;
                summaries.Add($"{seed} tick 60000, niches {niches}, separate chamber diameter {matureDiameter} samples");
            }

            Require(broadChambers >= 2, "Median side chamber fits a 27-sample sphere");
            Require(backward < -60 && forward > 60, "Workers expand in both depth directions across trials");
            // A meandering gallery can miss the taproot altogether.
            Require(probes > 0 && turns > 0 && recalls > 0,
                $"Probe and avoid roots across the trials {probes}/{turns}/{recalls}");
            Require(sideEmergences > 0, "Cocoons carried to excavated chambers and emerged there");
            Require(relayCount > 0, "Workers redistribute sugar without refilling at a plant");
            summaries.Add($"Side emergences {sideEmergences}");
            var warm = new LiveColonySession();
            var cool = new LiveColonySession { Temperature = ThermalRegime.Cool };
            var dry = new LiveColonySession { Climate = Climate.Dry };
            for (int i = 0; i < 8500; i++)
            {
                warm.Step();
                cool.Step();
                dry.Step();
                if (warm.Hatched == 1) Require(cool.Hatched == 0, "Cooling delayed first emergence");
            }
            Require(dry.DeliveredSugar < warm.DeliveredSugar && dry.Surface.Observe(1).Moisture == 0,
                "Surface drought constrains sugar collection");

            var removal = new LiveColonySession();
            while (removal.Tick < 9000 && removal.QueenSupport <= 0) removal.Step();
            int queenFeeds = removal.QueenFeeds;
            double priorSupport = removal.QueenSupport;
            removal.RemoveWorkers();
            Require(removal.WorkerCount == 0 && removal.MaterialBalanced, "Worker removal");
            for (int i = 0; i < 160; i++)
            {
                removal.Step();
                removal.RemoveWorkers(); // Keep newly emerged workers out of the isolation trial.
            }
            Require(removal.QueenFeeds > queenFeeds && removal.QueenSupport < priorSupport,
                "Queen resumed feeding after worker loss");
            return string.Join(" | ", summaries) +
                $" | seasonal sugar {warm.DeliveredSugar:F3} vs drought {dry.DeliveredSugar:F3}";
        }


        // Keep horizontal axis bias separate from 3D distance to the nursery.
        // A deeper chamber can be directly underneath the queen.
        internal static int SideChamberDiameter(LiveColonySession colony, out double alignment)
        {
            int origin = FoundingNest.GalleryCell(colony.Chamber).X;
            int total = 0, axial = 0, radius = 0;
            var connected = WideRegion();
            foreach (var (x, row, first, last) in colony.AirRuns())
            for (int z = first; z <= last; z++)
            {
                int dx = x - origin;
                int dy = row - FoundingNest.ChamberCentre;
                if (OutsideNursery(dx, 0, z))
                {
                    total++;
                    if (Math.Min(Math.Abs(dx), Math.Abs(z)) <= 10 * FoundingNest.Detail) axial++;
                }
                if (!OutsideNursery(dx, dy, z)) continue;
                int r = Math.Max(12 * FoundingNest.Detail, radius + 1);
                if (!colony.IsAir(x, row - r, z) || !colony.IsAir(x, row + r, z) ||
                    !colony.IsAir(x - r, row, z) || !colony.IsAir(x + r, row, z) ||
                    !colony.IsAir(x, row, z - r) || !colony.IsAir(x, row, z + r)) continue;
                if (connected.Contains((x, row, z)) || !SphereFits(colony, x, row, z, r)) continue;
                radius = r;
                while (SphereFits(colony, x, row, z, radius + 1)) radius++;
            }
            alignment = axial / (double)Math.Max(1, total);
            return radius == 0 ? 0 : radius * 2 / FoundingNest.Detail + 1;

            HashSet<(int, int, int)> WideRegion()
            {
                // Reachable centres must fit in all three dimensions. A tall,
                // narrow shaft no longer merges two otherwise separate rooms.
                var seen = new HashSet<(int, int, int)>();
                var pending = new Stack<(int, int, int)>();
                pending.Push((origin, FoundingNest.ChamberCentre, 0));
                while (pending.Count > 0)
                {
                    var (u, y, v) = pending.Pop();
                    if (seen.Contains((u, y, v)) || !ChamberSurvey.Clearance(colony,
                        new FoundingNest.Cell(u, y, v), 9 * FoundingNest.Detail)) continue;
                    seen.Add((u, y, v));
                    pending.Push((u + 1, y, v));
                    pending.Push((u - 1, y, v));
                    pending.Push((u, y + 1, v));
                    pending.Push((u, y - 1, v));
                    pending.Push((u, y, v + 1));
                    pending.Push((u, y, v - 1));
                }
                return seen;
            }
        }

        internal static bool OutsideNursery(int dx, int dy, int dz) =>
            dx * dx + dy * dy + dz * dz > 2500 * FoundingNest.Detail * FoundingNest.Detail;

        private static bool SphereFits(LiveColonySession colony, int x, int y, int z, int radius)
        {
            for (int dx = -radius; dx <= radius; dx++)
            for (int dy = -radius; dy <= radius; dy++)
            {
                int square = radius * radius - dx * dx - dy * dy;
                if (square < 0) continue;
                int extent = (int)Math.Sqrt(square);
                for (int dz = -extent; dz <= extent; dz++)
                    if (!colony.IsAir(x + dx, y + dy, z + dz)) return false;
            }
            return true;
        }

        private static void CheckNursing()
        {
            var origin = System.Numerics.Vector3.Zero;
            var young = new Brood(2, origin);
            var neighbour = new Brood(3, origin);
            for (int i = 0; i < 160; i++)
            {
                young.Develop(ThermalRegime.Temperate);
                neighbour.Develop(ThermalRegime.Temperate);
            }
            Require(young.Approach(4, 1) && young.Visitor(1) == 4 &&
                !young.Approach(5, 1) && !young.Approach(5, 2), "One mouth, one nurse");
            Require(young.Visitor(2) == 0 && young.Approach(5, 3), "Abandoned approach releases larva");
            foreach (var ant in new[] { new ColonyAnt(1, origin, 1.65f), new ColonyAnt(4, origin, .88f) })
            {
                bool ready = false;
                for (int i = 0; i < 22 && !ready; i++)
                {
                    ant.BeginStep();
                    ready = ant.Nurse(young, origin, ant.Id * 30 + i);
                    if (ant.Moving) Require(!ready && ant.NursingPoint == null, "No feeding while approaching");
                }
                var jaws = ant.Position + .164f * ant.Size * ant.Heading;
                Require(ready && ant.NursingPoint == young.Mouth &&
                    System.Numerics.Vector3.Distance(jaws, young.Mouth) < .01f, "Jaws at larval mouth");
                ant.BeginStep();
                Require(!ant.Nurse(neighbour, origin, ant.Id * 30 + 22), "New larva needs fresh contact");
                ant.Act(AntAction.Rest);
                Require(ant.NursingPoint == null, "Contact ends with nursing");
            }
        }

        private static void CheckDevelopment()
        {
            var position = System.Numerics.Vector3.Zero;
            var young = new Brood(1, position);
            var wellFed = new Brood(2, position);
            var carrier = new ColonyAnt(3, position, 1);
            var rival = new ColonyAnt(4, position, 1);
            for (int i = 0; i < 160; i++)
            {
                young.Develop(ThermalRegime.Temperate);
                wellFed.Develop(ThermalRegime.Temperate);
                carrier.Metabolize();
                rival.Metabolize();
            }
            var warmMeal = new Brood(5, position);
            var coolMeal = new Brood(6, position);
            foreach (var larva in new[] { warmMeal, coolMeal })
            {
                for (int i = 0; i < 160; i++) larva.Develop(ThermalRegime.Temperate);
                larva.Feed(.12);
                larva.Feed(.12);
                Require(!larva.NeedsCare && !larva.Approach(3, 1) && larva.Nutrition == .12,
                    "No second meal during satiety");
            }
            for (int i = 0; i < 55; i++)
            {
                warmMeal.Develop(ThermalRegime.Hot);
                coolMeal.Develop(ThermalRegime.Cool);
            }
            Require(warmMeal.NeedsCare && !coolMeal.NeedsCare && warmMeal.Nutrition == coolMeal.Nutrition,
                "Hunger returns faster in warmth without losing accumulated nutrition");
            carrier.RememberFeeding(coolMeal);
            Require(carrier.RemainWithBrood(true) && carrier.RestingBy == coolMeal.Id &&
                carrier.NursingPoint == null, "A young attendant stays without simulating another meal");
            Require(!carrier.RemainWithBrood(false) && carrier.RestingBy == 0,
                "Empty supplies release the attendant");
            carrier.RememberFeeding(coolMeal);
            for (int i = 0; i < 80; i++) carrier.Metabolize();
            Require(!carrier.RemainWithBrood(true), "Nursing attendance expires");
            Require(!young.PickUp(carrier), "No larval relocation");
            young.Feed(.36);
            wellFed.Feed(.45);
            for (int i = 0; i < 330; i++)
            {
                young.Develop(ThermalRegime.Temperate);
                wellFed.Develop(ThermalRegime.Temperate);
                if (i == 200) Require(young.Length < wellFed.Length, "Feeding affects larval growth");
            }
            Require(young.Length < wellFed.Length && Math.Abs(wellFed.Length / WorldScale.Millimetre - 3.04f) < .001f,
                "Pupal size reflects larval provisioning");
            Require(young.AdultSize < wellFed.AdultSize && young.PickUp(carrier) && !young.PickUp(rival),
                "Nutrition changes size and only one worker carries a cocoon");
            carrier.Move(System.Numerics.Vector3.UnitX, .04f);
            for (int i = 0; i < 300; i++) young.Develop(ThermalRegime.Temperate);
            Require(young.Position == carrier.Position && young.Stage == BroodStage.Pupa && young.Progress == 1,
                "No emergence in transit");
            young.SetDown(carrier, carrier.Position, null);
            young.Develop(ThermalRegime.Temperate);
            var adult = young.Emerge();
            for (int i = 0; i < 300; i++) wellFed.Develop(ThermalRegime.Temperate);
            var larger = wellFed.Emerge();
            Require(Math.Abs(adult.Energy - .8) < 1e-8 && larger.Energy == 1 && adult.Load == 0 &&
                adult.Size < larger.Size, "Callows inherit condition and have empty crops");
            bool duplicate = false;
            try { young.Emerge(); } catch (InvalidOperationException) { duplicate = true; }
            Require(duplicate, "Only one adult can emerge from a cocoon");
            Require(adult.Id == young.Id && adult.Position == carrier.Position, "Identity and location survive transport");
        }

        private static void CheckQueenCrop()
        {
            var fasting = new ColonyAnt(1, System.Numerics.Vector3.Zero, 1.65f, .30);
            fasting.Act(AntAction.Rest);
            for (int tick = 0; tick < 1000; tick++) fasting.MetabolizeQueen(true, 0);
            Require(fasting.NeedsRecovery(0) && fasting.Energy > 0 && fasting.Energy < .20,
                "Resting at low reserves slows depletion without generating energy");
            fasting.Receive(SurfaceFood.Nectar, .1);
            Require(!fasting.NeedsRecovery(0), "Receiving liquid interrupts fasting");
            for (int tick = 0; tick < 2000; tick++) fasting.MetabolizeQueen(true, 0);
            Require(fasting.Energy == 0, "Rest cannot sustain a queen indefinitely");
            var queen = new ColonyAnt(1, System.Numerics.Vector3.Zero, 1.65f, .62);
            Require(!FoundingColony.EnoughForClutch(.22, 0, 0) &&
                FoundingColony.EnoughForClutch(.4, 0, 0) &&
                !FoundingColony.EnoughForClutch(.4, .30, 0) &&
                FoundingColony.EnoughForClutch(.4, .30, 1),
                "A first meal and unmet nursing demand limit laying, local help softens inhibition");
            Require(!queen.CanInvestInEgg(0, 126) && queen.CanInvestInEgg(.15, 126),
                "Reserves cover egg costs and maintenance between clutches");
            queen.Receive(SurfaceFood.Honeydew, .16);
            Require(queen.Energy == .62 && queen.AvailableFor(SurfaceFood.Nectar) == 0,
                "Liquid does not immediately raise energy or change source");
            double fat = queen.MetabolizeQueen(true, .6);
            Require(fat == 0 && queen.Load > 0 && queen.Load < .16 &&
                Math.Abs(queen.Energy + .8 * queen.Load - (.62 + .8 * .16 - .00055)) < 1e-10,
                "Slow intake conserves the ration after basal costs");
            queen.Receive(SurfaceFood.Honeydew, queen.AvailableFor(SurfaceFood.Honeydew));
            for (int tick = 0; tick < 160; tick++) queen.MetabolizeQueen(true, 0);
            Require(Math.Abs(queen.Energy - .90) < 1e-10 && queen.Load > 0, "Surplus stays in the crop");
            queen.Give(queen.Load);
            queen.SpendEnergy(.5);
            Require(queen.MetabolizeQueen(true, .001) == .001, "Only the remaining tissue can be used");
            var courier = new ColonyAnt(2, System.Numerics.Vector3.UnitX * .435f, 1);
            courier.Receive(SurfaceFood.Nectar, .24);
            queen.Act(AntAction.Care);
            Require(!courier.OfferToQueen(queen), "The queen cannot feed and tend brood together");
            queen.Act(AntAction.Rest);
            Require(courier.OfferToQueen(queen), "A resting queen accepts close contact");
            double before = queen.Energy;
            for (int i = 1; i <= 6; i++)
            {
                courier.Metabolize();
                double sip = courier.Share(out bool started);
                Require((i <= 4 ? sip == 0 : sip > 0) && started == (i == 5), "Contact precedes flow");
            }
            queen.EndExchange();
            Require(courier.Partner == null && Math.Abs(queen.Load - .12) < 1e-10 &&
                Math.Abs(courier.Load - .12) < 1e-10 && queen.Energy == before,
                "Interrupted transfer preserves both crops without a metabolic burst");
        }

        private static void CheckReturnCrop()
        {
            foreach (var food in new[] { SurfaceFood.Nectar, SurfaceFood.Honeydew, SurfaceFood.Insect })
            {
                var worker = new ColonyAnt(2, System.Numerics.Vector3.Zero, 1, .00001);
                worker.Visit(0, food, 0);
                if (food != SurfaceFood.Insect) worker.Cling(System.Numerics.Vector3.UnitX);
                worker.LeaveSource(.05);
                Require(worker.Load == .05 && worker.Energy == .00001, "Leaving food cannot instantly refill energy");
                worker.Act(AntAction.Return);
                worker.Move(System.Numerics.Vector3.UnitY, .01f);
                worker.Metabolize();
                if (food == SurfaceFood.Insect)
                    Require(worker.Energy == 0 && worker.Load == .05, "Solid prey cannot fuel a worker in transit");
                else
                    Require(worker.Energy > 0 && worker.Load > .046 && worker.Load < .05 &&
                        Math.Abs(worker.Energy + .8 * worker.Load - (.00001 + .8 * .05 - .000112)) < 1e-10,
                        "A bounded crop draw fuels a step without creating energy");
            }
        }

        private static void CheckSharing()
        {
            var donor = new ColonyAnt(2, System.Numerics.Vector3.UnitY * .33f, 1);
            var recipient = new ColonyAnt(3, System.Numerics.Vector3.Zero, 1);
            for (int i = 0; i < 100; i++) { donor.Metabolize(); recipient.Metabolize(); }
            recipient.Act(AntAction.Explore);
            donor.Receive(SurfaceFood.Nectar, .25);
            Require(!donor.OfferTo(recipient), "A satiated worker declines");
            for (int i = 0; i < 12; i++) recipient.PayForDigging(1);
            Require(donor.OfferTo(recipient), "Hungry nestmate accepts");
            donor.EndExchange();
            Require(recipient.Partner == null && donor.Load == .25, "No debit on interruption");
            for (int i = 0; i < 100; i++) donor.Metabolize();
            recipient.Act(AntAction.Explore);
            Require(donor.OfferTo(recipient), "Contact resumes");
            double prior = recipient.Energy;
            double transferred = 0;
            int starts = 0;
            for (int i = 1; i <= 8; i++)
            {
                donor.Metabolize();
                double sip = donor.Share(out bool started);
                if (started) starts++;
                Require(i <= 4 ? sip == 0 : sip > 0, "Contact precedes flow");
                transferred += sip;
                Require(donor.Share(out _) == 0 && recipient.Share(out _) == 0,
                    "Only one debit per step, even when both partners act");
                Require(Math.Abs((recipient.Energy - prior) / .8 + recipient.Load - transferred) < 1e-10 &&
                    Math.Abs(donor.Load + transferred - .25) < 1e-10, "Each sip balances");
                Require(recipient.Energy == prior, "Releasing contact cannot digest a meal");
            }
            Require(starts == 1 && Math.Abs(transferred - .25 * .46) < 1e-10 &&
                donor.Partner == null && recipient.Partner == null, "One exchange, four sips");
            Require(recipient.Sugary && recipient.Food == SurfaceFood.Nectar && !recipient.CanOffer,
                "The receiver retains the source and pauses before redistribution");
            var third = new ColonyAnt(4, -System.Numerics.Vector3.UnitY * .33f, 1, .5);
            for (int i = 0; i < 100; i++) { donor.Metabolize(); recipient.Metabolize(); third.Metabolize(); }
            third.Act(AntAction.Explore);
            Require(recipient.OfferTo(third), "Recipient can become a donor");
            double stored = recipient.Load, hungry = third.Energy;
            for (int i = 0; i < 8; i++) { recipient.Metabolize(); recipient.Share(out _); }
            Require(third.Energy == hungry && third.Sugary, "The second receiver stores the ration");
            double ration = third.Load;
            third.Metabolize();
            Require(Math.Abs(ration - third.Load - .0035) < 1e-10 &&
                Math.Abs((third.Energy - hungry + .000064) / .8 + third.Load + recipient.Load - stored) < 1e-10,
                "The two crops and metabolic costs balance after one step");
            recipient.Give(recipient.Load);
            recipient.PayForDigging(4);
            recipient.Act(AntAction.Explore);
            Require(donor.OfferTo(recipient), "New exchange after recovery");
            double remaining = donor.Load;
            for (int i = 0; i < 5; i++) { donor.Metabolize(); donor.Share(out _); }
            recipient.EndExchange();
            double partial = recipient.Load;
            Require(Math.Abs(partial + donor.Load - remaining) < 1e-10, "No sudden uptake on interruption");
            recipient.Metabolize();
            Require(Math.Abs(partial - recipient.Load - .0035) < 1e-10, "Partial meals pass gradually");
            recipient.KeepDeclinedSugar();
            Require(Math.Abs(partial - recipient.Load - .0035) < 1e-10, "Refusal cannot digest a meal");
            recipient.Metabolize();
            Require(Math.Abs(partial - recipient.Load - .007) < 1e-10, "Declined sugar passes gradually");
            donor.Metabolize();
            Require(donor.Load < remaining && donor.Load > remaining * .54 &&
                donor.Share(out _) == 0 && donor.Partner == null, "Interruption preserves partial flow");
            var small = new ColonyAnt(5, System.Numerics.Vector3.Zero, .8f);
            small.Receive(SurfaceFood.Honeydew, small.Capacity);
            try { small.Receive(SurfaceFood.Honeydew, .001); }
            catch (ArgumentOutOfRangeException) { Require(small.CropFraction == 1, "Full crop preserved"); return; }
            throw new InvalidOperationException("Crop overflow accepted");
        }

        private static void CheckTrail()
        {
            var light = new ForagingTrail();
            var busy = new ForagingTrail();
            var selective = new ColonyAnt(2, default, 1);
            var willing = new ColonyAnt(3, default, 1);
            selective.Receive(SurfaceFood.Nectar, selective.Capacity * .5);
            willing.Receive(SurfaceFood.Honeydew, willing.Capacity * .5);
            Require(!selective.MarkReturn(light, 99, 0) && willing.MarkReturn(light, 100, 0) &&
                !willing.MarkReturn(light, 101, 0), "Individual thresholds, no repeated marking while stationary");
            selective.Receive(SurfaceFood.Nectar, selective.Capacity * .5);
            var full = new ForagingTrail();
            Require(selective.MarkReturn(full, 100, 0) && full.Sample(default, 100) == light.Sample(default, 100),
                "Above threshold a larger load does not increase dose");
            busy.Mark(default, 100, 3);
            Require(light.Sample(default, 100) > busy.Sample(default, 100) && light.Sample(System.Numerics.Vector3.UnitZ * .5f, 100) == 0,
                "Crowding limits local trail reinforcement");
            for (int i = 0; i < 50; i++) light.Mark(default, 100, 0);
            Require(light.Sample(default, 100) <= 1 && light.Sample(default, 100) > light.Sample(default, 200) &&
                light.Sample(default, 700) == 0, "Trail saturation and decay");
        }

        private static void CheckPigmentation()
        {
            var worker = new ColonyAnt(2, System.Numerics.Vector3.Zero, 1);
            Require(new LiveColonySession().Queen().Pigmentation == 1 && worker.Pigmentation == 0,
                "Foundress and newly emerged worker have different cuticle maturity");
            for (int age = 1; age <= LiveColonySession.TicksPerSurfaceDay * 4; age++)
            {
                float before = worker.Pigmentation;
                worker.Metabolize();
                Require(worker.Pigmentation >= before && worker.Pigmentation - before < .01f &&
                    worker.Pigmentation <= 1, "Cuticle darkens gradually and stays pigmented");
                if (age == 36) Require(worker.Active && worker.Pigmentation > 0 && worker.Pigmentation < 1,
                    "Movement starts before pigmentation is complete");
            }
            Require(worker.Pigmentation == 1 && worker.Size == 1, "Tanning finishes without adult growth");

            var nest = OpenNest();
            var mother = new ColonyAnt(1, nest.Chamber, 1.65f);
            var callow = new ColonyAnt(3, System.Numerics.Vector3.Zero, 1);
            var far = new ColonyAnt(4, System.Numerics.Vector3.UnitX, 1);
            var near = new ColonyAnt(5, System.Numerics.Vector3.UnitX * .34f, 1);
            far.Receive(SurfaceFood.Nectar, .19);
            for (int i = 0; i < 240; i++) callow.Metabolize();
            Require(!callow.WaitForForagers(new[] { far, near }, nest, mother), "Only nearby deliveries delay a first trip");
            near.Receive(SurfaceFood.Insect, .16);
            Require(callow.WaitForForagers(new[] { near }, nest, mother) && callow.Action == AntAction.Rest,
                "A provisioned young worker stays inside");
            near.Give(1);
            for (int i = 0; i < 160; i++) callow.Metabolize();
            Require(callow.WaitForForagers(new[] { near }, nest, mother), "Local delivery memory survives unloading");
            for (int i = 0; i < 80; i++) callow.Metabolize();
            Require(!callow.WaitForForagers(new[] { near }, nest, mother), "A gap in deliveries allows early foraging");
            near.Receive(SurfaceFood.Nectar, .11);
            Require(!worker.WaitForForagers(new[] { near }, nest, mother), "Mature workers can leave despite supply");

            var centre = nest.Nursery.Centre;
            var waiting = new ColonyAnt(6, centre, 1);
            var contact = new ColonyAnt(7, centre, 1);
            var occupied = new ColonyAnt(8, centre + .19f * System.Numerics.Vector3.UnitZ, 1);
            var traffic = new[] { waiting, contact, occupied };
            for (int t = 0; t < 24; t++)
            {
                waiting.BeginStep();
                waiting.Metabolize();
                var start = waiting.Position;
                Require(waiting.WaitForForagers(traffic, nest, mother) &&
                    System.Numerics.Vector3.Distance(start, waiting.Position) < .033f, "Short lateral steps");
                if (t >= 6) Require(!waiting.Moving && waiting.Position.Z < -.18f &&
                    waiting.Action == AntAction.Rest, "Settles on the unoccupied flank without oscillation");
            }
            var shaft = new FoundingNest.Cell(nest.Entrance, 110 * FoundingNest.Detail);
            Require(nest.IsOpen(shaft) && !nest.HasFlank(shaft.Centre, 1, 1),
                "A walker cannot sidestep through a shaft wall");
            Require(!nest.HasFlank(centre, 1, 3), "A narrow opening excludes an oversized body");
        }

        // An unconstrained route can miss the bound soil or turn at the first
        // contact. Approach a taproot one sample at a time to exercise both.
        private static void CheckRootApproach(SurfaceHabitat habitat)
        {
            var nest = OpenNest();
            var tap = habitat.Patch(0).Plant.Roots.Branch(0);
            var root = FoundingNest.GalleryCell(SurfaceHabitat.Position(0) + tap.Offset(36) * WorldScale.Millimetre);
            var here = new FoundingNest.Cell(nest.Entrance, root.Layer, root.Z);
            const int radius = 4 * FoundingNest.Detail;
            while (here.X > root.X)
            {
                var face = new FoundingNest.Cell(here.X - 1, here.Layer, here.Z);
                if (!SoilFace.Passage(nest, here, face, radius))
                {
                    if (!nest.StartCut(here, face, radius, out var work, out var blocked))
                    {
                        Require(blocked.HasValue && nest.Soil.IsRoot(blocked.Value) && !nest.IsOpen(blocked.Value),
                            "Stop at intact root tissue");
                        Require(nest.RootGrips > 0 && nest.MaterialBalanced, "Remove bound soil before contact");
                        return;
                    }
                    while (!work.Clear) nest.UnloadPortion(nest.Bite(here, work, 200, 1));
                    nest.CancelCut(here);
                }
                here = face;
            }
            throw new InvalidOperationException("Gallery passed through a taproot");
        }

        private static void CheckNestSoil()
        {
            CheckRootApproach(new SurfaceHabitat());
            var colony = new LiveColonySession();
            var visited = new HashSet<float>();
            for (int tick = 0; tick < 200 && !colony.SiteChosen; tick++)
            {
                colony.Step();
                Require(colony.SoilRevision == 0, "No excavation while searching");
                if (colony.SitesProbed > visited.Count) visited.Add(colony.Queen().Position.X);
            }
            Require(colony.SiteChosen && visited.Count == 3 && visited.Contains(colony.Chamber.X)
                && colony.Chamber.X == colony.Queen().Position.X, "Return to a sampled site before digging");

            var habitat = new SurfaceHabitat();
            var soil = new NestSoil(habitat);
            var tap = habitat.Patch(1).Plant.Roots.Branch(0);
            var root = SurfaceHabitat.Position(1) + tap.Offset(36) * WorldScale.Millimetre;
            var behind = root + System.Numerics.Vector3.UnitZ * FoundingNest.SliceDepth;
            Require(soil.RootBinding(root) > .99 && soil.RootBinding(behind) == 0 &&
                soil.ExtraResistance(root) > soil.ExtraResistance(behind), "Root resistance respects section depth");

            void Weather(int days, double rain)
            {
                for (int day = 0; day < days; day++) { habitat.AdvanceDay(rain); soil.Infiltrate(); }
            }
            Weather(5, 0);
            Require(soil.Water(root) > soil.Water(SurfaceHabitat.Position(1)) && soil.SuitableForCocoon(root),
                "The deeper layer buffers a short drought");
            Weather(35, 0);
            Require(!soil.SuitableForCocoon(root) && soil.ExtraResistance(behind) > 0, "Prolonged drying reaches depth");
            Weather(12, .37);
            Require(soil.SuitableForCocoon(root) && soil.ExtraResistance(behind) == 0, "Recovery after rain");
        }

        private static void CheckRoots()
        {
            var wet = new SurfaceExperiment();
            var dry = new SurfaceExperiment();
            var repeat = new SurfaceExperiment();
            var initial = wet.Observe(1);
            var prior = wet.RootSample(1, 0, 30).point;
            for (int day = 0; day < 14; day++)
            {
                Weather weather = day % 2 == 0 ? Weather.Rain : Weather.Dry;
                wet.AdvanceDay(weather);
                repeat.AdvanceDay(weather);
                dry.AdvanceDay(Weather.Dry);
            }
            Require(initial.RootDepth > 70 * WorldScale.Millimetre &&
                wet.Observe(1).RootDepth > dry.Observe(1).RootDepth &&
                wet.RootSample(1, 0, 30).point == prior, "Growth from the root tip depends on water");
            for (int i = 0; i < wet.PatchCount; i++)
            {
                var plant = wet.Observe(i);
                int[] active = new int[3];
                for (int j = 0; j < plant.RootBranches; j++)
                {
                    var (order, extent) = wet.RootBranch(i, j);
                    if (extent == 0) continue;
                    active[order]++;
                    var start = wet.RootSample(i, j, 0);
                    var tip = wet.RootSample(i, j, extent);
                    var collar = wet.RootSample(i, j, Math.Max(0, extent - 1));
                    Require(tip.radius >= .45f * collar.radius && tip.radius <= collar.radius,
                        "Root tips narrow over the final millimetre without pinching into a needle");
                    Require(start.point.Y > tip.point.Y && tip.point.Y >= -plant.RootDepth - .0001f &&
                        tip.radius > 0 && tip.radius < start.radius &&
                        tip == repeat.RootSample(i, j, extent), "Tapered, repeatable underground roots");
                }
                Require(active[0] == 1 && active[1] > 1 && active[2] > 1 &&
                    wet.RootSample(i, 0, 0).point == System.Numerics.Vector3.Zero,
                    "One attached taproot with two lateral orders");
            }
            var roots = new BroadBean(1, .39, 0).Roots;
            double uptake = roots.Uptake(.75);
            roots.Grow(1);
            Require(roots.Uptake(0) == 0 && roots.Uptake(.75) > uptake && roots.Uptake(.75) <= .75,
                "Growing roots improve uptake without creating water");
        }

        private static void CheckPassingOnStem()
        {
            var canopy = new BroadBean(0, .85, 0).Canopy;
            var root = System.Numerics.Vector3.Zero;
            var grip = -System.Numerics.Vector3.UnitZ;
            var up = System.Numerics.Vector3.UnitY;
            for (int i = 0; i < 40; i++)
            {
                double angle = Math.PI * i / 20;
                var face = new System.Numerics.Vector3((float)Math.Cos(angle), 0, (float)Math.Sin(angle));
                double expected = BroadBean.Radius * (1 - .07 * Math.Cos(4 * angle));
                Require(Math.Abs(canopy.Radius(1, face) - expected) < .000001 &&
                    canopy.Radius(0, face) > expected, "The stem has four ridges and widens at the root collar");
            }
            var lower = new ColonyAnt(4, grip * canopy.Radius(1, grip) + up, 1);
            var upper = new ColonyAnt(5, grip * canopy.Radius(2, grip) + up * 2, 1);
            var both = new[] { lower, upper };
            foreach (var ant in both)
            {
                ant.Visit(0, SurfaceFood.Nectar, 0);
                ant.Cling(grip);
            }
            bool climbed = false, returned = false;
            for (int tick = 0; tick < 36 && !(climbed && returned); tick++)
            {
                climbed |= lower.PlantWalk.Climb(lower, root, canopy, 2, grip, both);
                returned |= upper.PlantWalk.Climb(upper, root, canopy, 1, grip, both);
                foreach (var worker in both)
                    Require(Math.Abs((worker.Position - worker.Position.Y * up).Length() -
                        canopy.Radius(worker.Position.Y, worker.SupportNormal.Value)) < .001,
                        "A detour must maintain contact with the stem");
                Require((lower.Position - upper.Position).Length() > .076f, "Climbers separate before passing");
            }
            Require(climbed && returned, "Both ants resume their routes after a head-on encounter");
        }

        private static void CheckHost()
        {
            for (int p = 0; p < 3; p++)
            {
                var colony = new BroadBean(p, .85, BroadBean.Sites);
                for (int site = 0; site < BroadBean.Sites; site++)
                {
                    var settled = colony.Resident(site);
                    var radial = settled.Feet - System.Numerics.Vector3.UnitY * settled.Feet.Y;
                    Require(Math.Abs(radial.Length() - colony.Canopy.Radius(settled.Feet.Y, settled.Normal)) < .00001f &&
                        settled.OnNearFace(settled.Normal) && !settled.OnNearFace(-settled.Normal),
                        "A resident clings to one reachable face of the living stem");
                    if (site < 2) continue;
                    var previous = colony.Resident(site - 2);
                    Require(previous.Drop.Y < settled.Drop.Y && settled.Drop.Y < BroadBean.ColonyTop &&
                        System.Numerics.Vector3.Distance(previous.Feet, settled.Feet) > .14f,
                        "Staggered feeding places leave space along an ascending visit");
                }
            }
            var first = new BlackBeanAphid(4, 0, 9);
            var second = new BlackBeanAphid(9, 2, 9);
            var juvenile = new BlackBeanAphid(19, 0, 0);
            foreach (var resident in new[] { first, second, juvenile }) resident.FeedForDay(.9);
            var visitor = new ColonyAnt(4, System.Numerics.Vector3.Zero, .92f);
            double supplied = first.Honeydew + second.Honeydew;
            Require(juvenile.Honeydew < first.Honeydew && first.Honeydew < visitor.Capacity &&
                supplied > visitor.Capacity, "Individual portions reflect size and can exceed capacity in aggregate");
            visitor.Visit(1, SurfaceFood.Nectar, 0);
            visitor.Cling(BroadBean.Flank(0));
            double resting = first.PresentedAt(0);
            first.Antennate(3, 3);
            double partial = first.PresentedAt(3);
            first.Antennate(3, 3);
            Require(resting < partial && partial < first.Honeydew && partial == first.PresentedAt(3) &&
                first.PresentedAt(4) < partial && first.PresentedAt(7) == resting &&
                first.Honeydew + second.Honeydew == supplied, "Interrupted solicitation retracts without loss");
            for (int i = 0; i < 8; i++)
            {
                visitor.Attend(first.Id);
                first.Antennate(8 + i, visitor.ActionTicks);
            }
            visitor.Milk(first, 15);
            Require(visitor.Load == 0, "No honeydew before sustained contact");
            visitor.Attend(first.Id);
            first.Antennate(16, visitor.ActionTicks);
            visitor.Milk(first, 16);
            Require(!visitor.Descending && visitor.Load > 0 && first.Honeydew == 0 &&
                visitor.AttendedId == 0 && visitor.NextAphidSite == second.Site, "Continue along the same flank");
            for (int i = 0; i < 9; i++) visitor.Attend(second.Id);
            second.Antennate(25, visitor.ActionTicks);
            visitor.Milk(second, 25);
            visitor.Milk(second, 25);
            Require(visitor.Descending && visitor.CropFraction == 1 && second.Honeydew > 0 &&
                Math.Abs(second.Honeydew + visitor.Load - supplied) < 1e-10, "Excess remains with the aphid");
            var surface = new SurfaceHabitat();
            var host = surface.Patch(1).Plant;
            var clean = surface.Patch(0).Plant;
            surface.AdvanceDay(.38);
            Require(clean.Nectar > 0 && clean.AphidCount == 0 && clean.Honeydew == 0,
                "No honeydew without aphids");
            double budget = clean.Nectar;
            Require(clean.DrinkNectar(1, -1) == 0 && clean.DrinkNectar(1, double.NaN) == 0 &&
                clean.DrinkNectar(1, 1) == budget / 2 && clean.DrinkNectar(1, 1) == 0 &&
                clean.NectarAt(0) == budget / 2 && clean.NectarAt(1) == 0 && clean.Nectar == budget / 2,
                "Independent stipules with one secretion budget");
            var drinker = new ColonyAnt(55, System.Numerics.Vector3.Zero, 1);
            drinker.Visit(clean.Id, SurfaceFood.Nectar, 0);
            drinker.Cling(BroadBean.Flank(0));
            for (int step = 0; step <= 8; step++)
            {
                drinker.Metabolize();
                drinker.Attend(0);
                drinker.DrinkAt(host);
                drinker.DrinkAt(clean);
                drinker.DrinkAt(clean);
                double expected = Math.Min(budget / 2, Math.Max(0, step - 4) * drinker.Capacity / 4);
                Require(Math.Abs(drinker.Load - expected) < 1e-10 && drinker.Descending == (step == 8) &&
                    Math.Abs(clean.Nectar + drinker.Load - budget / 2) < 1e-10,
                    "One sip per tick on the visited bean, remaining nectar stays at the gland");
            }
            var aphid = host.Resident(0);
            double available = aphid.Honeydew, total = host.Honeydew, nectar = host.Nectar;
            aphid.Antennate(6, 6);
            Require(available > 0 && aphid.Drink(-1, 6) == 0 && aphid.Drink(double.NaN, 6) == 0 &&
                aphid.Drink(10, 6) == available && aphid.Drink(10, 6) == 0 &&
                Math.Abs(host.Honeydew + available - total) < 1e-10 && host.Nectar == nectar,
                "Only the visited aphid loses its droplet, once");
            var nymph = host.Resident(3);
            float initial = nymph.Length;
            for (int day = 0; day < 14; day++) surface.AdvanceDay(day % 2 == 0 ? .57 : 0);
            Require(host.Resident(3) == nymph && nymph.Adult && nymph.Length > initial &&
                nymph.Length >= 1.5f * WorldScale.Millimetre && nymph.Length <= 3 * WorldScale.Millimetre &&
                host.Height > 100 * WorldScale.Millimetre && aphid.Honeydew > 0 && clean.Honeydew == 0,
                "Host growth, nymph maturation and renewed secretion");
            int count = host.AphidCount;
            total = host.Honeydew;
            double drop = aphid.Honeydew;
            Require(!clean.RemoveAphid(aphid) && host.RemoveAphid(aphid) && !host.RemoveAphid(aphid) &&
                host.AphidCount == count - 1 && Math.Abs(host.Honeydew + drop - total) < 1e-10,
                "The host loses exactly the captured individual and its drop");
            for (int day = 0; day < 18; day++) surface.AdvanceDay(0);
            Require(host.AphidCount == 0 && host.Honeydew == 0, "Drought removes the colony and its drops");
        }

        // Count actual void samples independently of the domain's transfer counters.
        private static void CheckBalance(LiveColonySession colony)
        {
            int removed = 0;
            foreach (var run in colony.AirRuns())
                removed += run.last - run.first + 1;
            int mass = colony.Queen().Mass;
            for (int i = 0; i < colony.WorkerCount; i++) mass += colony.Worker(i).Mass;
            for (int i = 0; i < colony.SoilPile + colony.DroppedCount; i++) mass += colony.SoilMass(i);
            Require(removed == mass, "Void volume equals all carried and deposited soil");
        }

        private static void CheckHeat(int seed, int temperateHatch, List<string> summaries)
        {
            var hot = new LiveColonySession { Temperature = ThermalRegime.Hot };
            hot.Reset(seed);
            int first = 0;
            while (hot.Tick < 18000)
            {
                hot.Step();
                if (first == 0 && hot.Hatched > 0) first = hot.Tick;
                Require(hot.MaterialBalanced, "Heat trial soil balance");
            }
            Require(first > 0 && first < temperateHatch && hot.HeatDeaths > 0 &&
                hot.WorkerCount + hot.HeatDeaths <= hot.Hatched, "Heat accelerates development with adult risk");
            CheckBalance(hot);
            int losses = hot.HeatDeaths;
            hot.Temperature = ThermalRegime.Temperate;
            for (int i = 0; i < 1200; i++) hot.Step();
            Require(hot.HeatDeaths == losses, "Additional mortality ends when heat is switched off");
            summaries.Add($"{seed} hot hatch {first}, heat losses {losses}");
        }

        private static void CheckAphidTemperature()
        {
            foreach (var (temperature, maturity, lifespan, births) in new[]
            {
                (ThermalRegime.Cool, 12, 48, 36),
                (ThermalRegime.Temperate, 7, 33, 26),
                (ThermalRegime.Hot, 8, 20, 4)
            })
            {
                var aphid = new BlackBeanAphid(3, 0, 0);
                int day = 1, offspring = 0;
                while (day <= 60 && aphid.FeedForDay(.9, temperature))
                {
                    Require(aphid.Adult == (day >= maturity), "Temperature-dependent aphid maturity");
                    if (aphid.TryGiveBirth()) offspring++;
                    Require(!aphid.TryGiveBirth(), "A mother cannot reuse one birth");
                    day++;
                }
                Require(day == lifespan && offspring == births, "Adult longevity and potential births");
            }
            var switching = new BlackBeanAphid(1, 0, 0);
            for (int day = 0; day < 6; day++) switching.FeedForDay(.9, ThermalRegime.Cool);
            float previous = switching.Length;
            for (int day = 0; day < 3; day++) switching.FeedForDay(.9);
            Require(!switching.Adult && switching.Length > previous, "Maturation continues across a temperature change");
            switching.FeedForDay(.9);
            Require(switching.Adult, "Cool development was retained");

            static SurfaceExperiment.PatchView Observe(ThermalRegime regime)
            {
                var session = new LiveColonySession { Temperature = regime };
                session.Reset(42);
                while (session.Surface.Day < 9 && session.Tick < 3000) session.Step();
                return session.Surface.Observe(1);
            }
            var cool = Observe(ThermalRegime.Cool);
            var normal = Observe(ThermalRegime.Temperate);
            Require(cool.Aphids == normal.Aphids && cool.Nymphs > normal.Nymphs && cool.Honeydew < normal.Honeydew,
                "Younger residents yield less honeydew on the same live host");
        }

        private static void CheckLitter()
        {
            var scout = new ColonyAnt(3, System.Numerics.Vector3.Zero, 1) { SeekProtein = true };
            scout.Act(AntAction.Explore);
            Require(scout.PreferGroundSearch && scout.LooksForCarrion(1), "Protein demand postpones the climb");
            for (int i = 0; i < 121; i++) scout.Act(AntAction.Explore);
            Require(!scout.PreferGroundSearch, "An unsuccessful search permits a sugar detour");
            var hungry = new ColonyAnt(4, System.Numerics.Vector3.Zero, 1, .35) { SeekProtein = true };
            Require(!hungry.PreferGroundSearch && !hungry.LooksForCarrion(1), "Energy shortage overrides prey search");
            var adult = new BlackBeanAphid(4, 0, 9);
            Require(FallenFly.Length > 2 * adult.Length && FallenFly.Initial > 6 * adult.Protein &&
                FallenFly.Initial < 8 * adult.Protein, "Carrion size and yield relative to a whole aphid");
            var patch = new SurfacePatch(0, .45, .5, 0);
            patch.AdvanceDay(0, true);
            var first = patch.Fly(0);
            var landing = first.Offset;
            var repeat = new SurfacePatch(0, .45, .5, 0);
            repeat.AdvanceDay(0, true);
            Require(repeat.Fly(0).Offset == landing && repeat.Fly(0).Axis == first.Axis,
                "The same seed reproduces the feeding pose");
            for (int i = 1; i <= 7; i++) patch.AdvanceDay(0, i == 7);
            var second = patch.Fly(1);
            Require(first.Offset == landing && (first.Offset - second.Offset).Length() > FallenFly.Length &&
                Math.Abs(second.Axis.Length() - 1) < 1e-6 && second.FeedingPoint.Length() > BroadBean.Radius,
                "Stable, separate bodies with room for a scavenger");
            Require(Math.Abs(first.Tissue - FallenFly.Initial * Math.Pow(.78, 7)) < 1e-8 &&
                second.Tissue == FallenFly.Initial && first.Available, "No growth from nearby carrion");
            double before = patch.Insect;
            double load = second.Take(.31);
            Require(load == .31 && Math.Abs(patch.Insect + load - before) < 1e-8 &&
                first.Take(double.NaN) == 0, "One source debited by the carried amount");
            Require(second.Take(2) == FallenFly.Initial - load && second.Take(1) == 0 && second.Present,
                "No double collection");
            for (int i = 0; i < 7; i++) patch.AdvanceDay(0, false);
            Require(patch.Insect == 0 && !first.Present && second.Present, "Old litter cleared separately");
            patch.AdvanceDay(0, true);
            Require(first.Offset != landing && first.Tissue == FallenFly.Initial && patch.Insect == FallenFly.Initial,
                "A later fall changes the pose without changing the amount");
            CheckLoadedDeparture(1);
            CheckLoadedDeparture(-1);
        }

        private static void CheckLoadedDeparture(int side)
        {
            var habitat = new SurfaceHabitat();
            var root = SurfaceHabitat.Position(0);
            var fly = habitat.Patch(0).Fly(0);
            fly.Fall(side, new Random(17));
            var centre = root + fly.Offset;
            var home = centre + fly.Axis * side;
            var bite = root + fly.FeedingPoint;
            var worker = new ColonyAnt(2, bite - fly.Axis * .16f, 1);
            worker.Visit(0, SurfaceFood.Insect, 0);
            worker.TakeFragment(fly, root + fly.Axis, home);
            Require(worker.Load == 0 && fly.Tissue == FallenFly.Initial, "Cannot bite from a distance");
            worker.Face(bite);
            worker.TakeFragment(fly, root, home);
            Require(worker.Load == worker.Capacity, "Pick up an actual fragment");
            int steps = 0;
            while (worker.ClearCarcass(habitat, home))
            {
                var distance = worker.Position - centre;
                var along = System.Numerics.Vector3.Dot(distance, fly.Axis);
                var gap = distance - fly.Axis * Math.Clamp(along, -.155f, .155f);
                Require(++steps < 40 && gap.Length() > WorldScale.Millimetre &&
                    worker.Load + fly.Tissue == FallenFly.Initial, "Clear the fly with the whole load");
                if (steps <= 3) Require(along < -.34f && (worker.Heading - fly.Axis).Length() < .001f,
                    "Back away before turning");
            }
            Require(side == 1 ? steps > 10 : steps == 3, "Only detour around an obstructing body");
        }

        internal static bool CheckInterruptedTransport(int seed, bool skipFirst)
        {
            var pair = CheckTransportPair(seed, !skipFirst);
            return skipFirst ? pair.second : pair.first;
        }

        // Interrupt copies of the same undisturbed colony. A descending corridor
        // can take a carrier well outside the nursery without much lateral travel.
        internal static (bool first, bool second) CheckTransportPair(int seed, bool onlyFirst = false)
        {
            var colony = new LiveColonySession(seed);
            int firstId = 0;
            bool first = false;
            while (colony.Tick < 60000)
            {
                colony.Step();
                for (int i = 0; i < colony.BroodCount; i++)
                {
                    var young = colony.Young(i);
                    if (young.CarrierId == 0 || young.Id == firstId ||
                        Vector3.Distance(young.Position, colony.Chamber) <= .58f) continue;
                    bool recovered = InterruptCarrier(colony.Fork(), i, young, seed);
                    if (firstId != 0) return (first, recovered);
                    if (onlyFirst) return (recovered, false);
                    firstId = young.Id;
                    first = recovered;
                }
            }
            throw new InvalidOperationException($"Expected gallery transport {(firstId == 0 ? 1 : 2)} at seed {seed} by tick {colony.Tick}");
        }

        private static bool InterruptCarrier(LiveColonySession colony, int i, LiveColonySession.BroodView young, int seed)
        {
            int count = colony.WorkerCount;
            colony.RemoveCarrier(young.Id);
            colony.RemoveCarrier(young.Id);
            var fallen = colony.Young(i);
            Require(colony.WorkerCount == count - 1 && fallen.Displaced && fallen.CarrierId == 0 &&
                fallen.Position.Y < young.Position.Y && fallen.Id == young.Id &&
                fallen.Progress == young.Progress, $"A single carrier loss leaves the same cocoon on the ground {seed} {young.Position} -> {fallen.Position} at {colony.Tick}");
            bool taken = false, returned = false;
            for (int elapsed = 0; elapsed < 400; elapsed++)
            {
                Require(colony.MaterialBalanced, "Carrier removal preserves soil balance");
                for (int index = 0; index < colony.BroodCount; index++)
                {
                    var current = colony.Young(index);
                    if (current.Id != young.Id) continue;
                    if (current.Displaced) CheckCocoonShelf(colony, current);
                    else if (current.CarrierId != 0)
                    {
                        Require(current.CarrierId != young.CarrierId, "A new visitor takes over");
                        taken = true;
                    }
                    else if (taken && Vector3.Distance(current.Position, colony.Chamber) < .25f) returned = true;
                }
                for (int index = 0; index < colony.WorkerCount; index++)
                    if (colony.Worker(index).Id == young.Id)
                    {
                        Require(!taken || returned, "Retrieval ends back in the nursery");
                        return returned;
                    }
                colony.Step();
            }
            throw new InvalidOperationException("Lost interrupted brood");
        }

        private static void CheckCocoonShelf(LiveColonySession colony, LiveColonySession.BroodView young)
        {
            const float step = LiveColonySession.SoilSpacing;
            int x = LiveColonySession.SoilWidth / 2 + (int)Math.Round(young.Position.X / step);
            int y = (int)Math.Floor(-young.Position.Y / step);
            int z = FoundingNest.GalleryCell(young.Position).Z;
            if (young.Crosswise || young.Upright)
            {
                int radius = (int)Math.Ceiling(.205f * young.Length / step);
                bool touching = false;
                for (int dx = -radius; dx <= radius; dx++)
                for (int dy = -radius; dy <= radius; dy++)
                {
                    if (dx * dx + dy * dy > radius * radius) continue;
                    int row = y - (young.Upright ? (int)(young.Length / (2 * step)) : radius);
                    for (int dz = 0; dz <= young.Length / (2 * step); dz++)
                    {
                        double depth = dz * 2.0 * step / young.Length;
                        if (dx * dx + dy * dy > radius * radius * (1 - depth * depth)) break;
                        int height = young.Upright ? dz : dy;
                        int offset = young.Upright ? dy : dz;
                        int other = young.Upright ? -dz : dy;
                        Require(colony.IsAir(x + dx, row + height, z + offset) &&
                            colony.IsAir(x + dx, row + other, z + (young.Upright ? offset : -offset)),
                            $"Dropped cocoon fits at {x},{y},{z} tick {colony.Tick}, upright {young.Upright}");
                        touching |= !colony.IsAir(x + dx, row + 1 + height, z + offset) ||
                            !colony.IsAir(x + dx, row + 1 + other, z + (young.Upright ? offset : -offset));
                    }
                }
                Require(touching, $"Dropped cocoon rests on soil at {x},{y} tick {colony.Tick}");
                return;
            }
            int half = (int)Math.Ceiling(young.Length / (2 * step));
            for (int dx = -half; dx <= half; dx++)
            for (int dy = 0; dy * step <= .41f * young.Length; dy++)
                Require(colony.IsAir(x + dx, y - dy, z), "Cocoon fits along its full length");
            for (int sign = -1; sign <= 1; sign += 2)
            {
                bool supported = false;
                for (int dx = 1; dx <= half * 2 / 3; dx++)
                    supported |= !colony.IsAir(x + dx * sign, y + 1, z) ||
                        !colony.IsAir(x + dx * sign, y + 2, z);
                Require(supported, "Ground supports both halves of a deposited cocoon");
            }
        }

        private static void CheckOpeningInterruption(bool cleared)
        {
            var colony = new LiveColonySession();
            for (int i = 0; i < 6500; i++)
            {
                colony.Step();
                if (colony.WorkerCount == 0 || colony.Opened != cleared) continue;
                var opener = colony.Worker(0);
                if (!opener.Soil) continue;
                int pile = colony.SoilPile;
                colony.RemoveWorkers();
                colony.RemoveWorkers();
                Require(colony.SoilPile == pile && colony.DroppedCount == 1 &&
                    colony.DroppedPosition(0) == opener.Position && colony.SoilMass(pile) == opener.Mass,
                    "Interrupted plug material remains at the work site");
                CheckBalance(colony);
                for (int j = 0; j < 1400 && !colony.Opened; j++) colony.Step();
                Require(colony.Opened && colony.MaterialBalanced, "Another worker can finish opening");
                CheckBalance(colony);
                return;
            }
            Require(false, "Missing plug load");
        }

        private static void CheckSoil()
        {
            var nest = OpenNest();
            var here = nest.Nursery;
            const int radius = 5 * FoundingNest.Detail;
            while (SoilFace.Passage(nest, here, new FoundingNest.Cell(here.X + 4 * FoundingNest.Detail, here.Layer), radius))
                here = new FoundingNest.Cell(here.X + 4 * FoundingNest.Detail, here.Layer);
            var face = new FoundingNest.Cell(here.X + 6 * FoundingNest.Detail, here.Layer + 2 * FoundingNest.Detail);
            Require(nest.StartCut(here, face, radius, out var work) &&
                !nest.StartCut(here, face, radius, out _), "Exclusive face");
            int mass = nest.Bite(here, work, 1, 1);
            Require(mass == 1 && !SoilFace.Passage(nest, here, face, radius), "Partial cut");
            nest.CancelCut(here);
            nest.DropPortion(nest.Chamber, mass);
            Require(nest.MaterialBalanced && nest.StartCut(here, face, radius, out work), "Resume after interrupted cut");
            int rest = 0;
            while (!work.Clear) rest += nest.Bite(here, work, 100, 1);
            nest.CancelCut(here);
            nest.UnloadPortion(rest);
            Require(SoilFace.Passage(nest, here, face, radius) && !SoilFace.Passage(nest, here, face, radius + 2 * FoundingNest.Detail)
                && nest.MaterialBalanced && !nest.StartCut(here, face, radius, out _), "Size-specific passage");
        }

        // Repeated visits at fixed crowding isolate the effect of newly opened space.
        private static FoundingNest OpenNest()
        {
            var nest = new FoundingNest(new SurfaceHabitat(), Array.Empty<Brood>(), ExcavationSettings.Workers);
            // The initial cavity between plants isolates flank clearance and soil mechanics.
            nest.ChooseSite(FoundingNest.Width / 2 - 80 * FoundingNest.Detail);
            var grips = new HashSet<int>();
            while (nest.HasWork)
            {
                int prior = nest.FoundingLoad;
                bool full = nest.Excavate();
                int amount = nest.FoundingLoad - prior;
                Require(amount > 0 && amount <= 20 * FoundingNest.PortionUnit, "A grip removes at most 5% of the former cell");
                grips.Add(amount);
                if (full) nest.Deposit();
            }
            Require(grips.Count > 3, "Variable grip sizes");
            nest.FetchPlugMaterial();
            nest.Seal();
            Require(nest.Sealed && nest.MaterialBalanced, "Seal with collected soil");
            while (nest.Sealed) nest.ClearPlug();
            nest.Deposit();
            return nest;
        }

        internal static (int early, int late, int total) VisitFront(int seed, int contacts,
            ExcavationRules rules = null)
        {
            var nest = OpenNest();
            if (rules != null) nest.SetExcavationRules(rules);
            var random = new Random(seed);
            int early = 0, middle = 0;
            for (int i = 0; i < 180; i++)
            {
                var ant = new ColonyAnt(i + 2, nest.Chamber, 1);
                for (int step = 0; step < 36; step++) ant.Metabolize();
                ant.Expansion.Consider(ant, nest, contacts, random);
                for (int step = 0; step < 1200 && ant.Expansion.Busy; step++)
                    ant.Expansion.Step(ant, nest, random);
                Require(!ant.Expansion.Busy && nest.MaterialBalanced, $"Excursion {i} seed {seed} at {ant.Position}, action {ant.Action}, mass {ant.Expansion.Mass}, balanced {nest.MaterialBalanced}");
                if (i == 59) early = nest.ExpansionCuts;
                if (i == 119) middle = nest.ExpansionCuts;
            }
            return (early, nest.ExpansionCuts - middle, nest.ExpansionCuts);
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
