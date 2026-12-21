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
        CheckPassageResponses();
        CheckClearanceResponses();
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
        var behaviour = new NestExpansion();
        Check(behaviour.ObserveContact(0, true) == 1, "First encounter");
        Check(behaviour.ObserveContact(160, true) == .5, "Continuous contact decays without reactivation");
        behaviour.ObserveContact(161, false);
        Check(behaviour.ObserveContact(162, true) > 1, "New encounter");
        behaviour.ObserveContact(163, false);
        Check(behaviour.ObserveContact(164, true) < 1.5, "Debounce brief interruptions");
        Check(behaviour.ObserveContact(1764, false) < .002, "Activation dissipates");

        var trials = Enumerable.Range(108, 256).Select(i => ExcavationSettings.Rules(i).Passage).ToList();
        Check(trials.Select(p => (p.WidthInBodies, p.Fidelity, p.ContactGain, p.AngularSpread,
            p.FreshnessGain, p.HalfLife, p.WideningChance, p.CrowdLimit)).Distinct().Count() == 256,
            "Full factorial passage study");
        Check(Enumerable.Range(-1, 109).All(i => ExcavationSettings.Rules(i).Passage == null),
            "Original controls remain isolated");
        var response = trials.Last();
        Check(response.Widening(12, 5, 0, 0) == 0 && response.Widening(40, 5, 2, .8) == 0 &&
            response.Widening(15, 5, 1, 0) > response.Widening(15, 4, 1, 0) &&
            response.Widening(15, 5, 1, 0) < response.Widening(15, 5, 1, .2),
            "Local congestion, body width and fresh soil");
        var nest = new FoundingNest(new SurfaceHabitat(), Array.Empty<Brood>(), ExcavationSettings.Rules(363));
        nest.ChooseSite(FoundingNest.Width / 2 - 80 * FoundingNest.Detail, 42);
        while (nest.HasWork)
            if (nest.Excavate()) nest.Deposit();
        int row = 30 * FoundingNest.Detail;
        int edge = nest.AirRuns(row, row).Where(run => run.x == nest.Entrance).Max(run => run.last) + 1;
        var here = new FoundingNest.Cell(nest.Entrance, row, edge - 3);
        var target = new FoundingNest.Cell(nest.Entrance, row, edge);
        Check(nest.SideSpace(here, 4, 0, 1) == 2 && nest.SideSpace(here, -4, 0, -1) == 2 &&
            nest.SideSpace(here, 0, 4, 1) > 5, "Side space relative to heading");
        nest.MarkDisturbance(here, target, 25);
        Check(nest.Disturbance(here, 25 + response.HalfLife, out var sensed) == .5 * response.FreshnessGain &&
            sensed.Equals(target) && nest.Disturbance(target, 25, out _) == 0 && nest.Options(here) == 0,
            "A local cue fades without making a passage");
        Console.WriteLine("Local contacts, fresh soil, clearance and 256 parameter combinations passed");
    }

    private static void CheckClearanceResponses()
    {
        var trials = Enumerable.Range(364, 12).Select(ExcavationSettings.Rules).ToArray();
        Check(trials.Select(r => (r.RecessWidth, r.SearchCost(4))).Distinct().Count() == 12 &&
            trials.All(r => r.Passage == null && r.RecessWidth > 0 && r.SearchCost(4) > 0),
            "Independent width and search responses");
        Check(Enumerable.Range(-1, 365).Select(ExcavationSettings.Rules).All(r => r.RecessWidth == 0),
            "Keep previous experiments unchanged");
        for (int id = 376; id <= 381; id++)
        {
            var rule = ExcavationSettings.Rules(id);
            Check(rule.RequireOpenPath == (id >= 379) && rule.SearchCost(4) == 3 &&
                rule.SearchCost(5) == 2 - (id - 376) % 3 && rule.SearchCost(8) == 0,
                "Crowding can cancel inhibition without extending the search");
        }
        foreach (int seed in new[] { 17, 42, 73 })
        {
            var front = LiveColonyExperiments.VisitFront(seed, 4, 372);
            Check(front.early > front.late && LiveColonyExperiments.VisitFront(seed, 0, 372).total == 0,
                $"Local clearance and contacts at {seed}");
        }
    }

    private static void CheckMemory()
    {
        var route = new System.Collections.Generic.Stack<System.Numerics.Vector3>();
        route.Push(System.Numerics.Vector3.Zero);
        route.Push(System.Numerics.Vector3.UnitX);
        var memory = new ExcavationMemory(route, System.Numerics.Vector3.UnitY, 300, 1);
        route.Clear();
        var rule = ExcavationSettings.Rules(674).Recall;
        var weakened = memory.Miss();
        Check(memory.Count == 2 && memory.Step(0) == System.Numerics.Vector3.Zero &&
            memory.Step(1) == System.Numerics.Vector3.UnitX, "Remember only the original, ordered approach");
        Check(weakened.Confidence(300, rule) == memory.Confidence(300, rule) / 2 &&
            memory.Confidence(300, rule) == rule.Fidelity && weakened.Miss() == null,
            "Failures do not change the memory held by a fork");
        Check(memory.Confidence(300 + rule.Lifetime, rule) == 0 &&
            memory.Confidence(300 + rule.Lifetime / 2, rule) < rule.Fidelity,
            "A productive face is eventually forgotten");
        var alternatives = Enumerable.Range(420, 255).Select(ExcavationSettings.Rules);
        Check(alternatives.Select(r => (r.BudChance, r.Chamber.RimChance, r.SearchCost(4),
            r.Recall.Retry, r.Recall.SenseWidth, r.Recall.Fidelity, r.Recall.Lifetime,
            r.Recall.StepsPerProbe)).Distinct().Count() == 255 && ExcavationSettings.Workers.Recall == null,
            "Distinct responses with unchanged default");
    }

    internal static void CheckExcavationTrials()
    {
        CheckMemory();
        var column = ExcavationSettings.Rules(675);
        Check(column.DeepSoil && !ExcavationSettings.Workers.DeepSoil && column.Descent == null &&
            Math.Abs(FoundingNest.Layers * FoundingNest.Spacing / SurfaceExperiment.Millimetre - 240) < .001,
            "Column control changes only the available soil depth");
        var gravity = ExcavationSettings.Rules(686).Descent;
        var contour = ExcavationSettings.Rules(693).Descent;
        Check(gravity.Inclination(0,0,false) > contour.Inclination(0,0,false) &&
              contour.Inclination(8,0,false) > contour.Inclination(8,0,true) &&
              gravity.LateralResponse(1.4,2) > gravity.LateralResponse(2.4,2) &&
              gravity.LateralResponse(1.4,6) == 0, "Local slope, resistance and room affect a digger");
        Check(Enumerable.Range(676,20).Select(ExcavationSettings.Rules)
            .Select(r => (r.Descent.Pitch,r.Descent.DepartureFork,r.Descent.SweepSteps,r.Descent.FollowSlope,r.BudChance))
            .Distinct().Count() == 20, "Twenty distinct shaft responses");
        var shortWalk = ExcavationSettings.Rules(696).Descent;
        var longWalk = ExcavationSettings.Rules(697).Descent;
        Check(contour.SideReadiness(0) == 1 && shortWalk.SideReadiness(80) == .5 &&
              longWalk.SideReadiness(80) < shortWalk.SideReadiness(80) &&
              longWalk.SideReadiness(80) > longWalk.SideReadiness(40), "Individual outbound effort modulates lateral digging");
        var fine = Enumerable.Range(412, 8).Select(ExcavationSettings.Rules).ToArray();
        Check(fine.Select(r => (r.BudChance, r.Chamber.RimChance, r.SearchCost(4), r.JunctionCost))
            .Distinct().Count() == 8 && fine.All(r => r.Geometry == ExcavationSettings.Workers.Geometry &&
                r.Chamber.ExtraSteps == 2 && r.Chamber.FanAngle == .45 && r.SearchCost(7) == 0),
            "Fine soil trials vary behaviour independently of physical grip size");
        var candidate = ExcavationSettings.Rules(415);
        Check(candidate.SearchCost(4) == 3 && candidate.SearchCost(5) == 2 &&
            candidate.JunctionCost == 0 && candidate.Chamber.RimChance == .75 &&
            candidate.Chamber.ProbeSteps == 4 && ExcavationSettings.Rules(419).JunctionCost == 3 * NestExpansion.Probes,
            "Rim probes and local inhibition at the current travel resolution");
        var experiment = new ExcavationExperiment();
        Check(!experiment.CanChooseTrial && experiment.Trial == 415, "Founding starts with rule 415");
        experiment.Prepare(ExperimentStart.Excavation, 42);
        experiment.Advance(60000);
        Check(experiment.CanChooseTrial && experiment.Trial == 415, "Nestbau starts with rule 415");
        var initial = experiment.Session.Fork();
        var explicitDefault = initial.Fork();
        explicitDefault.SetExcavationRules(candidate);
        Check(!ExcavationSettings.Rules(ExcavationSettings.Control).LocalForks, "Keep the original control");
        for (int i = 0; i < 7500; i++)
        {
            experiment.Session.Step();
            explicitDefault.Step();
        }
        Compare(experiment.Session, explicitDefault);
        experiment.Restore();
        for (int id = -1; id <= ExcavationSettings.LastTrial; id++)
            experiment.ChooseTrial(id);
        Compare(experiment.Session, initial);
        Check(!experiment.PassageTrial, "Recess rules have no passage toggles");
        experiment.ChooseTrial(363);
        for (int bit = 0; bit < 8; bit++)
        {
            experiment.ToggleResponse(bit);
            Check(!experiment.HighResponse(bit) && experiment.Trial == 363 - (1 << bit), "Toggle exactly one response");
            experiment.ToggleResponse(bit);
        }
        foreach (int id in new[] { -1, 25, 56, 79, 108, 363, 372, 376, 381, 387, 394, 410, 411, 415, 419, 420,
            674, 675, 681, 686, 693, 695, 696, 697, ExcavationSettings.JunctionTrial,
            ExcavationSettings.DeepGalleryTrial, ExcavationSettings.ChamberTrial, 701 })
        {
            experiment.ChooseTrial(id);
            var expected = initial.Fork();
            expected.SetExcavationRules(ExcavationSettings.Rules(id));
            // A low widening response needs enough traffic after the first narrow galleries form.
            int duration = experiment.PassageTrial ? 15000 : 7500;
            for (int i = 0; i < duration; i++)
            {
                experiment.Session.Step();
                expected.Step();
            }
            Compare(experiment.Session, expected);
            if (experiment.PassageTrial)
            {
                var effort = experiment.Session.ExcavationEffort;
                Check(effort == expected.ExcavationEffort && effort.energy > 0 && effort.haul > 0 &&
                    experiment.Widened > 0 && experiment.Widened <= experiment.Excavated, $"Real flank cuts and loaded return at {id}, {effort}, {experiment.Excavated} mm³");
            }
            if (id >= ExcavationSettings.FirstMemoryTrial && id < ExcavationSettings.ColumnControl)
            {
                var trips = experiment.Session.WorkTrips;
                Check(trips.recalls > 0 && trips.arrivals <= trips.recalls &&
                    trips.recallLoads > 0 && trips.recallLoads <= trips.arrivals &&
                    trips.retryLoads <= trips.retries, $"Actual remembered returns at {id}: {trips}");
            }
            if (experiment.PassageTrial || id >= ExcavationSettings.FirstChamberTrial)
            {
                var fork = experiment.Session.Fork();
                for (int i = 0; i < 1000; i++)
                {
                    experiment.Session.Step();
                    fork.Step();
                }
                Compare(experiment.Session, fork);
                Check(fork.WorkTrips == experiment.Session.WorkTrips && fork.ExcavationEffort == experiment.Session.ExcavationEffort, "Forked effort diverged");
            }
            Check(!experiment.CanChooseTrial && experiment.Trial == id && experiment.Excavated > 0,
                "Trial is fixed while workers excavate");
            try
            {
                experiment.ChooseTrial(-1);
                throw new Exception("Mid-run rule change accepted");
            }
            catch (InvalidOperationException) { }
            experiment.Restore();
            Check(experiment.Trial == 415 && experiment.Widened == 0 && experiment.Session.ExcavationEffort == default, "Restore rule 415");
            Compare(experiment.Session, initial);
        }
        var colony = experiment.Session;
        for (int i = 0; i < 30000; i++) colony.Step();
        int walls = colony.WallSamples - initial.WallSamples;
        Check(colony.MaterialBalanced && walls > 0 && walls < colony.RemovedSamples - initial.RemovedSamples,
            "A chamber requires both wall and forward work with balanced soil");
        Check(LiveColonyExperiments.SideChamberDiameter(colony, out _) > 0, "Separate cavity beyond a neck");
        experiment.Restore();
        Compare(experiment.Session, initial);
        Console.WriteLine("Nestbau rule selection, replay and reset passed");
    }
}
