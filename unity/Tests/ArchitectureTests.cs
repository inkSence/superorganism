using System;
using System.Numerics;
using Superorganism.Application;
using Superorganism.Domain;
using Superorganism.Presentation;

internal static class ArchitectureTests
{
    private static void Check(bool success, string reason)
    {
        if (!success) throw new InvalidOperationException(reason);
    }

    public static void Run()
    {
        var session = new LiveColonySession(42);
        var playback = new SimulationPlaybackService();
        var frames = new PresentationClock();
        frames.Presented(0);
        Check(!frames.Plan(0).Redraw, "Idle frame");
        frames.Invalidate();
        Check(frames.Plan(0).Redraw && !frames.Plan(0).Advanced && session.Tick == 0, "Camera without time");
        Check(playback.Advance(session, .00625f, _ => false) == 0, "Fractional tick");
        Check(playback.Advance(session, .00625f, _ => false) == 1, "Accumulate fractional tick");
        Check(frames.Plan(session.Tick).Advanced, "Independent presentation clock");
        Check(playback.Advance(session, .5f, _ => false) == 40 && playback.Backlog == 0, "Batch due ticks at 4x");
        playback.CycleSpeed();
        Check(playback.Advance(session, .5f, _ => false) == 48 && playback.Backlog == 32 &&
            playback.Advance(session, 0, _ => false) == 32, "Budget preserves excess time");
        int target = session.Tick + 7;
        Check(playback.Advance(session, 1, _ => session.Tick == target) == 7 &&
            playback.Advance(session, 0, _ => false) == 0 && session.Tick == target, "Exact event stop clears backlog");
        var regular = new LiveColonySession(42);
        var burst = regular.Fork();
        var steady = new SimulationPlaybackService();
        var slow = new SimulationPlaybackService();
        for (int i = 0; i < 5; i++)
        {
            int start = regular.Tick;
            for (int j = 0; j < 64; j++) steady.Advance(regular, 1f / 64, _ => false);
            foreach (float delta in new[] { .125f, .25f, .625f }) slow.Advance(burst, delta, _ => false);
            while (slow.Backlog > 0) slow.Advance(burst, 0, _ => false);
            Check(regular.Tick == start + 20 * steady.Scale.Factor && burst.Tick == regular.Tick &&
                burst.SoilRevision == regular.SoilRevision && burst.Energy == regular.Energy &&
                burst.OpenSamples == regular.OpenSamples && burst.MaterialBalanced, "Irregular pacing");
            steady.CycleSpeed();
            slow.CycleSpeed();
        }
        var reference = new LiveColonySession(42);
        for (int i = 0; i < session.Tick; i++) reference.Step();
        Check(session.Energy == reference.Energy && session.Queen().Position == reference.Queen().Position &&
            session.SoilRevision == reference.SoilRevision, "Playback and manual steps agree");
        var day = reference.Surface.Day;
        while (reference.Tick < LiveColonySession.TicksPerSurfaceDay - 1) reference.Step();
        Check(reference.Surface.Day == day, "Day does not change early");
        reference.Step();
        Check(reference.Surface.Day == day + 1, "The world advances its own day");
        Console.WriteLine("Playback, pacing and frame plans passed");

        var nest = new FoundingNest(new SurfaceHabitat(), Array.Empty<Brood>(), ExcavationSettings.Workers);
        var history = new TerrainHistory(nest);
        nest.ChooseSite(FoundingNest.Width / 2, 42);
        nest.Excavate();
        var change = history.Since(0);
        Check(change.HasRegion && !change.RequiresFullRead && change.Revision == 1 &&
            history.Since(0).HasRegion && !history.Since(1).HasRegion, "Read changes independently");
        foreach (var run in nest.AirRuns())
            Check(run.x >= change.Min.x && run.x <= change.Max.x && run.row >= change.Min.row &&
                run.row <= change.Max.row && run.first >= change.Min.z && run.last <= change.Max.z, "Grip bounds");
        while (nest.HasWork) if (nest.Excavate()) nest.Deposit();
        Check(history.Since(0).RequiresFullRead, "Expired history");
        int rev = nest.Revision;
        nest.FetchPlugMaterial();
        Check(nest.Seal() && history.Since(rev).HasRegion, "Seal bounds");
        while (nest.Sealed) nest.ClearPlug();
        Check(history.Since(rev + 1).HasRegion && nest.MaterialBalanced, "Opening bounds and material");
        var copy = session.Fork();
        int old = session.SoilRevision;
        for (int i = 0; i < 1000 && copy.SoilRevision == old; i++) copy.Step();
        Check(copy.Terrain.Revision > old && session.Terrain.Revision == old, "Independent fork histories");
        Console.WriteLine("Terrain change coverage and isolation passed");
        VerifySection();
    }

    private static void VerifySection()
    {
        var colony = new LiveColonySession(42);
        var view = new SectionViewModel();
        var output = new SurfaceProbe();
        var sections = new SectionUpdateService(new SectionProjection(), output);
        var first = sections.Update(colony, view);
        Check(first.PlaneChanged && first.RequiresFullRead && first.RefreshAppearance &&
            output.Frames == 1 && output.Paints == 1, "Initial surface");
        float depth = LiveColonySession.SoilLayers * LiveColonySession.SoilSpacing * .5f;
        var (density, grain) = colony.SoilTexture(0, depth, 0);
        Check(output.Centre.Density == density && output.Centre.Grain == grain &&
            output.Centre.Moisture == colony.SoilWater(0, depth, 0), "Soil channels at the centre");
        view.Pan(.1f, 1);
        view.Magnify(.9f);
        Check(!sections.Update(colony, view).Rebuild && output.Frames == 1, "Stationary sampling plane");
        colony.Reset(42);
        Check(sections.Update(colony, view).RequiresFullRead && output.Frames == 2,
            "Same revision in a new world");
        for (int i = 0; i < 1500 && colony.SoilRevision == 0; i++) colony.Step();
        var updated = sections.Update(colony, view);
        Check(updated.Rebuild && !updated.RequiresFullRead && updated.AffectedRegion.HasValue &&
            output.Walls > 0 && sections.Revision == colony.SoilRevision, "Grip and contour on the same frame");
        var bounds = updated.AffectedRegion.Value;
        Check(bounds.Left <= output.First && bounds.Right >= output.Last &&
            bounds.Top <= output.Top && bounds.Bottom >= output.Bottom, "Projected change covers the grip");
        var far = new SectionGeometry(view, Vector3.UnitZ * 10);
        Check(!far.AffectedBy(colony.Terrain.Since(0)).HasValue, "Distant change outside the slab");
        int tick = colony.Tick;
        view.Navigate(1, 0, 0, .35f);
        var rotated = sections.Update(colony, view);
        Check(rotated.PlaneChanged && rotated.RefreshAppearance && rotated.RequiresFullRead &&
            !rotated.AffectedRegion.HasValue && colony.Tick == tick, "Rotate while paused");
        var newDay = new SectionUpdatePlan(sections.Geometry, colony.Terrain.Since(sections.Revision), false, true);
        Check(newDay.RefreshAppearance && !newDay.Rebuild, "Day change without terrain change");
        sections.Invalidate();
        Check(sections.Update(colony, view).RequiresFullRead, "Restore after hiding the cut");
        Console.WriteLine("Section updates, contours and soil channels passed");
    }

    private sealed class SurfaceProbe : ISectionSurface
    {
        public int Frames, Paints, Walls, First, Last, Top, Bottom;
        public SoilAppearance Centre;
        private int polygons;

        public void Paint(SoilAppearanceRegion region)
        {
            Centre = region.Sample(0, 0, 1, 1);
            Paints++;
        }

        public void BeginPart(int index) { }

        public void Begin(SectionGeometry geometry, SectionMask mask, SectionRegion? region)
        {
            polygons = Walls = 0;
            First = SectionMask.Width;
            Top = LiveColonySession.SoilLayers;
            Last = Bottom = -1;
            for (int row = 0; row < LiveColonySession.SoilLayers; row++)
            {
                if (mask.LastAir(row) < 0) continue;
                First = Math.Min(First, mask.FirstAir(row));
                Last = Math.Max(Last, mask.LastAir(row));
                Top = Math.Min(Top, row);
                Bottom = row;
            }
        }

        public void Polygon(ReadOnlySpan<Vector3> outline, float recess, bool shoulder)
        {
            Check(outline.Length >= 3 && recess >= 0 && recess <= 1, "Valid contour");
            foreach (var vertex in outline) Check(float.IsFinite(vertex.LengthSquared()), "Finite vertex");
            if (recess == .7f) Walls++;
            polygons++;
        }

        public void End()
        {
            Check(polygons > 0, "Surface includes soil");
            Frames++;
        }
    }
}
