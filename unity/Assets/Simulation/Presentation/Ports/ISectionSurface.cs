using System;
using System.Numerics;

namespace Superorganism.Presentation
{
    // Synchronous output. Samples, mask and outlines are valid only during the call.
    public interface ISectionSurface
    {
        void Paint(SoilAppearanceRegion region);
        void Begin(SectionGeometry geometry, SectionMask mask, SectionRegion? region);
        void BeginPart(int index);
        void Polygon(ReadOnlySpan<Vector3> outline, float recess, bool shoulder);
        void End();
    }
}
