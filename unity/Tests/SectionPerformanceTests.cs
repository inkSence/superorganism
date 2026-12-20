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
        public void End() { }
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
            for (int x = expected.FirstAir(y); x <= expected.LastAir(y); x++)
            for (int plane = -1; plane <= 1; plane++)
                Check(actual.IsAir(x, y, plane) == expected.IsAir(x, y, plane), "Air mask");
        }
    }

    public static void Run()
    {
        var nest = new FoundingNest(new SurfaceHabitat(), Array.Empty<Brood>(), ExcavationSettings.Workers);
        var history = new TerrainHistory(nest);
        nest.ChooseSite(FoundingNest.Width / 2, 42);
        var view = new SectionViewModel();
        view.Navigate(1, 0, 0, .73f);
        var geometry = new SectionGeometry(view);
        var partial = new SectionMask();
        var reference = new SectionMask();
        var projector = new SectionProjection();
        var parts = new Parts();
        var contour = new SectionContour(parts);
        int revision = -1;
        void Verify(bool full)
        {
            var change = history.Since(revision);
            Check(change.RequiresFullRead == full, "History validity");
            var area = geometry.AffectedBy(change);
            if (!full) Check(area.HasValue, "Local change");
            projector.Project(geometry, nest.AirRuns(area?.Top ?? 0, area?.Bottom ?? FoundingNest.Layers - 1), partial, area);
            projector.Project(geometry, nest.AirRuns(), reference);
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
        var remote = new SectionGeometry(view, view.Forward * 100);
        Check(!new SectionUpdatePlan(remote, history.Since(revision - 1), false, false).Rebuild, "Skip distant grip");
        Console.WriteLine("Batched excavation, seal, reopening and all contour parts match full projection");
    }
}
