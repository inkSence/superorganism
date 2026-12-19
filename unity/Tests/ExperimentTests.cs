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

    private static void CheckExcavationTrials()
    {
        var experiment = new ExcavationExperiment();
        Check(!experiment.CanChooseTrial, "Founding uses normal rules");
        experiment.Prepare(ExperimentStart.Excavation, 42);
        experiment.Advance(60000);
        Check(experiment.CanChooseTrial, "Choose before the first bite");
        var initial = experiment.Session.Fork();
        for (int id = -1; id <= ExcavationSettings.LastTrial; id++)
            experiment.ChooseTrial(id);
        Compare(experiment.Session, initial);
        foreach (int id in new[] { 25, 56, 79 })
        {
            experiment.ChooseTrial(id);
            var expected = initial.Fork();
            expected.SetExcavationRules(ExcavationSettings.Rules(id));
            for (int i = 0; i < 7500; i++)
            {
                experiment.Session.Step();
                expected.Step();
            }
            Compare(experiment.Session, expected);
            Check(!experiment.CanChooseTrial && experiment.Trial == id && experiment.Excavated > 0,
                "Trial is fixed while workers excavate");
            try
            {
                experiment.ChooseTrial(-1);
                throw new Exception("Mid-run rule change accepted");
            }
            catch (InvalidOperationException) { }
            experiment.Restore();
            Check(experiment.Trial == -1, "Restore control");
            Compare(experiment.Session, initial);
        }
        Console.WriteLine("Nestbau rule selection, replay and reset passed");
    }
}
