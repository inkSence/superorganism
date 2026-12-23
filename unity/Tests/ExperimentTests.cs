using System;
using System.Linq;
using Superorganism.Application;
using Superorganism.Domain;

internal static class ExperimentTests
{
    private static void Check(bool success, string message)
    {
        if (!success) throw new Exception(message);
    }

    private static void Compare(LiveColonySession actual, LiveColonySession expected)
    {
        string run = $"seed {expected.Seed}, tick {expected.Tick}";
        Check(actual.Tick == expected.Tick && actual.Seed == expected.Seed &&
            actual.Climate == expected.Climate && actual.Temperature == expected.Temperature &&
            actual.AphidPredation == expected.AphidPredation && actual.Energy == expected.Energy &&
            actual.Reserves == expected.Reserves && actual.FoodStock == expected.FoodStock &&
            actual.Queen().Equals(expected.Queen()), $"Colony mismatch at {run}");
        Check(actual.WorkerCount == expected.WorkerCount && actual.BroodCount == expected.BroodCount, run);
        for (int i = 0; i < actual.WorkerCount; i++)
            Check(actual.Worker(i).Equals(expected.Worker(i)), $"Worker {i} at {run}");
        for (int i = 0; i < actual.BroodCount; i++)
            Check(actual.Young(i).Equals(expected.Young(i)), $"Brood {i} at {run}");
        Check(actual.MaterialBalanced && actual.OpenSamples == expected.OpenSamples &&
            actual.WallSamples == expected.WallSamples &&
            actual.RemovedSamples == expected.RemovedSamples && actual.SoilPile == expected.SoilPile &&
            actual.AirRuns().ToHashSet().SetEquals(expected.AirRuns()), $"Soil mismatch at {run}");
        Check(actual.Trail().ToHashSet().SetEquals(expected.Trail()), $"Trail mismatch at {run}");
        for (int i = 0; i < actual.Surface.PatchCount; i++)
        {
            var a = actual.Surface.Observe(i);
            var b = expected.Surface.Observe(i);
            Check(a.Moisture == b.Moisture && a.Height == b.Height && a.RootDepth == b.RootDepth &&
                a.Honeydew == b.Honeydew && a.Nectar == b.Nectar && a.Insect == b.Insect, $"Habitat {i} at {run}");
            for (int site = 0; site < SurfaceExperiment.Sites; site++)
                Check(Nullable.Equals(actual.Surface.ObserveAphid(i, site), expected.Surface.ObserveAphid(i, site)),
                    $"Aphid {i}/{site} at {run}");
        }
    }

    public static void Run()
    {
        CheckDiggingBehaviors();
        CheckExcavationTrials();
        var experiment = new ExcavationExperiment();
        experiment.Prepare(ExperimentStart.Growing, 17);
        experiment.Advance(300);
        Check(experiment.PreparedTicks == 300 && experiment.Session.Tick == 0, "Isolated warm-up");
        experiment.Cancel();
        Check(!experiment.Preparing && !experiment.Failed && experiment.Session.Seed == 42, "Cancel");
        var previous = experiment.Session;
        var mismatch = new ExperimentBookmark(ExperimentStart.Founding, 999, Climate.Dry,
            ThermalRegime.Hot, true, 0, 3, 0);
        experiment.Recreate(mismatch);
        Check(experiment.Failed && experiment.Session == previous, "Reject a changed start without discarding the trial");
        foreach (int seed in new[] { 17, 42, 73 })
        {
            var control = new LiveColonySession(seed);
            foreach (var stage in Enum.GetValues<ExperimentStart>())
            {
                experiment.Prepare(stage, seed);
                while (experiment.Preparing) experiment.Advance(127);
                var trial = experiment.Session;
                Check(!experiment.Failed && experiment.Start == stage && trial.Reached(stage), $"Start {stage}");
                if (control.Tick > trial.Tick) control = new LiveColonySession(seed);
                while (control.Tick < trial.Tick) control.Step();
                Compare(trial, control);
                if (stage == ExperimentStart.Excavation)
                    Check(trial.Opened && trial.ExpansionCuts == 0 && experiment.NestVolume > 0 &&
                        ChamberSurvey.Count(trial) == 0, "Open founding chamber before worker excavation");

                // Perturb the actual trial before replaying from the frozen baseline.
                trial.RemoveWorkers();
                trial.Climate = Climate.Dry;
                trial.AphidPredation = true;
                for (int i = 0; i < 80; i++) trial.Step();
                if (stage == ExperimentStart.Excavation && seed == 42)
                {
                    var reopened = new ExcavationExperiment();
                    reopened.Recreate(experiment.Bookmark);
                    reopened.Advance(60000);
                    Check(!reopened.Failed && !reopened.Preparing, "Recreate a bookmarked start");
                    Compare(reopened.Session, control);
                }
                experiment.Restore();
                Compare(experiment.Session, control);
                Check(experiment.Elapsed == 0 && experiment.Excavated == 0, "Reset counters");

                LiveColonySession cutting = null;
                for (int i = 0; i < 1200; i++)
                {
                    control.Step();
                    experiment.Session.Step();
                    cutting?.Step();
                    if (stage == ExperimentStart.Excavation && cutting == null &&
                        control.DiggingWorkers > 0 && experiment.Excavated > 0)
                        cutting = control.Fork();
                }
                Compare(experiment.Session, control);
                if (stage == ExperimentStart.Excavation)
                {
                    Check(cutting != null && experiment.Excavated > 0, "Worker digging after start");
                    Compare(cutting, control);
                }
                Console.WriteLine($"{seed} {stage} at {control.Tick - 1200}: {experiment.Excavated:F2} mm³ after 1200 ticks");
                if (stage == ExperimentStart.Excavation && seed == 42)
                {
                    // Cross multiple generations, reservations and surface regrowth cycles.
                    while (experiment.Elapsed < 30000)
                    {
                        control.Step();
                        experiment.Session.Step();
                        if (experiment.Elapsed % 500 == 0) Compare(experiment.Session, control);
                    }
                    int chambers = ChamberSurvey.Count(experiment.Session);
                    Check(chambers > 0, "No wide side cavity in the long excavation trial");
                    Console.WriteLine($"After 30000 ticks: {control.WorkerCount} workers, {experiment.Excavated:F1} mm³, {chambers} estimated chambers");
                    experiment.Restore();
                    Check(experiment.Excavated == 0 && ChamberSurvey.Count(experiment.Session) == 0 &&
                        experiment.Session.Reached(stage), "Long trial changed the baseline");
                }
            }
        }
    }

    private static void CheckPassageResponses()
    {
        var behaviour = new ExcavationActivity();
        var response = ExcavationSettings.Workers;
        Check(behaviour.Observe(0, true, response) == 1, "First encounter");
        Check(behaviour.Observe(160, true, response) == .5, "Continuous contact decays without reactivation");
        behaviour.Observe(161, false, response);
        Check(behaviour.Observe(162, true, response) > 1, "New encounter");
        behaviour.Observe(163, false, response);
        Check(behaviour.Observe(164, true, response) < 1.5, "Debounce brief interruptions");
        Check(behaviour.Observe(1764, false, response) < .002, "Activation dissipates");

        Check(response.Widening(12, 5, 0, 0) == 0 && response.Widening(40, 5, 2, .8) == 0 &&
            response.Widening(15, 5, 1, 0) > response.Widening(15, 4, 1, 0) &&
            response.Widening(15, 5, 1, 0) < response.Widening(15, 5, 1, .2),
            "Local congestion, body width and fresh soil");
        var nest = new FoundingNest(new SurfaceHabitat(), Array.Empty<Brood>(), response);
        nest.ChooseSite(FoundingNest.Width / 2 - 80 * FoundingNest.Detail, 42);
        while (nest.HasWork)
            if (nest.Excavate()) nest.Deposit();
        int row = 30 * FoundingNest.Detail;
        int edge = nest.AirRuns(row, row).Where(run => run.x == nest.Entrance).Max(run => run.last) + 1;
        var here = new FoundingNest.Cell(nest.Entrance, row, edge - 3);
        var target = new FoundingNest.Cell(nest.Entrance, row, edge);
        Check(nest.SideSpace(here, 4, 0, 1) == 2 && nest.SideSpace(here, -4, 0, -1) == 2 &&
            nest.SideSpace(here, 0, 4, 1) > 5, "Side space relative to heading");
        var observer = new ColonyAnt(2, here.Centre, 1);
        var visible = new ColonyAnt(3, here.Centre, 1);
        var hidden = new ColonyAnt(4, target.Centre, 1);
        var local = new ExcavationPerception(observer, nest, new[] { observer, visible, hidden });
        Check(local.Neighbours == 1 && local.Contacts == 1, "Soil occludes a close neighbour");
        nest.MarkDisturbance(here, target, 25);
        Check(nest.Disturbance(here, 25 + response.FreshnessHalfLife, out var sensed) == .5 * response.FreshnessGain &&
            sensed.Equals(target) && nest.Disturbance(target, 25, out _) == 0 && nest.Options(here) == 0,
            "A local cue fades without making a passage");
        Console.WriteLine("Local contacts, fresh soil, clearance and passage responses passed");
    }

    private static void CheckClearanceResponses()
    {
        var rule = ExcavationSettings.Workers;
        Check(rule.SearchCost(4) == 3 && rule.SearchCost(5) == 2 && rule.SearchCost(8) == 0,
            "Crowding can cancel inhibition without extending the search");
        Check(!rule.Motivated(3, 0, 0, 1) && rule.Motivated(3, 1, 2, 1) &&
            !rule.Motivated(3, 8, 2, .30) && rule.SearchBudget(5, .42) < rule.SearchBudget(5, 1),
            "Recent contacts can mobilize a rested worker, fatigue limits work");
        Check(rule.SideReadiness(50) > rule.SideReadiness(5) &&
            rule.JunctionInterest(5, 1, .2, 11, 5) > rule.JunctionInterest(5, 1, .2, 40, 5) &&
            rule.LateralResponse(1.5, 2) > rule.LateralResponse(2.2, 2),
            "Path, congestion and substrate influence lateral work");
        Check(Enumerable.Range(1,8).Select(ExcavationStudy.Rules)
            .Select(r => (r.TrafficSensitivity, r.SiteFidelity, r.ApproachStrides)).Distinct().Count() == 8,
            "Full factorial study");
        foreach (int seed in new[] { 17, 42, 73 })
        {
            var visits = LiveColonyExperiments.VisitFront(seed, 4);
            Check(visits.early > visits.late && LiveColonyExperiments.VisitFront(seed, 0).total == 0,
                $"Local clearance and contacts at {seed}");
        }
        int offset = 60 * FoundingNest.Detail;
        Check(LiveColonyExperiments.OutsideNursery(0, offset, 0) &&
            LiveColonyExperiments.OutsideNursery(offset, 0, 0) &&
            !LiveColonyExperiments.OutsideNursery(0, 0, 0), "Include chambers directly below the queen");
    }

    private static void CheckMemory()
    {
        var route = new System.Collections.Generic.Stack<System.Numerics.Vector3>();
        route.Push(System.Numerics.Vector3.Zero);
        route.Push(System.Numerics.Vector3.UnitX);
        var memory = new ExcavationMemory(route, System.Numerics.Vector3.UnitY, 300, 1);
        route.Clear();
        var rule = ExcavationSettings.Workers;
        var weakened = memory.Miss();
        Check(memory.Count == 2 && memory.Step(0) == System.Numerics.Vector3.Zero &&
            memory.Step(1) == System.Numerics.Vector3.UnitX, "Remember only the original, ordered approach");
        Check(weakened.Confidence(300, rule) == memory.Confidence(300, rule) / 2 &&
            memory.Confidence(300, rule) == rule.SiteFidelity && weakened.Miss() == null,
            "Failures do not change the memory held by a fork");
        Check(memory.Confidence(300 + rule.MemoryDuration, rule) == 0 &&
            memory.Confidence(300 + rule.MemoryDuration / 2, rule) < rule.SiteFidelity,
            "A productive face is eventually forgotten");
    }

    // A chosen behaviour must survive the warm-up, a reset, a restart and a bookmark.
    internal static void CheckDiggingBehaviors()
    {
        var response = new ChamberResponse(initiation: .1, growth: .5, interval: 10, span: 20, pitch: .5,
            elongation: .5, crowding: .5, outbound: .1, roomCost: 0);
        Check(response.Interest(4, 4, 9, 1) == 0 && response.Interest(4, 4, 10, 1) == .1,
            "A niche starts only after a long narrow stretch");
        Check(response.Interest(8, 4, 0, 1) > response.Interest(5, 4, 0, 1) && response.Interest(20, 4, 10, 1) == 0,
            "A niche attracts work until it is roomy");
        Check(response.Interest(8, 4, 0, 0) == .5 * response.Interest(8, 4, 0, 1), "Encounters release chamber work");
        Check(!ChamberResponse.None.Active && ChamberResponse.None.Interest(4, 4, 99, 1) == 0 &&
            !ExcavationSettings.Workers.Chambers.Active, "Established rules open no niches");
        Check(new LiveColonySession(7).Digging == DiggingBehavior.Established, "Default behaviour");

        var removed = new System.Collections.Generic.HashSet<int>();
        foreach (var behavior in Enum.GetValues<DiggingBehavior>())
        {
            var experiment = new ExcavationExperiment();
            experiment.Prepare(ExperimentStart.Excavation, 42, behavior);
            experiment.Advance(60000);
            Check(experiment.AtExcavationStart && experiment.Session.Digging == behavior &&
                experiment.Bookmark.Digging == behavior, $"Prepare {behavior}");
            var initial = experiment.Session.Fork();
            for (int i = 0; i < 4000; i++)
            {
                experiment.Session.Step();
                Check(experiment.Session.MaterialBalanced, $"Balanced soil with {behavior}");
            }
            var first = experiment.Session;
            Check(experiment.Excavated > 0 && removed.Add(first.RemovedSamples), $"{behavior} digs in its own way");
            var reopened = new ExcavationExperiment();
            reopened.Recreate(experiment.Bookmark);
            reopened.Advance(60000);
            Check(!reopened.Failed && reopened.Session.Digging == behavior, $"Reopen {behavior}");
            Compare(reopened.Session, initial);
            experiment.Restore();
            Compare(experiment.Session, initial);
            for (int i = 0; i < 4000; i++) experiment.Session.Step();
            Compare(experiment.Session, first);
            first.Reset(43);
            Check(first.Digging == behavior, $"Reset keeps {behavior}");
            experiment.Prepare(ExperimentStart.Founding, 43);
            Check(experiment.Session.Digging == behavior, $"The next start keeps {behavior}");
        }
    }

    internal static void CheckExcavationTrials()
    {
        CheckMemory();
        CheckPassageResponses();
        CheckClearanceResponses();
        var experiment = new ExcavationExperiment();
        experiment.Prepare(ExperimentStart.Excavation, 42);
        experiment.Advance(60000);
        Check(experiment.AtExcavationStart, "Nestbau prepared");
        var initial = experiment.Session.Fork();
        foreach (int id in new[] { 0, 1, 8 })
        {
            var expected = initial.Fork();
            // Compare the unmodified game session with the selected study treatment.
            expected.SetExcavationRules(ExcavationStudy.Rules(id == 0 ? 5 : id));
            if (id != 0) experiment.Session.SetExcavationRules(ExcavationStudy.Rules(id));
            for (int step = 0; step < 7500; step++)
            {
                expected.Step();
                experiment.Session.Step();
                Check(experiment.Session.MaterialBalanced, "Balanced trip");
            }
            Compare(experiment.Session, expected);
            Check(!experiment.AtExcavationStart && experiment.Excavated > 0, "Work after baseline");
            experiment.Restore();
            Compare(experiment.Session, initial);
        }
        var colony = experiment.Session;
        for (int i = 0; i < 30000; i++) colony.Step();
        int walls = colony.WallSamples - initial.WallSamples;
        Check(colony.MaterialBalanced && walls > 0 && walls < colony.RemovedSamples - initial.RemovedSamples,
            "A chamber requires both wall and forward work with balanced soil");
        int diameter = LiveColonyExperiments.SideChamberDiameter(colony, out _);
        while (diameter == 0 && experiment.Elapsed < 60000)
        {
            for (int step = 0; step < 15000; step++) colony.Step();
            diameter = LiveColonyExperiments.SideChamberDiameter(colony, out _);
        }
        Check(diameter > 0 && colony.MaterialBalanced, "Separate cavity beyond a neck by +60000");
        experiment.Restore();
        Compare(experiment.Session, initial);
        Console.WriteLine("Nestbau factorial study, replay and reset passed");
    }
}
