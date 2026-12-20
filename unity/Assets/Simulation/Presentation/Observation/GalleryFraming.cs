using System;
using System.Numerics;
using Superorganism.Application;
using static Superorganism.Application.LiveColonySession;

namespace Superorganism.Presentation
{
    // Framing includes galleries outside the current slab. A local grip can
    // change the extrema in its rows, including a retreat during sealing.
    public sealed class GalleryFraming
    {
        private readonly float[] min = new float[SoilLayers], max = new float[SoilLayers];
        private TerrainHistory history;
        private Vector3 direction, chamber;
        private int revision;

        public (Vector3 center, float zoom) Fit(LiveColonySession session, Vector3 right, float aspect)
        {
            var pivot = session.Chamber;
            bool reset = session.Terrain != history || right != direction || pivot != chamber;
            var change = session.Terrain.Since(reset ? -1 : revision);
            if (change.RequiresFullRead || change.HasRegion)
            {
                int first = change.RequiresFullRead ? 0 : change.Min.row;
                int last = change.RequiresFullRead ? SoilLayers - 1 : change.Max.row;
                for (int y = first; y <= last; y++)
                {
                    if (!change.RequiresFullRead && session.Terrain.RowRevision(y) <= revision) continue;
                    min[y] = float.PositiveInfinity;
                    max[y] = float.NegativeInfinity;
                    foreach (var run in session.Terrain.ReadRow(y).Runs)
                    {
                        float dx = (run.x - SoilWidth / 2) * SoilSpacing - pivot.X;
                        if (Math.Abs(dx) <= .18f && run.first >= -10 && run.last <= 9) continue;
                        float a = dx * right.X + run.first * SoilSpacing * right.Z;
                        float b = dx * right.X + run.last * SoilSpacing * right.Z;
                        min[y] = Math.Min(min[y], Math.Min(a, b));
                        max[y] = Math.Max(max[y], Math.Max(a, b));
                    }
                }
                (history, direction, chamber, revision) = (session.Terrain, right, pivot, change.Revision);
            }
            float left = -.55f, end = .55f;
            float bottom = pivot.Y - .1f, top = pivot.Y + .56f;
            for (int row = 0; row < SoilLayers; row++)
            {
                if (min[row] > max[row]) continue;
                left = Math.Min(left, min[row]);
                end = Math.Max(end, max[row]);
                top = Math.Max(top, -row * SoilSpacing);
                bottom = Math.Min(bottom, -(row + 1) * SoilSpacing);
            }
            float zoom = Math.Max((end - left + .45f) / (2 * aspect), (top - bottom) * .75f + .18f);
            pivot.Y = (top + bottom) * .5f;
            return (pivot + right * ((left + end) * .5f), zoom);
        }
    }
}
