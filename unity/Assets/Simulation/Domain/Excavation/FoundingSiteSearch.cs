using System;
using System.Numerics;
using static Superorganism.Domain.FoundingNest;

namespace Superorganism.Domain
{
    // Only sites physically visited and probed by the queen enter her memory.
    internal sealed class FoundingSiteSearch
    {
        internal FoundingSiteSearch Copy() => (FoundingSiteSearch)MemberwiseClone();

        private int candidate = Width / 2 - 40 * Detail, best, probing;
        private double bestScore = double.NegativeInfinity;
        public int Samples { get; private set; }

        public void Search(ColonyAnt queen, FoundingNest nest, Random random)
        {
            queen.Act(AntAction.SearchSite);
            bool returning = Samples == 3;
            var surface = new Cell(returning ? best : candidate, 0);
            if (!queen.Move(new Vector3(surface.Centre.X, Ground, 0), .023f)) return;
            if (returning)
            {
                nest.ChooseSite(best, random.Next());
                return;
            }
            queen.Face(surface.Centre + Vector3.UnitX * .16f);
            if (++probing < 9) return;
            probing = 0;
            double score = -Math.Abs(nest.Soil.Water(surface.Centre) - .56)
                - nest.Soil.RootBinding(surface.Centre) + .09 * random.NextDouble();
            if (score > bestScore) { bestScore = score; best = candidate; }
            Samples++;
            candidate += 20 * Detail;
        }
    }
}
