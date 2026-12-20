using System;
using System.Linq;
using System.Numerics;
using Superorganism.Application;
using Superorganism.Presentation;

internal static class FoundingShaftTests
{
    private static void Check(bool success, string message)
    {
        if (!success) throw new Exception(message);
    }

    public static void Run(LiveColonySession session)
    {
        // The default overview opens before the queen chooses a site. Seed 42
        // places the shaft beyond half the default slab width from the origin.
        var view = new SectionViewModel();
        var center = new Vector3(0, -1.25f, 0);
        view.Focus(center, 2, orbitShaft: true);
        view.Magnify(.8f);
        var pivot = session.Chamber;
        Check(session.SiteChosen && Math.Abs(pivot.X) > view.Thickness / 2, "Off-centre founding site");
        int tick = session.Tick;
        var projection = new IndexedSectionProjection();
        var mask = new SectionMask();
        var reference = new SectionMask();
        const int scale = LiveColonySession.SoilDetail / 2;
        const int rows = 370 * scale;
        var runs = session.Terrain.AirRuns().Where(r => r.row < rows).ToArray();
        int[] widest = new int[rows], thinnest = Enumerable.Repeat(int.MaxValue, rows).ToArray();
        var full = new SectionProjection();
        int narrowest = int.MaxValue;
        // The former overview clipped one side at 82 degrees and lost whole rows at 84.
        foreach (int angle in new[] { 0, 45, 80, 81, 82, 83, 84, 85, 89, 90, 135, 180, 270, 360 })
        {
            view.Navigate(1, 0, 0, (angle - view.Yaw) / SectionSettings.TurnDegrees, pivot);
            Check(Math.Abs(view.Distance(pivot)) < .00001f && view.Center.Y == center.Y &&
                Math.Abs(Vector3.Dot(view.Center - pivot, view.Right) + pivot.X) < .00001f,
                $"Shaft stays in the cut and at the same screen position at {angle} degrees");
            var plane = new SectionGeometry(view);
            projection.Project(plane, session.Terrain, mask, null, -1);
            // A thick reference slab contains the entire shaft even if the pivot drifts.
            var wide = new SectionViewModel();
            wide.Navigate(1, 0, 1, angle / SectionSettings.TurnDegrees);
            wide.Navigate(0, 0, 1, 5);
            full.Project(new SectionGeometry(wide, plane.Origin), runs, reference);
            for (int row = 10 * scale; row < rows; row++)
            {
                int width = mask.LastAir(row) - mask.FirstAir(row) + 1;
                narrowest = Math.Min(width, narrowest);
                thinnest[row] = Math.Min(width, thinnest[row]);
                widest[row] = Math.Max(width, widest[row]);
                Check(width > 0 && mask.FirstAir(row) == reference.FirstAir(row) &&
                    mask.LastAir(row) == reference.LastAir(row), $"Unclipped shaft at {angle} degrees, row {row}");
            }
        }
        Check(session.Tick == tick && Vector3.Distance(view.Center, center) < .00001f, "Paused round trip");
        double ratio = Enumerable.Range(10 * scale, 360 * scale).Min(y => thinnest[y] / (double)widest[y]);
        // A square would fall to about 71% even when perfectly centred.
        Check(ratio > .75, "The shaft should remain rounded in diagonal views");
        Console.WriteLine($"Shaft orbit: 14 angles, {360 * scale} rows, minimum {narrowest} samples, worst ratio {ratio:P1}");

        view.Navigate(0, 1, 0, 1, pivot);
        var free = view.Center;
        view.Navigate(1, 0, 0, 2, pivot);
        Check(view.Center == free && !view.Includes(pivot), "Travel releases the shaft for free cuts");
        view.Focus(center, 2, orbitShaft: true);
        view.Pan(.15f, .1f);
        free = view.Center;
        view.Navigate(-1, 0, 0, 1, pivot);
        Check(view.Center == free, "Manual pan releases shaft orbit");
        view.Focus(center, 2);
        view.Navigate(1, 0, 0, 1, pivot);
        Check(view.Center == center, "Other subjects retain their own pivot");
    }
}
