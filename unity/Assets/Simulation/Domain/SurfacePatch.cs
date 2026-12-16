using System;

namespace Superorganism.Domain
{
    internal enum SurfaceFood { Nectar, Honeydew, Insect }

    internal sealed class SurfacePatch
    {
        public double Moisture { get; private set; }
        public double PlantSize { get; private set; }
        public double Aphids { get; private set; }
        public double Nectar { get; private set; }
        public double Honeydew { get; private set; }
        public double Insect { get; private set; }

        public SurfacePatch(double moisture, double plantSize, double aphids)
        {
            Moisture = Unit(moisture);
            PlantSize = Unit(plantSize);
            Aphids = Unit(aphids);
        }

        public void AdvanceDay(double rain, bool insectFallsHere)
        {
            Moisture = Unit(Moisture + Unit(rain) * 0.62 - 0.11 - PlantSize * 0.045);
            double hydration = Math.Max(0, 1 - Math.Abs(Moisture - 0.64) / 0.64);
            PlantSize = Unit(PlantSize + hydration * 0.11 * (1 - PlantSize)
                - (1 - hydration) * 0.036 - Aphids * 0.015);
            double habitat = PlantSize * hydration;
            Aphids = Math.Max(0, Math.Min(PlantSize,
                Aphids + Aphids * (habitat * 0.68 - 0.14 - Aphids * 0.30)));
            double bloom = Math.Max(0, PlantSize - 0.30);
            Nectar = Math.Min(4, Nectar * 0.72 + bloom * hydration * 2.4);
            Honeydew = Math.Min(4, Honeydew * 0.58 + Aphids * hydration * 3);
            Insect = Math.Min(3, Insect * 0.78 + (insectFallsHere ? 1.25 : 0));
        }

        public double Available(SurfaceFood kind) => kind switch
        {
            SurfaceFood.Nectar => Nectar,
            SurfaceFood.Honeydew => Honeydew,
            SurfaceFood.Insect => Insect,
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };

        public double Take(SurfaceFood kind, double requested)
        {
            if (double.IsNaN(requested) || double.IsInfinity(requested) || requested <= 0) return 0;
            double taken = Math.Min(Available(kind), requested);
            switch (kind)
            {
                case SurfaceFood.Nectar: Nectar -= taken; break;
                case SurfaceFood.Honeydew: Honeydew -= taken; break;
                case SurfaceFood.Insect: Insect -= taken; break;
            }
            return taken;
        }

        private static double Unit(double value) => Math.Max(0, Math.Min(1, value));
    }
}
