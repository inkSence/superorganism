using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Superorganism.Application;

// All colonies of one seed fork the same real, freshly opened nursery.
// Finish each log atomically so a stopped stage can resume at trial boundaries.
internal static class ReturnStudy
{
    private static readonly int[] Volumes = { 250, 500, 1000, 1500, 2500, 4000 };
    private static readonly int[] Counts = { 10, 25, 50, 75, 100 };

    public static void Run(string[] args)
    {
        if (args.Length != 5) throw new ArgumentException("return-study DIRECTORY SEEDS IDS TICKS");
        string path = args[1];
        var seeds = args[2].Split(',').Select(int.Parse).ToArray();
        var ids = args[3].Split(',').Select(int.Parse).ToArray();
        int end = int.Parse(args[4]);
        if (end is not (30000 or 60000 or 90000 or 150000) ||
            seeds.Distinct().Count() != seeds.Length || ids.Distinct().Count() != ids.Length)
            throw new ArgumentException("Invalid horizon or duplicate jobs");
        foreach (int id in ids) ExcavationStudy.Rules(id);
        Directory.CreateDirectory(path);
        string manifest = Path.Combine(path, "plan.txt");
        string plan = string.Join("\n", args.Skip(2));
        string model = Path.Combine(path, "model.txt");
        string build = typeof(ReturnStudy).Module.ModuleVersionId.ToString();
        if (Directory.EnumerateFileSystemEntries(path).Any() &&
            (!File.Exists(manifest) || File.ReadAllText(manifest) != plan ||
             !File.Exists(model) || File.ReadAllText(model) != build))
            throw new ArgumentException("Use a fresh directory for a different build or study");
        File.WriteAllText(manifest, plan);
        File.WriteAllText(model, build);
        var starts = seeds.ToDictionary(seed => seed, seed =>
        {
            var experiment = new ExcavationExperiment();
            experiment.Prepare(ExperimentStart.Excavation, seed);
            experiment.Advance(60000);
            var s = experiment.Session;
            if (experiment.Failed || !experiment.AtExcavationStart || s.WorkerCount < 1)
                throw new InvalidOperationException($"Failed to reach Nestbau for {seed}");
            NestStudy.Save(s, path, seed, -1, 0);
            return s;
        });
        var trials = ids.SelectMany(id => seeds.Select(seed => (id, seed))).ToArray();
        Parallel.ForEach(trials, new ParallelOptions { MaxDegreeOfParallelism = 6 }, pair =>
        {
            var (id, seed) = pair;
            string log = Path.Combine(path, $"{seed}_{id}.csv");
            if (File.Exists(log)) return;
            using (var file = new StreamWriter(log + ".tmp"))
                Simulate(starts[seed], id, end, path, file);
            File.Move(log + ".tmp", log);
            Console.WriteLine($"Completed {id}/{seed}");
        });
    }

    private static void Simulate(LiveColonySession initial, int id, int end, string path, StreamWriter file)
    {
        var s = initial.Fork();
        s.SetExcavationRules(ExcavationStudy.Rules(id));
        double unit = Math.Pow(LiveColonySession.SoilSpacing / (double)SurfaceExperiment.Millimetre, 3);
        file.WriteLine("id,seed,ticks,checkpoint,workers,alive,mm3,loads,trips,empty,recalls,arrivals,recall_loads,retries,retry_loads,energy,haul_mm,feeds,sugar,brood");
        int volume = 0, count = 0;
        for (int tick = 1; tick <= end; tick++)
        {
            s.Step();
            int removed = s.OpenSamples - initial.OpenSamples;
            if (!s.MaterialBalanced || removed != s.RemovedSamples - initial.RemovedSamples)
                throw new InvalidOperationException($"Material mismatch {id}/{s.Seed} +{tick}");
            double mm3 = removed * unit;
            bool viable = s.QueenAlive && s.WorkerCount > 0;
            void Record(int checkpoint)
            {
                if (checkpoint != 0) NestStudy.Save(s, path, s.Seed, id, checkpoint);
                var w = s.WorkTrips;
                var e = s.ExcavationEffort;
                file.WriteLine(FormattableString.Invariant($"{id},{s.Seed},{tick},{checkpoint},{s.WorkerCount},{(viable ? 1 : 0)},{mm3:F6},{s.ExpansionCuts},{w.trips},{w.empty},{w.recalls},{w.arrivals},{w.recallLoads},{w.retries},{w.retryLoads},{e.energy:F6},{e.haul / SurfaceExperiment.Millimetre:F4},{s.WorkerFeeds-initial.WorkerFeeds},{s.SugarReturns-initial.SugarReturns},{s.BroodCount}"));
            }
            if (!viable) { Record(0); break; }
            while (volume < Volumes.Length && mm3 >= Volumes[volume]) Record(-Volumes[volume++]);
            while (count < Counts.Length && s.WorkerCount >= Counts[count]) Record(-Counts[count++]);
            if (tick <= 7500 && tick % 1500 == 0 || tick % 15000 == 0) Record(tick);
            else if (tick % 1000 == 0) Record(0);
        }
    }
}
