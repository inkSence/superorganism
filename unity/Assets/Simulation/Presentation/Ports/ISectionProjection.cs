using Superorganism.Application;

namespace Superorganism.Presentation
{
    public interface ISectionProjection
    {
        void Project(SectionGeometry section, TerrainHistory terrain,
            SectionMask destination, SectionRegion? region, int previous);
    }
}
