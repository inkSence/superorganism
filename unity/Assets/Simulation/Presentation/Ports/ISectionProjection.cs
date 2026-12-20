using Superorganism.Application;

namespace Superorganism.Presentation
{
    public interface ISectionProjection
    {
        void Project(SectionGeometry section, LiveColonySession session,
            SectionMask destination, SectionRegion? region, int previous);
    }
}
