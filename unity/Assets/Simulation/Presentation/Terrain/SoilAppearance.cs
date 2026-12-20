using System;
using Superorganism.Application;

namespace Superorganism.Presentation
{
    public readonly struct SoilAppearance
    {
        public double Moisture { get; }
        public double Density { get; }
        public double Grain { get; }

        internal SoilAppearance(double moisture, double density, double grain) =>
            (Moisture, Density, Grain) = (moisture, density, grain);
    }

    // Sample the current plane at pixel centres, independently of texture resolution.
    public readonly struct SoilAppearanceRegion
    {
        private readonly LiveColonySession session;
        private readonly SectionGeometry geometry;

        private readonly SoilAppearanceCache cache;

        internal SoilAppearanceRegion(LiveColonySession session, SectionGeometry geometry, SoilAppearanceCache cache) =>
            (this.session, this.geometry, this.cache) = (session, geometry, cache);

        public ReadOnlySpan<SoilAppearance> Samples(int width, int height) =>
            cache.Read(session, geometry, width, height);

        public SoilAppearance Sample(int x, int y, int width, int height)
        {
            const float step = LiveColonySession.SoilSpacing;
            float offset = ((x + .5f) / width - .5f) * SectionMask.Width * step;
            float depth = (y + .5f) / height * LiveColonySession.SoilLayers * step;
            var point = geometry.Origin + offset * geometry.Right;
            var (density, grain) = session.SoilTexture(point.X, depth, point.Z);
            return new SoilAppearance(session.SoilWater(point.X, depth, point.Z), density, grain);
        }
    }
}
