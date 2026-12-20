using System.Collections.Generic;

namespace Superorganism.Presentation
{
    public interface ISectionProjection
    {
        void Project(SectionGeometry section, IEnumerable<(int x, int row, int first, int last)> runs,
            SectionMask destination, SectionRegion? region = null);
    }
}
