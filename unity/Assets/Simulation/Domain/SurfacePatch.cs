using System;
using System.Numerics;

namespace Superorganism.Domain
{
    internal enum SurfaceFood { Nectar, Honeydew, Insect }

    // Two weeks of litter at one arrival a week. Decay removes edible
    // tissue independently of the size of the adult's hardened cuticle.
    internal sealed class FallenFly
    {
        public const float Length = 6f * WorldScale.Millimetre;
        // Fresh mass is only a scale check. Much of a fly is not accessible
        // to an individual scavenger. The extractable fraction is a model fit.
        public const double Initial = 1.25;
        public double Tissue { get; private set; }
        private int age = 14;
        public bool Present => age < 14;
        public bool Available => Tissue > .11;
        public static Vector3 Axis(int site) => new(site == 0 ? .8f : -.8f, 0, .6f);
        public static Vector3 Offset(int site) =>
            new(site == 0 ? .56f : -.56f, FoundingNest.Ground, -.19f);
        public static Vector3 FeedingPoint(int site) => Offset(site) - Axis(site) * (.40f * Length);

        public void Fall()
        {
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
        public double Moisture { get; private set; }
        public BroadBean Plant { get; }
        public const int FallSites = 2;
        private readonly FallenFly[] litter = { new(), new() };
        private int next;
        public FallenFly Fly(int site) => litter[site];
        public double Insect => litter[0].Tissue + litter[1].Tissue;

        public SurfacePatch(int id, double moisture, double vigour, int founders)
        {
            Moisture = Math.Clamp(moisture, 0, 1);
            Plant = new BroadBean(id, vigour, founders);
        }

        public void AdvanceDay(double rain, bool insectFallsHere)
        {
            Moisture = Math.Clamp(Moisture + Math.Clamp(rain, 0, 1) * .62 - .11 - Plant.Vigour * Plant.Roots.Uptake(1) * .045, 0, 1);
            Plant.AdvanceDay(Math.Max(0, 1 - Math.Abs(Moisture - .64) / .64));
            foreach (var fly in litter) fly.Weather();
            if (!insectFallsHere) return;
            if (litter[next].Present) return;
            litter[next].Fall();
            next = (next + 1) % FallSites;
        }
    }
}
