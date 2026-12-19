using System;
using System.Numerics;

namespace Superorganism.Domain
{
    // Wingless summer generation. Positions are relative to the host's root.
    internal sealed class BlackBeanAphid
    {
        internal BlackBeanAphid Copy() => (BlackBeanAphid)MemberwiseClone();

        public int Id { get; }
        public int Site { get; }
        // Equivalent days under temperate conditions, so a change of regime
        // affects only future development, never the current size or stage.
        private double age, birthProgress;
        public bool Adult => age >= 7;
        public float Length => WorldScale.Millimetre * (0.85f + (1.05f + Id % 5 * .12f) * Math.Min((float)age / 7f, 1));
        // Edible mass scales with body volume. Units match the colony's protein budget.
        public double Protein => .18 * Math.Pow(Length / (2.38 * WorldScale.Millimetre), 3);
        public double Honeydew { get; private set; }
        private int lastStroke;
        private double response;

        // Antennation exposes existing liquid. Interrupted visits leave it with the aphid.
        public void Antennate(int tick, int contactTicks)
        {
            response = Math.Max(ResponseAt(tick), Math.Clamp(contactTicks / 6.0, 0, 1));
            lastStroke = tick;
        }

        private double ResponseAt(int tick) => Math.Max(0, response - Math.Max(0, tick - lastStroke) / 4.0);
        public double PresentedAt(int tick) => Honeydew * (.125 + .875 * ResponseAt(tick));
        public Vector3 Normal { get; }
        public float Tilt { get; }
        public Vector3 Feet { get; }
        public bool OnNearFace(Vector3 grip) => Vector3.Dot(grip, Normal) >= .24f;
        public Vector3 Drop => Feet + Normal * (Length * .32f)
            - Vector3.Transform(Vector3.UnitY, Quaternion.CreateFromAxisAngle(Normal, Tilt)) * (Length * .54f);
        private int dryDays;

        public BlackBeanAphid(int id, int site, int age, int plant = 0)
        {
            (Id, Site, this.age) = (id, site, age);
            // Stagger neighbours around the stem so adults can feed side by side.
            // A vacant feeding site retains its location across generations.
            int flank = site % 2, rank = site / 2;
            float cluster = 4.1f * plant + 2.5f * flank;
            float angle = ((rank + flank + plant) % 2 == 0 ? -.44f : .44f)
                + .12f * MathF.Sin(cluster + rank * 1.84f);
            Normal = Vector3.Transform(BroadBean.Flank(flank), Quaternion.CreateFromAxisAngle(Vector3.UnitY, angle));
            float height = .20f + .15f * MathF.Cos(cluster) + rank * .148f + .021f * MathF.Sin(rank * 2.23f + cluster);
            float y = BroadBean.ColonyBase + height;
            Feet = Normal * (BeanCanopy.LowerRadius(y) * BeanCanopy.Profile(Normal.X, Normal.Z)) + Vector3.UnitY * y;
            Tilt = .39f * (float)Math.Sin(7.84 * id);
        }

        public bool FeedForDay(double sap, ThermalRegime temperature = ThermalRegime.Temperate)
        {
            dryDays = sap < .06 ? dryDays + 1 : 0;
            if (sap > .12)
            {
                if (!Adult)
                {
                    double days = temperature switch
                    {
                        ThermalRegime.Cool => 11.54, ThermalRegime.Hot => 7.18, _ => 7
                    };
                    age = Math.Min(7, age + 7 / days);
                }
                else
                {
                    double adultDays = temperature switch
                    {
                        ThermalRegime.Cool => 35.6, ThermalRegime.Hot => 11.06, _ => 26
                    };
                    age += 26 / adultDays;
                }
                if (Adult && sap >= .17)
                    birthProgress = Math.Min(1, birthProgress + (temperature == ThermalRegime.Hot ? 1.0 / 3 : 1));
            }
            // An uncollected droplet is lost or retracted. New secretion depends on sap.
            // A visit pools several small emissions. Size and plant condition
            // limit the portion even if nobody collected yesterday.
            double relativeLength = Length / (2.38 * WorldScale.Millimetre);
            double portion = .16 * relativeLength * relativeLength;
            Honeydew = Math.Min(portion, Honeydew * .25 + sap * 2 * portion);
            if (Honeydew < .005) Honeydew = 0;
            return dryDays < 3 + Id % 3 && age < 30 + Id % 7;
        }

        public bool TryGiveBirth()
        {
            if (birthProgress < 1) return false;
            birthProgress = 0;
            return true;
        }

        public double Drink(double capacity, int tick)
        {
            if (!(capacity > 0) || double.IsInfinity(capacity)) return 0;
            double taken = Math.Min(PresentedAt(tick), capacity);
            Honeydew -= taken;
            return taken;
        }
    }
}
