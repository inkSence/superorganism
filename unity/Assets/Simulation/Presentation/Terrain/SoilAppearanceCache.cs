using System;
using Superorganism.Application;

namespace Superorganism.Presentation
{
    // One observer retains its current and previous plane. A different sampling
    // resolution or world invalidates both. Slab thickness does not affect the centres.
    internal sealed class SoilAppearanceCache
    {
        private sealed class Plane
        {
            public SectionGeometry Geometry;
            public int Day;
            public readonly SoilAppearance[] Pixels;
            public Plane(int size) => Pixels = new SoilAppearance[size];
        }

        private readonly int lanes;
        public SoilAppearanceCache(int lanes = 1) => this.lanes = Math.Clamp(lanes, 1, 4);

        private TerrainHistory world;
        private int width;
        private float[] depths;
        private double[] water;
        private (double density, double grain)[] fabric;
        private Plane current, previous;

        public int Hits { get; private set; }
        public int Reads { get; private set; }

        public ReadOnlySpan<SoilAppearance> Read(LiveColonySession session, SectionGeometry geometry, int w, int h)
        {
            if (w <= 0 || h <= 0) throw new ArgumentOutOfRangeException();
            const float step = LiveColonySession.SoilSpacing;
            if (world != session.Terrain || width != w || depths.Length != h)
            {
                width = w;
                depths = new float[h];
                water = new double[h * lanes];
                fabric = new (double, double)[h * lanes];
                for (int y = 0; y < h; y++)
                    depths[y] = (y + .5f) / h * LiveColonySession.SoilLayers * step;
                current = previous = null;
                world = session.Terrain;
            }
            bool Matches(Plane plane) => plane != null && geometry.Origin == plane.Geometry.Origin &&
                geometry.Right == plane.Geometry.Right;

            Reads++;
            if (!Matches(current)) (current, previous) = (previous, current);
            bool hit = Matches(current);
            if (hit) Hits++;
            int day = session.Surface.Day;
            if (hit && day == current.Day) return current.Pixels;

            current ??= new Plane(checked(w * h));
            var pixels = current.Pixels;
            // No simulation steps or Unity calls while reading these independent
            // column ranges. The calling thread joins before exposing the buffer.
            int count = hit || w < 64 ? 1 : lanes;
            void Fill(int lane)
            {
                var moisture = water.AsSpan(lane * h, h);
                var texture = fabric.AsSpan(lane * h, hit ? 0 : h);
                for (int x = w * lane / count; x < w * (lane + 1) / count; x++)
                {
                    float offset = ((x + .5f) / w - .5f) * SectionMask.Width * step;
                    var point = geometry.Origin + offset * geometry.Right;
                    session.ReadSoilColumn(point.X, point.Z, depths, moisture, texture);
                    for (int y = 0; y < h; y++)
                    {
                        int i = y * w + x;
                        pixels[i] = hit ? new SoilAppearance(moisture[y], pixels[i].Density, pixels[i].Grain) :
                            new SoilAppearance(moisture[y], texture[y].density, texture[y].grain);
                    }
                }
            }
            if (count == 1) Fill(0);
            else System.Threading.Tasks.Parallel.For(0, count, Fill);
            current.Geometry = geometry;
            current.Day = day;
            return pixels;
        }
    }
}
