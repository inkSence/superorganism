using System;
using System.Numerics;
using System.Linq;
using Superorganism.Application;
using Superorganism.Domain;
using Superorganism.Presentation;

static void Check(bool success, string message)
{
    if (!success) throw new Exception(message);
}
if (args.Length > 0 && args[0] is "nest-study" or "passage-study" or "front-study" or "chamber-study")
{
    try
    {
        if (args[0] == "front-study") NestStudy.CompareFronts(args);
        else NestStudy.Run(args);
    }
    catch (Exception problem) when (problem is ArgumentException or FormatException or OverflowException)
    {
        Console.Error.WriteLine(problem.Message);
        Environment.ExitCode = 2;
    }
    return;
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
if (Array.IndexOf(args, "experiment") >= 0) ExperimentTests.Run();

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

var slab = new SectionProjection();
var camera = new SectionViewModel();
var offsets = new[] { (LiveColonySession.SoilWidth / 2 + 60, 35, -10, 9) };
int mid = SectionProjection.Width / 2;
slab.Project(camera, default, offsets);
Check(slab.IsAir(mid + 60, 35) && !slab.IsAir(mid, 35), "Frontal section");
var headOn = new SectionViewModel();
headOn.Navigate(1, 0, 0, .001f);
slab.Project(headOn, default, offsets);
Check(slab.IsAir(mid + 60, 35, -1) && slab.IsAir(mid + 60, 35, 1), "Relief beside frontal view");
camera.Navigate(1, 0, 0, 2);
slab.Project(camera, default, offsets);
Check(slab.LastAir(35) < 0, "Outside slab");
camera.Navigate(0, 1, 0, 1);
slab.Project(camera, camera.Center, offsets);
Check(slab.IsAir(mid - 9, 35) && slab.IsAir(mid + 10, 35), "Depth run after rotation");
for (int i = 0; i < 360; i++)
{
    camera.Navigate(1, 0, 0, 1f / 45);
    slab.Project(camera, camera.Center, offsets);
    Check(slab.IsAir(mid, 35), "No hole at pivot");
}
Console.WriteLine("Rotating section passed");

// A cocoon placed or released away from the original midplane must stay there.
static FoundingNest ExcavateChamber(int seed)
{
    var chamber = new FoundingNest(new SurfaceHabitat(), Array.Empty<Brood>(), ExcavationSettings.Workers);
    chamber.ChooseSite(FoundingNest.Width / 2 - 80, seed);
    while (chamber.HasWork)
        if (chamber.Excavate()) chamber.Deposit();
    Check(chamber.MaterialBalanced, "Founding soil accounted for");
    return chamber;
}

var nest = ExcavateChamber(17);
var air = nest.AirRuns().Where(r => r.row >= FoundingNest.ChamberCentre).ToHashSet();
Check(air.SetEquals(ExcavateChamber(17).AirRuns().Where(r => r.row >= FoundingNest.ChamberCentre)),
    "Repeatable chamber at the same site");
Check(!air.SetEquals(ExcavateChamber(42).AirRuns().Where(r => r.row >= FoundingNest.ChamberCentre)),
    "Individual founding contours at the same site");
Check(air.Any(r => !air.Contains((2 * nest.Entrance - r.x, r.row, r.first, r.last))),
    "Independent chamber flanks");
Check(air.Select(r => r.last - r.first).Distinct().Count() > 10, "Tapered depth profile");
Console.WriteLine("Individual founding chamber passed");
foreach (int z in new[] { -4, 4 })
{
    var chamber = new FoundingNest.Cell(nest.Entrance, FoundingNest.ChamberCentre, z);
    Check(nest.IsOpen(chamber), "Off-centre chamber");
    Check(nest.FindShelf(chamber, .16f, out var shelf) && shelf.Z == z, "Shelf retains depth");
    var landing = nest.Landing(chamber.Centre, .16f, out _);
    Check(landing.Z == chamber.Centre.Z, "Landing retains depth");
    Check(nest.SettleDropped(landing, .16f).Z == landing.Z, "Settling retains depth");
}
Console.WriteLine("Off-centre brood placement passed");
