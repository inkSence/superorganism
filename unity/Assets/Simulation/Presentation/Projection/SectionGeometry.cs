using System;
using System.Numerics;
using Superorganism.Application;

namespace Superorganism.Presentation
{
    // Geometry is immutable for one projection. Panning along the cut keeps
    // the sampling plane stationary until its lateral anchor changes.
    public readonly struct SectionGeometry
    {
        public Vector3 Origin { get; }
        public Vector3 Forward { get; }
        public Vector3 Right { get; }
        public float Thickness { get; }

        public SectionGeometry(SectionViewModel view) : this(view,
            view.Forward * Vector3.Dot(view.Center, view.Forward) +
            view.Right * (MathF.Round(Vector3.Dot(view.Center, view.Right) / 4) * 4)) { }

        public SectionGeometry(SectionViewModel view, Vector3 origin) =>
            (Origin, Forward, Right, Thickness) = (origin, view.Forward, view.Right, view.Thickness);

        public bool SamePlane(SectionGeometry other) =>
            Thickness == other.Thickness && Vector3.DistanceSquared(Forward, other.Forward) < 1e-10f &&
            Vector3.DistanceSquared(Origin, other.Origin) < 1e-10f;

        public bool Includes(Vector3 position) =>
            Math.Abs(Vector3.Dot(position - Origin, Forward)) <= Thickness * .5f;

        public SectionRegion? AffectedBy(TerrainChangeSet change)
        {
            if (!change.HasRegion) return null;
            const float step = LiveColonySession.SoilSpacing;
            // Project the whole changed box, including half a sample on each side.
            var lo = new Vector3(change.Min.x - LiveColonySession.SoilWidth / 2, 0, change.Min.z);
            var hi = new Vector3(change.Max.x - LiveColonySession.SoilWidth / 2, 0, change.Max.z);
            var centre = (lo + hi) * .5f - Origin / step;
            var extent = (hi - lo + Vector3.One) * .5f;
            float depth = Vector3.Dot(extent, Vector3.Abs(Forward));
            if (Math.Abs(Vector3.Dot(centre, Forward)) > Thickness / (2 * step) + depth) return null;
            float x = SectionMask.Width / 2 + Vector3.Dot(centre, Right);
            float half = Vector3.Dot(extent, Vector3.Abs(Right));
            return SectionRegion.WithContourMargin(x - half, x + half, change.Min.row, change.Max.row);
        }
    }

    // Conservative mask bounds, including the contour stencil and adjoining cells.
    public readonly struct SectionRegion
    {
        public int Left { get; }
        public int Right { get; }
        public int Top { get; }
        public int Bottom { get; }

        private SectionRegion(int left, int right, int top, int bottom) =>
            (Left, Right, Top, Bottom) = (left, right, top, bottom);

        internal static SectionRegion? WithContourMargin(float left, float right, int top, int bottom)
        {
            const int margin = 2;
            int a = Math.Max(0, (int)Math.Floor(left) - margin);
            int b = Math.Min(SectionMask.Width - 1, (int)Math.Ceiling(right) + margin);
            if (a > b) return null;
            return new SectionRegion(a, b, Math.Max(0, top - margin),
                Math.Min(LiveColonySession.SoilLayers - 1, bottom + margin));
        }
    }
}
