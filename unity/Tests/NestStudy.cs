using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using Superorganism.Application;
using Superorganism.Domain;

internal static class NestStudy
{
    public static void CompareFronts(string[] args)
    {
        if (args.Length != 3) throw new ArgumentException("front-study SEEDS VARIANTS");
        var seeds = args[1].Split(',').Select(int.Parse).ToArray();
        var ids = args[2].Split(',').Select(int.Parse).ToArray();
        var trials = ids.SelectMany(id => seeds.Select(seed => (id, seed))).ToArray();
        var rows = new string[trials.Length];
        Parallel.For(0, trials.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, i =>
        {
            var (id, seed) = trials[i];
            var front = LiveColonyExperiments.VisitFront(seed, 4, id);
            int quiet = LiveColonyExperiments.VisitFront(seed, 0, id).total;
            rows[i] = $"{id},{seed},{front.early},{front.late},{quiet}";
        });
        Console.WriteLine("id,seed,early,late,without_contacts");
        foreach (var row in rows) Console.WriteLine(row);
    }

    public static void Run(string[] args)
    {
        bool passage = args[0] == "passage-study";
        bool chambers = args[0] == "chamber-study";
        if (args.Length < 2 || args.Length > (passage || chambers ? 4 : 5))
            throw new ArgumentException($"{args[0]} DIRECTORY [SEEDS] [VARIANTS]" + (passage || chambers ? "" : " [VOLUME_MM3]"));
        string path = args[1];
        Directory.CreateDirectory(path);
        // Never mix checkpoints from different parameter sets or partial runs.
        if ((passage || chambers) && Directory.EnumerateFileSystemEntries(path).Any())
            throw new ArgumentException("Use an empty directory for a new study");
        int[] seeds = args.Length > 2 ? args[2].Split(',').Select(int.Parse).ToArray() : passage ? new[] { 17, 42, 73, 40, 41 } : new[] { 17, 42, 73 };
        int[] ids = args.Length > 3 ? args[3].Split(',').Select(int.Parse).ToArray() : chambers
            ? new[] { 79, 372, 387, 394, 410 }
            : passage
            ? new[] { -1, 79 }.Concat(Enumerable.Range(ExcavationSettings.FirstPassageTrial, 256)).ToArray()
            : Enumerable.Range(-1, ExcavationSettings.FirstPassageTrial + 1).ToArray();
        int volume = args.Length > 4 ? int.Parse(args[4]) : 0;
        if (passage && !ids.Contains(ExcavationSettings.Control))
            throw new ArgumentException("Passage study requires the normal control (-1)");
        if (seeds.Distinct().Count() != seeds.Length) throw new ArgumentException("Duplicate seeds");
        foreach (int id in ids) ExcavationSettings.Rules(id);
        if (volume < 0 || ids.Distinct().Count() != ids.Length) throw new ArgumentException("Invalid trial list or volume");
        double sampleVolume = Math.Pow(LiveColonySession.SoilSpacing / (double)SurfaceExperiment.Millimetre, 3);
        var starts = seeds.ToDictionary(seed => seed, seed =>
        {
            var experiment = new ExcavationExperiment();
            experiment.Prepare(ExperimentStart.Excavation, seed);
            experiment.Advance(60000);
            var s = experiment.Session;
            if (experiment.Failed || !s.Reached(ExperimentStart.Excavation) || s.WorkerCount < 1)
                throw new InvalidOperationException($"Failed to reach Nestbau for {seed}");
            Console.WriteLine($"Nestbau {seed}: {s.WorkerCount} workers at tick {s.Tick}");
            Save(s, path, seed, -1, 0);
            return s;
        });
        Parallel.ForEach(ids.SelectMany(id => seeds.Select(seed => (id, seed))),
            new ParallelOptions { MaxDegreeOfParallelism = Math.Min(6, Environment.ProcessorCount) }, trial =>
        {
            var (id, seed) = trial;
            var start = starts[seed];
            var s = start.Fork();
            s.SetExcavationRules(ExcavationSettings.Rules(id));
            int checkpoint = 0;
            int[] targets = { 200, 400, 700, 1000 };
            using var log = passage ? new StreamWriter(Path.Combine(path, $"{seed}_{id}.csv")) : null;
            using var work = chambers ? new StreamWriter(Path.Combine(path, $"{seed}_{id}_work.csv")) : null;
            work?.WriteLine("id,seed,ticks,workers,wall,advance");
            log?.WriteLine("ticks,workers,mm3,loads,energy,haul_mm,widened_mm3,yields,feeds,exchanges,returns,trail");
            for (int tick = 1; tick <= 30000; tick++)
            {
                s.Step();
                if (!s.MaterialBalanced || !s.QueenAlive || s.WorkerCount == 0)
                    throw new InvalidOperationException($"Invalid colony {seed}/{id} at {tick}");
                if (work != null && (tick is 15000 or 30000 || tick <= 7500 && tick % 1500 == 0))
                {
                    int walls = s.WallSamples - start.WallSamples;
                    int advance = s.RemovedSamples - start.RemovedSamples - walls;
                    work.WriteLine($"{id},{seed},{tick},{s.WorkerCount},{walls},{advance}");
                    if (tick < 7500) Save(s, path, seed, id, tick);
                }
                if (passage)
                {
                    double mm3 = (s.OpenSamples - start.OpenSamples) * sampleVolume;
                    if (checkpoint < targets.Length && mm3 >= targets[checkpoint])
                        Save(s, path, seed, id, -targets[checkpoint++]);
                    if (tick % 500 == 0)
                    {
                        var cost = s.ExcavationEffort;
                        double distance = cost.haul / SurfaceExperiment.Millimetre;
                        log.WriteLine(FormattableString.Invariant($"{tick},{s.WorkerCount},{mm3:F5},{s.ExpansionCuts},{cost.energy:F6},{distance:F3},{cost.widened * sampleVolume:F5},{cost.yields},{s.WorkerFeeds - start.WorkerFeeds},{s.WorkerExchanges - start.WorkerExchanges},{s.SugarReturns - start.SugarReturns},{s.TrailChoices - start.TrailChoices}"));
                    }
                }
                if (volume > 0)
                {
                    if ((s.OpenSamples - start.OpenSamples) * sampleVolume < volume) continue;
                    Save(s, path, seed, id, -volume);
                    Console.WriteLine($"Matched {id}/{seed} at +{tick}");
                    return;
                }
                if (!passage && s.Tick == 36000) MeasureSphere(s, id);
                if (tick is 7500 or 15000 or 30000) Save(s, path, seed, id, tick);
            }
            if (volume > 0) throw new InvalidOperationException($"Volume not reached in {seed}/{id}");
            Console.WriteLine($"Completed {id}/{seed} at {s.Tick}, {s.OpenSamples - start.OpenSamples} new samples");
            // Compare with the production regression at its absolute tick,
            // even when a seed reaches the experiment unusually early.
            if (!passage && s.Tick < 36000)
            {
                while (s.Tick < 36000) s.Step();
                MeasureSphere(s, id);
            }
        });
    }

    private static void MeasureSphere(LiveColonySession s, int id)
    {
        int sphere = LiveColonyExperiments.SideChamberDiameter(s, out double alignment);
        Console.WriteLine($"Sphere {id} {s.Seed} {sphere} axis {alignment:F3} shares {s.WorkerExchanges} cues {s.TrailChoices}");
    }

    internal static void Save(LiveColonySession s, string path, int seed, int id, int tick)
    {
        using var file = File.Create(Path.Combine(path, $"{seed}_{id}_{tick}.gz"));
        using var zip = new GZipStream(file, CompressionLevel.Fastest);
        using var output = new BinaryWriter(zip);
        int origin = FoundingNest.GalleryCell(s.Chamber).X;
        output.Write(s.Tick);
        output.Write(s.WorkerCount);
        output.Write(s.OpenSamples);
        output.Write(LiveColonySession.SoilSpacing / (double)SurfaceExperiment.Millimetre);
        foreach (var (x, y, first, last) in s.AirRuns())
        {
            output.Write(x - origin);
            output.Write(y);
            output.Write(first);
            output.Write(last);
        }
    }
}
