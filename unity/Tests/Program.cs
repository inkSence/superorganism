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
Console.WriteLine("Section geometry passed");
if (Array.IndexOf(args, "colony") >= 0) Console.WriteLine(LiveColonyExperiments.Verify());
