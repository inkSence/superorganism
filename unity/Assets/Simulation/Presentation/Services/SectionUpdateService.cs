using Superorganism.Application;

namespace Superorganism.Presentation
{
    // One observer owns its own cursor. Publish it only after the surface accepts the frame.
    public sealed class SectionUpdateService
    {
        private readonly ISectionProjection projection;
        private readonly ISectionSurface surface;
        private readonly SectionMask mask = new();
        private readonly SectionContour contour;
        private TerrainHistory history;
        private int day;
        private readonly SoilAppearanceCache appearance = new();
        public SectionGeometry Geometry { get; private set; }
        public int Revision { get; private set; } = -1;

        public SectionUpdateService(ISectionProjection projection, ISectionSurface surface)
        {
            this.projection = projection;
            this.surface = surface;
            contour = new SectionContour(surface);
        }

        public void Invalidate() => history = null;

        public SectionUpdatePlan Update(LiveColonySession session, SectionViewModel view)
        {
            var geometry = new SectionGeometry(view);
            bool moved = history != session.Terrain || !Geometry.SamePlane(geometry);
            var change = session.Terrain.Since(moved ? -1 : Revision);
            var plan = new SectionUpdatePlan(geometry, change, moved, day != session.Surface.Day);
            // A failed output may already have changed the local buffers. Force
            // a complete retry before publishing a new observer cursor.
            if (plan.RefreshAppearance || plan.Rebuild) history = null;
            if (plan.RefreshAppearance) surface.Paint(new SoilAppearanceRegion(session, geometry, appearance));
            if (plan.Rebuild)
            {
                var area = plan.AffectedRegion;
                projection.Project(geometry, session, mask, area, Revision);
                if (mask.HasChanges)
                {
                    surface.Begin(geometry, mask, area);
                    contour.Build(mask, geometry.Thickness, area);
                    surface.End();
                }
            }
            history = session.Terrain;
            Revision = change.Revision;
            Geometry = geometry;
            day = session.Surface.Day;
            return plan;
        }
    }
}
