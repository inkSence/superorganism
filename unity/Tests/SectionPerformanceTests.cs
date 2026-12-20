using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Superorganism.Application;
using Superorganism.Domain;
using Superorganism.Presentation;

internal static class SectionPerformanceTests
{
    private static void Check(bool success, string reason)
    {
        if (!success) throw new InvalidOperationException(reason);
    }

    private sealed class Parts : ISectionSurface
    {
        private readonly Dictionary<int, List<float>> faces = new();
        private List<float> current;
        public void BeginPart(int index) => faces[index] = current = new();
        public void Paint(SoilAppearanceRegion region) { }
        public void Begin(SectionGeometry geometry, SectionMask mask, SectionRegion? region) { }
        public void Polygon(ReadOnlySpan<Vector3> outline, float recess, bool shoulder)
        {
            current.Add(outline.Length);
            current.Add(recess);
            current.Add(shoulder ? 1 : 0);
            foreach (var p in outline) { current.Add(p.X); current.Add(p.Y); current.Add(p.Z); }
        }
        public bool Fail;
        public void End()
        {
            if (Fail) throw new InvalidOperationException("Output failed");
        }
        public bool SameAs(Parts other) => faces.Count == other.faces.Count &&
            faces.All(p => p.Value.SequenceEqual(other.faces[p.Key]));
    }

    private static void Compare(SectionMask actual, SectionMask expected)
    {
        for (int x = 0; x < SectionMask.Width; x++)
            Check(actual.NearFloor(x) == expected.NearFloor(x), "Relief crest");
        for (int y = 0; y < LiveColonySession.SoilLayers; y++)
        {
            Check(actual.FirstAir(y) == expected.FirstAir(y) && actual.LastAir(y) == expected.LastAir(y), "Row bounds");
            Check(actual.FirstSample(y) == expected.FirstSample(y) && actual.LastSample(y) == expected.LastSample(y),
                "Profile bounds include scored contacts");
            for (int x = expected.FirstSample(y); x <= expected.LastSample(y); x++)
            {
                Check(actual.Profile(x, y).Equals(expected.Profile(x, y)), "Depth and partial contact");
                for (int plane = -1; plane <= 1; plane++)
                    Check(actual.IsAir(x, y, plane) == expected.IsAir(x, y, plane), "Air mask");
            }
        }
    }

    private static void CheckAppearance()
    {
        var session = new LiveColonySession(42);
        var cache = new SoilAppearanceCache(4);
        var view = new SectionViewModel();
        var start = new SectionGeometry(view);
        view.Navigate(1, 1, 0, .37f);
        void Verify(SectionGeometry plane, int width = 384, int height = 120)
        {
            var region = new SoilAppearanceRegion(session, plane, cache);
            var samples = region.Samples(width, height);
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                var a = samples[y * width + x];
                var b = region.Sample(x, y, width, height);
                Check(a.Density == b.Density && a.Grain == b.Grain && a.Moisture == b.Moisture,
                    $"Soil mismatch at {x},{y}");
            }
        }
        Verify(start);
        Verify(new SectionGeometry(view));
        Verify(start);
        for (int i = 0; i < LiveColonySession.TicksPerSurfaceDay; i++) session.Step();
        Verify(start);
        session = session.Fork();
        Verify(start);
        session.Reset(73);
        Verify(start);
        Verify(start, 12, 8);
        Check(cache.Hits == 2 && cache.Reads == 7, "Return and day change reuse fabric only in the same world");
        Console.WriteLine("Soil cache agrees with direct samples across day, plane, fork, world and sampling changes");
    }

    public static void Benchmark(int tick)
    {
        if (tick < 1) throw new ArgumentOutOfRangeException(nameof(tick));
        var session = new LiveColonySession(42);
        while (session.Tick < tick) session.Step();
        Console.WriteLine($"Detail {FoundingNest.Detail}, tick {tick}, {session.WorkerCount} workers");
        var reference = new SectionProjection();
        var indexed = new IndexedSectionProjection(4);
        var view = new SectionViewModel();
        view.Focus(session.Chamber, 1);
        var expected = new SectionMask();
        var actual = new SectionMask();
        var previous = new Parts();
        var contour = new SectionContour(previous);
        var watch = new System.Diagnostics.Stopwatch();
        double direct = 0, cached = 0, indexing = 0;
        int reads = 0;
        var framing = new GalleryFraming();
        var footprint = new NestFootprint(192);

        void Verify(bool full, int revision = -1)
        {
            var plane = new SectionGeometry(view);
            var change = session.Terrain.Since(revision);
            SectionRegion? area = full ? null : plane.AffectedBy(change);
            watch.Restart();
            reference.Project(plane, session.Terrain, expected, null, -1);
            direct += watch.Elapsed.TotalMilliseconds;
            watch.Restart();
            for (int y = 0; y < LiveColonySession.SoilLayers; y++)
                if (session.Terrain.RowRevision(y) > revision) session.Terrain.ReadRow(y);
            indexing += watch.Elapsed.TotalMilliseconds;
            watch.Restart();
            if (full || area.HasValue) indexed.Project(plane, session.Terrain, actual, area, revision);
            cached += watch.Elapsed.TotalMilliseconds;
            Compare(actual, expected);
            var check = new Parts();
            new SectionContour(check).Build(expected, plane.Thickness);
            if (full || area.HasValue) contour.Build(actual, plane.Thickness, area);
            Check(previous.SameAs(check), $"Contour at {view.Yaw} / {session.Tick}");
            Check(framing.Fit(session, view.Right, view.Aspect) ==
                new GalleryFraming().Fit(session, view.Right, view.Aspect), "Gallery camera bounds");
            if (footprint.Refresh(session))
            {
                var occupied = new bool[192 * 192];
                float spacing = LiveColonySession.SoilSpacing;
                foreach (var run in session.AirRuns())
                {
                    int x = 96 + (int)MathF.Round(((run.x - LiveColonySession.SoilWidth / 2) * spacing -
                        session.Chamber.X) * footprint.Scale);
                    int last = 96 + (int)MathF.Round(run.last * spacing * footprint.Scale);
                    for (int z = 96 + (int)MathF.Round(run.first * spacing * footprint.Scale); z <= last; z++)
                        occupied[z * 192 + x] = true;
                }
                for (int i = 0; i < occupied.Length; i++) Check(occupied[i] == footprint.IsOpen(i), "Map mismatch");
            }
            reads++;
        }
        void Report(string name)
        {
            Console.WriteLine($"{name}, {reads} views: reference {direct / reads:F3}, indexed {cached / reads:F3}, " +
                $"index refresh {indexing / reads:F3} ms/view");
            reads = 0;
            direct = cached = indexing = 0;
        }
        Verify(true);
        Report("Cold");
        actual.ReuseParts = true;
        for (int i = 0; i < 48; i++)
        {
            view.Navigate(1, 0, 0, 1f / 6);
            Verify(true);
        }
        Check(session.Tick == tick, "Paused rotation");
        Report("Rotation");
        actual.ReuseParts = false;
        view.Navigate(.00001f, 0, -1, 1);
        foreach (int drive in new[] { 1, -1 })
        for (int i = 0; i < 6; i++)
        {
            view.Navigate(0, drive, 0, .125f);
            Verify(true);
        }
        Report("Thin slab");
        view.Navigate(1, 0, 1, .61f);
        Verify(true);
        for (int i = 0; i < 30; i++)
        {
            int revision = session.SoilRevision;
            for (int j = 0; j < 8; j++) session.Step();
            Check(session.MaterialBalanced && session.QueenAlive, "Growing colony");
            Verify(session.Terrain.Since(revision).RequiresFullRead, revision);
        }
        Report("Growth");
    }

    public static void Run()
    {
        CheckAppearance();
        var output = new Parts();
        var observer = new SectionUpdateService(new IndexedSectionProjection(), output);
        var world = new LiveColonySession(42);
        var camera = new SectionViewModel();
        observer.Update(world, camera);
        while (world.Tick < 1500 && world.SoilRevision == 0) world.Step();
        output.Fail = true;
        bool failed = false;
        try { observer.Update(world, camera); }
        catch (InvalidOperationException e) when (e.Message == "Output failed") { failed = true; }
        Check(failed && observer.Revision == 0, "Failed output cannot advance the cursor");
        output.Fail = false;
        Check(observer.Update(world, camera).RequiresFullRead && observer.Revision == world.SoilRevision,
            "Full recovery after interrupted projection");
        var nest = new FoundingNest(new SurfaceHabitat(), Array.Empty<Brood>(), ExcavationSettings.Workers);
        var history = new TerrainHistory(nest);
        nest.ChooseSite(FoundingNest.Width / 2, 42);
        var view = new SectionViewModel();
        view.Navigate(1, 0, 0, .73f);
        var geometry = new SectionGeometry(view);
        var partial = new SectionMask();
        var reference = new SectionMask();
        var projector = new SectionProjection();
        var indexed = new IndexedSectionProjection(4);
        var parts = new Parts();
        var contour = new SectionContour(parts);
        int revision = -1;
        void Verify(bool full)
        {
            var change = history.Since(revision);
            Check(change.RequiresFullRead == full, "History validity");
            var area = geometry.AffectedBy(change);
            if (!full) Check(area.HasValue, "Local change");
            indexed.Project(geometry, history, partial, area, revision);
            projector.Project(geometry, history, reference, null, -1);
            Compare(partial, reference);
            contour.Build(partial, geometry.Thickness, area);
            var expected = new Parts();
            new SectionContour(expected).Build(reference, geometry.Thickness);
            Check(parts.SameAs(expected), "Partial geometry differs from complete contour");
            revision = change.Revision;
        }
        Verify(true);
        for (int i = 0; i < 16; i++) if (nest.Excavate()) nest.Deposit();
        Verify(false);
        while (nest.HasWork) if (nest.Excavate()) nest.Deposit();
        Verify(true);
        nest.FetchPlugMaterial();
        nest.Seal();
        Verify(false);
        while (nest.Sealed) nest.ClearPlug();
        Verify(false);
        Check(nest.MaterialBalanced, "Projection must preserve mass");
        nest.Deposit();
        var here = nest.Nursery;
        int radius = 5 * FoundingNest.Detail;
        var step = 4 * FoundingNest.Detail;
        while (SoilFace.Passage(nest, here, new FoundingNest.Cell(here.X + step, here.Layer), radius))
            here = new FoundingNest.Cell(here.X + step, here.Layer);
        var next = new FoundingNest.Cell(here.X + step, here.Layer);
        Check(nest.StartCut(here, next, radius, out var face), "Reserve contact");
        var contact = face.Next;
        int initial = nest.OpenSamples;
        nest.Loosen(here, face);
        long amount = nest.LooseUnits;
        Check(amount > 0 && !nest.IsOpen(contact) && nest.OpenSamples == initial, "Scored wall still blocks passage");
        Verify(false);
        nest.CancelCut(here);
        Check(nest.LooseUnits == amount && nest.MaterialBalanced, "Interrupted bite remains on site");
        Check(nest.StartCut(here, next, radius, out face), "Resume at the same face");
        while (!face.Clear) nest.UnloadPortion(nest.Bite(here, face, 200, 1));
        nest.CancelCut(here);
        Check(nest.IsOpen(contact) && nest.LooseUnits == 0 && nest.MaterialBalanced, "No abandoned or duplicated soil");
        Verify(history.Since(revision).RequiresFullRead);
        var remote = new SectionGeometry(view, view.Forward * 100);
        Check(!new SectionUpdatePlan(remote, history.Since(revision - 1), false, false).Rebuild, "Skip distant grip");
        Console.WriteLine("Batched excavation, seal, reopening and all contour parts match full projection");
    }
}
