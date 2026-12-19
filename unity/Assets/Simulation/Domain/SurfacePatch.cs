using System;
using System.Numerics;

namespace Superorganism.Domain
{
    internal enum SurfaceFood { Nectar, Honeydew, Insect }

    // Two weeks of litter at one arrival a week. Decay removes edible
    // tissue independently of the size of the adult's hardened cuticle.
    internal sealed class FallenFly
    {
        internal FallenFly Copy() => (FallenFly)MemberwiseClone();

        public const float Length = 6f * WorldScale.Millimetre;
        // Fresh mass is only a scale check. Much of a fly is not accessible
        // to an individual scavenger. The extractable fraction is a model fit.
        public const double Initial = 1.25;
        public double Tissue { get; private set; }
        private int age = 14;
        public bool Present => age < 14;
        public bool Available => Tissue > .11;
        public Vector3 Axis { get; private set; }
        public Vector3 Offset { get; private set; }
        public Vector3 FeedingPoint => Offset - Axis * (.40f * Length);

        public void Fall(int side, Random scatter)
        {
            // Separate strips leave room for both flies and for access from the stem.
            float angle = .24f + .60f * (float)scatter.NextDouble();
            Axis = new Vector3(side * (float)Math.Cos(angle), 0, (float)Math.Sin(angle));
            Offset = new Vector3(side * (.52f + .31f * (float)scatter.NextDouble()),
                FoundingNest.Ground, -.13f - .17f * (float)scatter.NextDouble());
            Tissue = Initial;
            age = 0;
        }

        public void Weather()
        {
            if (!Present) return;
            Tissue = ++age >= 14 ? 0 : Tissue * .78;
        }

        public double Take(double capacity)
        {
            if (!(capacity > 0) || double.IsInfinity(capacity)) return 0;
            double taken = Math.Min(Tissue, capacity);
            Tissue -= taken;
            return taken;
        }
    }

    internal sealed class SurfacePatch
    {
        internal SurfacePatch Copy()
        {
            var copy = (SurfacePatch)MemberwiseClone();
            copy.Plant = Plant.Copy();
            copy.scatter = scatter.Copy();
            copy.litter = Array.ConvertAll(litter, fly => fly.Copy());
            return copy;
        }

        public double Moisture { get; private set; }
        public BroadBean Plant { get; private set; }
        public const int FallSites = 2;
        private FallenFly[] litter = { new(), new() };
        private ColonyRandom scatter;
        private int next;
        public FallenFly Fly(int site) => litter[site];
        public double Insect => litter[0].Tissue + litter[1].Tissue;

        public SurfacePatch(int id, double moisture, double vigour, int founders, int seed = 42)
        {
            scatter = new ColonyRandom(seed ^ (0x4CF3 + id * 7919));
            Moisture = Math.Clamp(moisture, 0, 1);
            Plant = new BroadBean(id, vigour, founders);
        }

        public void AdvanceDay(double rain, bool insectFallsHere, ThermalRegime temperature = ThermalRegime.Temperate)
        {
            Moisture = Math.Clamp(Moisture + Math.Clamp(rain, 0, 1) * .62 - .11 - Plant.Vigour * Plant.Roots.Uptake(1) * .045, 0, 1);
            Plant.AdvanceDay(Math.Max(0, 1 - Math.Abs(Moisture - .64) / .64), temperature);
            foreach (var fly in litter) fly.Weather();
            if (!insectFallsHere) return;
            if (litter[next].Present) return;
            litter[next].Fall(next == 0 ? 1 : -1, scatter);
            next = (next + 1) % FallSites;
        }
    }
}
