using System;
using System.Numerics;
using Superorganism.Application;
using Superorganism.Presentation;

static void Check(bool success, string message)
{
    if (!success) throw new Exception(message);
}
var section = new SectionViewModel();
var point = new Vector3(1, -2, 3);
section.Focus(point, 2);
Check(section.Tracking && section.Height == 4 && section.Width > 7, "Frame");
section.Navigate(1, 0, 0, 2);
Check(section.Center == point && !section.Tracking && Vector3.Distance(section.Forward, Vector3.UnitX) < .00001f, "Pivot");
section.Navigate(0, 1, 1, 1);
section.Pan(.5f, .25f);
Check(Vector3.Distance(section.Center, new Vector3(1.75f, -1.75f, 2.5f)) < .00001f, "Relative travel");
section.Navigate(-1, 0, -1, 10);
Check(section.Includes(section.Center) && !section.Includes(section.Center + .08f * section.Forward), "Thin slab");
section.Navigate(0, 0, 1, 10);
Check(Math.Abs(section.Thickness - 3.75f) < .00001f, "Maximum thickness");
section.Magnify(.5f);
Check(section.Zoom == 1, "Zoom");
var control = new LiveColonySession();
var observed = new LiveColonySession();
for (int i = 0; i < 6500; i++)
{
    control.Step();
    observed.Step();
    section.Focus(observed.Queen().Position, 1);
    section.Navigate(1, 1, 0, .05f);
    section.Includes(observed.Chamber);
}
Check(control.Queen().Position == observed.Queen().Position && control.Energy == observed.Energy &&
    control.Hatched == observed.Hatched && control.SoilRevision == observed.SoilRevision &&
    control.DeliveredSugar == observed.DeliveredSugar, "Observer cannot change colony");
Console.WriteLine("Section geometry and observer independence passed");
if (Array.IndexOf(args, "colony") >= 0) Console.WriteLine(LiveColonyExperiments.Verify());

var volume = new Superorganism.Domain.SoilVolume();
foreach (int sign in new[] { -1, 1 })
{
    var edge = new Superorganism.Domain.FoundingNest.Cell(sign * 100000, 10, sign * 5000);
    for (int i = 0; i < 80; i++) volume.Set(new(edge.X, edge.Layer, edge.Z + i), true);
    Check(volume.Contains(edge, 80) && !volume.Contains(edge, 81), "Sparse signed coordinates and block edges");
    volume.Set(edge, false);
    Check(!volume.Contains(edge), "Plug");
    volume.Set(edge, true);
}
int count = 0;
foreach (var run in volume.Runs()) count += run.last - run.first + 1;
Check(count == 160, "Air volume");
Console.WriteLine("Sparse volume passed");

var trail = new Superorganism.Domain.ForagingTrail();
trail.Mark(Vector3.UnitZ, 20, 0);
Check(trail.Sample(Vector3.Zero, 20) == 0 && trail.Sample(Vector3.UnitZ, 20) > 0, "Spatial trail");
trail.Mark(Vector3.UnitZ, 340, 0);
trail.Mark(Vector3.Zero, 640, 0);
Check(trail.Sample(Vector3.UnitZ, 640) > 0 && trail.Sample(Vector3.UnitZ, 940) == 0, "Refreshed trail survives older marks");
Console.WriteLine("Spatial trail passed");
