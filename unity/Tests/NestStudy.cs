using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using Superorganism.Application;
using Superorganism.Domain;

internal static class NestStudy
{
    public static void Run(string[] args)
    {
        if (args.Length < 2)
            throw new ArgumentException("nest-study DIRECTORY [SEEDS] [VARIANTS] [VOLUME_MM3]");
        string path = args[1];
        Directory.CreateDirectory(path);
        int[] seeds = args.Length > 2 ? args[2].Split(',').Select(int.Parse).ToArray() : new[] { 17, 42, 73 };
        int[] ids = args.Length > 3 ? args[3].Split(',').Select(int.Parse).ToArray() : Enumerable.Range(-1, ExcavationSettings.LastTrial + 2).ToArray();
        int volume = args.Length > 4 ? int.Parse(args[4]) : 0;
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
            for (int tick = 1; tick <= 30000; tick++)
            {
                s.Step();
                if (!s.MaterialBalanced || !s.QueenAlive || s.WorkerCount == 0)
                    throw new InvalidOperationException($"Invalid colony {seed}/{id} at {tick}");
                if (volume > 0)
                {
                    if ((s.OpenSamples - start.OpenSamples) * sampleVolume < volume) continue;
                    Save(s, path, seed, id, -volume);
                    Console.WriteLine($"Matched {id}/{seed} at +{tick}");
                    return;
                }
                if (s.Tick == 36000) MeasureSphere(s, id);
                if (tick is 7500 or 15000 or 30000) Save(s, path, seed, id, tick);
            }
            if (volume > 0) throw new InvalidOperationException($"Volume not reached in {seed}/{id}");
            Console.WriteLine($"Completed {id}/{seed} at {s.Tick}, {s.OpenSamples - start.OpenSamples} new samples");
            // Compare with the production regression at its absolute tick,
            // even when a seed reaches the experiment unusually early.
            if (s.Tick < 36000)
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

    private static void Save(LiveColonySession s, string path, int seed, int id, int tick)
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
