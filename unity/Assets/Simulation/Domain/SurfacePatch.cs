using System;

namespace Superorganism.Domain
{
    internal enum SurfaceFood { Nectar, Honeydew, Insect }

    internal sealed class SurfacePatch
    {
        public double Moisture { get; private set; }
        public BroadBean Plant { get; }
        public double Insect { get; private set; }
        public float InsectLength => 2.4f * WorldScale.Millimetre * (float)Math.Pow(Insect / 1.25, 1.0 / 3);

        public SurfacePatch(int id, double moisture, double vigour, int founders)
        {
            Moisture = Math.Clamp(moisture, 0, 1);
            Plant = new BroadBean(id, vigour, founders);
        }

        public void AdvanceDay(double rain, bool insectFallsHere)
        {
            Moisture = Math.Clamp(Moisture + Math.Clamp(rain, 0, 1) * .62 - .11 - Plant.Vigour * Plant.Roots.Uptake(1) * .045, 0, 1);
            Plant.AdvanceDay(Math.Max(0, 1 - Math.Abs(Moisture - .64) / .64));
            Insect = Math.Min(3, Insect * .78 + (insectFallsHere ? 1.25 : 0));
        }

        public double TakeInsect(double capacity)
        {
            if (!(capacity > 0) || double.IsInfinity(capacity)) return 0;
            double taken = Math.Min(Insect, capacity);
            Insect -= taken;
            return taken;
        }
    }
}
