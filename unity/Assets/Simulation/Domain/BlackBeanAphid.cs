using System;
using System.Numerics;

namespace Superorganism.Domain
{
    // Wingless summer generation. Positions are relative to the host's root.
    internal sealed class BlackBeanAphid
    {
        public int Id { get; }
        public int Site { get; }
        public int Age { get; private set; }
        public bool Adult => Age >= 7;
        public float Length => WorldScale.Millimetre * (0.85f + (1.05f + Id % 5 * .12f) * Math.Min(Age / 7f, 1));
        // Edible mass scales with body volume. Units match the colony's protein budget.
        public double Protein => .18 * Math.Pow(Length / (2.38 * WorldScale.Millimetre), 3);
        public double Honeydew { get; private set; }
        public Vector3 Normal { get; }
        public float Tilt { get; }
        public Vector3 Feet => Normal * BroadBean.Radius +
            Vector3.UnitY * (BroadBean.ColonyBase + Site / 2 * .263f + Site % 2 * .072f + .036f * (float)Math.Sin(Id * 11));
        public Vector3 Drop => Feet + Normal * (Length * .32f)
            - Vector3.Transform(Vector3.UnitY, Quaternion.CreateFromAxisAngle(Normal, Tilt)) * (Length * .54f);
        private int dryDays;

        public BlackBeanAphid(int id, int site, int age)
        {
            (Id, Site, Age) = (id, site, age);
            float angle = .47f * (float)Math.Sin(id * 41.6 + site * 2.2);
            Normal = Vector3.Transform(BroadBean.Flank(site % 2), Quaternion.CreateFromAxisAngle(Vector3.UnitY, angle));
            Tilt = .39f * (float)Math.Sin(7.84 * id);
        }

        public bool FeedForDay(double sap)
        {
            dryDays = sap < .06 ? dryDays + 1 : 0;
            if (sap > .12) Age++;
            // An uncollected droplet is lost or retracted. New secretion depends on sap.
            // A visit pools several small emissions. Size and plant condition
            // limit the portion even if nobody collected yesterday.
            double relativeLength = Length / (2.38 * WorldScale.Millimetre);
            double portion = .16 * relativeLength * relativeLength;
            Honeydew = Math.Min(portion, Honeydew * .25 + sap * 2 * portion);
            if (Honeydew < .005) Honeydew = 0;
            return dryDays < 3 + Id % 3 && Age < 30 + Id % 7;
        }

        public double Drink(double capacity)
        {
            if (!(capacity > 0) || double.IsInfinity(capacity)) return 0;
            double taken = Math.Min(Honeydew, capacity);
            Honeydew -= taken;
            return taken;
        }
    }
}
