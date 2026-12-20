using System;
using System.Collections.Generic;
using System.Linq;
using Superorganism.Application;
using Superorganism.Domain;
using Superorganism.Presentation;
using static Superorganism.Domain.FoundingNest;

internal static class ExcavationDetailTests
{
    private static void Check(bool success, string message)
    {
        if (!success) throw new InvalidOperationException(message);
    }

    public static void Grips()
    {
        var boundary = new SoilBoundary();
        var wall = new Cell(-4, 17, 15);
        boundary.Score(wall, 64);
        var fork = boundary.Copy();
        boundary.Score(wall, 128);
        Check(boundary.LooseUnits == 192 && fork.LooseUnits == 64 && boundary.Balanced(0), "Independent fractions");
        boundary.Collect(wall);
        Check(boundary.Balanced(1) && boundary.LooseUnits == 0 && !boundary.Contacts.Any(), "One complete sample");

        var cells = new Queue<Cell>();
        var contact = new Cell(-40, 30, -10);
        for (int x = -6; x <= 6; x++)
        for (int z = -6; z <= 6; z++)
        for (int y = -6; y <= 6; y++)
            if (y != 1) cells.Enqueue(new Cell(contact.X + x, contact.Layer + y, contact.Z + z));
        var grip = new MandibleGrip(cells);
        var portion = new Queue<Cell>();
        grip.Close(contact, .45, portion);
        Check(portion.Count > 1 && portion.Peek().Equals(contact), "Start at jaw contact");
        var visited = new HashSet<Cell>();
        foreach (var p in portion)
        {
            Check(p.Layer <= contact.Layer && (p.Centre - contact.Centre).Length() <= .22501 * WorldScale.Millimetre,
                "No leap across a gap or beyond jaw reach");
            Check(visited.Count == 0 || visited.Any(q => Math.Abs(q.X - p.X) + Math.Abs(q.Layer - p.Layer) +
                Math.Abs(q.Z - p.Z) == 1), "Contiguous bite");
            Check(visited.Add(p), "Single transfer");
        }
        Check(visited.All(p => visited.Contains(new Cell(contact.X + p.Z - contact.Z, p.Layer, contact.Z + p.X - contact.X))),
            "Equal jaw reach along X and Z");
    }

    public static void Measure()
    {
        foreach (int seed in new[] { 42, 17, 73 })
        {
            var session = new LiveColonySession(seed);
            var views = new List<(int angle, SectionViewModel view, SectionMask mask, IndexedSectionProjection projection)>();
            foreach (int angle in new[] { 0, 45, 90 })
            {
                var view = new SectionViewModel();
                view.Navigate(1, 0, 0, angle / SectionSettings.TurnDegrees);
                views.Add((angle, view, new SectionMask(), new IndexedSectionProjection()));
            }
            int[] visible = new int[3], maximum = new int[3], squares = new int[3];
            int changes = 0;
            int[] relief = new int[3];
            while (!session.Sealed && session.Tick < 10000)
            {
                int revision = session.SoilRevision;
                session.Step();
                Check(session.MaterialBalanced && session.QueenAlive, "Founding viability");
                if (revision == session.SoilRevision) continue;
                var box = session.Terrain.Since(revision);
                if (box.Max.row >= 190 * Detail) continue;
                changes++;
                for (int index = 0; index < views.Count; index++)
                {
                    var (_, view, mask, projection) = views[index];
                    var geometry = new SectionGeometry(view, session.Chamber);
                    var area = geometry.AffectedBy(box).Value;
                    var prior = new Dictionary<(int x, int y), CavityProfile>();
                    for (int y = box.Min.row; y <= box.Max.row; y++)
                    for (int x = area.Left; x <= area.Right; x++)
                        if (mask.IsAir(x, y)) prior.Add((x, y), mask.Profile(x, y));
                    projection.Project(geometry, session.Terrain, mask, area, revision);
                    int left = int.MaxValue, right = -1, top = int.MaxValue, bottom = -1, count = 0;
                    for (int y = box.Min.row; y <= box.Max.row; y++)
                    for (int x = area.Left; x <= area.Right; x++)
                    {
                        if (!mask.IsAir(x, y) || prior.ContainsKey((x, y))) continue;
                        count++;
                        left = Math.Min(left, x); right = Math.Max(right, x);
                        top = Math.Min(top, y); bottom = Math.Max(bottom, y);
                    }
                    if (count == 0)
                    {
                        if (prior.Any(pair => pair.Value.Back != mask.Profile(pair.Key.x, pair.Key.y).Back ||
                            pair.Value.Front != mask.Profile(pair.Key.x, pair.Key.y).Front)) relief[index]++;
                        continue;
                    }
                    visible[index]++;
                    maximum[index] = Math.Max(maximum[index], count);
                    int edge = 8 * Detail;
                    if (count == edge * edge && right - left + 1 == edge && bottom - top + 1 == edge) squares[index]++;
                }
            }
            Check(session.Sealed && changes > 0 && squares.Sum() == 0, "Closed chamber without block cuts");
            Check(relief.Min() > 0, "Wall depth changes before the contour moves");
            Console.WriteLine($"Depth alone {string.Join("/", relief)}");
            double volume = session.OpenSamples / Math.Pow(6 * Detail, 3);
            Console.WriteLine($"Detail {Detail}, volume {volume:F2} mm3, reserves {session.Reserves:F3}");
            Console.WriteLine($"Seed {seed}, sealed {session.Tick}, changes {changes}, visible {string.Join("/", visible)}, max {string.Join("/", maximum)}, squares {squares.Sum()}");
        }
    }
}
