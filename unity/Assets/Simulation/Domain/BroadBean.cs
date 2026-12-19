using System;
using System.Numerics;
using static Superorganism.Domain.WorldScale;

namespace Superorganism.Domain
{
    internal sealed class BroadBean
    {
        internal BroadBean Copy()
        {
            // The immutable canopy is replaced on each growth step.
            var copy = (BroadBean)MemberwiseClone();
            copy.Roots = Roots.Copy();
            copy.nectar = (double[])nectar.Clone();
            copy.residents = System.Array.ConvertAll(residents, a => a?.Copy());
            return copy;
        }

        public const float Radius = 2 * Millimetre;
        public const float ColonyBase = 36 * Millimetre;
        public const float ColonyTop = ColonyBase + 1.15f;
        public const int Sites = 10;
        public static Vector3 Flank(int side) => new(side == 0 ? -.8f : .8f, 0, -.6f);
        public const float Node = 56 * Millimetre;
        public static Vector3 Nectary(int side) => Flank(side) * (Radius + .04f) + Vector3.UnitY * Node;
        public int Id { get; }
        public double Vigour { get; private set; }
        public BeanRootSystem Roots { get; private set; }
        public BeanCanopy Canopy { get; private set; }
        public float Height { get; private set; }
        private double[] nectar = new double[2];
        public double Nectar => nectar[0] + nectar[1];
        public double NectarAt(int side) => nectar[side];
        public int AphidCount { get; private set; }
        private BlackBeanAphid[] residents = new BlackBeanAphid[Sites];
        private int nextId;
        public BlackBeanAphid Resident(int site) => residents[site];
        public double Honeydew
        {
            get
            {
                double total = 0;
                foreach (var aphid in residents) total += aphid?.Honeydew ?? 0;
                return total;
            }
        }

        public BroadBean(int id, double vigour, int founders)
        {
            Id = id;
            Vigour = vigour;
            Height = (65 + 45 * (float)vigour) * Millimetre;
            Roots = new BeanRootSystem(id, Height / Millimetre);
            Canopy = new BeanCanopy(Id, Height, (float)Vigour);
            for (int i = 0; i < founders; i++) Settle(i, 8 + i);
        }

        private void Settle(int site, int age)
        {
            residents[site] = new BlackBeanAphid(++nextId, site, age, Id);
            AphidCount++;
        }

        public bool RemoveAphid(BlackBeanAphid aphid)
        {
            if (aphid == null || residents[aphid.Site] != aphid) return false;
            residents[aphid.Site] = null;
            AphidCount--;
            return true;
        }

        public void AdvanceDay(double availableWater, ThermalRegime temperature = ThermalRegime.Temperate)
        {
            double hydration = Roots.Uptake(availableWater);
            Vigour = Math.Clamp(Vigour + hydration * .11 * (1 - Vigour)
                - (1 - hydration) * .036 - AphidCount * .001, 0, 1);
            double sap = Vigour * hydration;
            Roots.Grow(sap);
            // Growth is apical. Established lower feeding sites stay on the stem.
            float potential = (135 + (Id - 1) * 13) * Millimetre;
            Height += (potential - Height) * (float)sap * .19f;
            Canopy = new BeanCanopy(Id, Height, (float)Vigour);
            // Both stipules share the plant's daily allocation, never the standing drops.
            for (int side = 0; side < nectar.Length; side++)
                nectar[side] = Math.Min(.5, nectar[side] * .45 + sap * .42);
            for (int i = 0; i < Sites; i++)
            {
                var aphid = residents[i];
                if (aphid == null) continue;
                if (!aphid.FeedForDay(sap, temperature))
                {
                    RemoveAphid(aphid);
                }
            }
            if (sap < .17 || AphidCount >= Sites) return;
            foreach (var mother in residents)
                if (mother != null && mother.TryGiveBirth())
                {
                    Settle(Array.IndexOf(residents, null), 0);
                    break;
                }
        }

        public double DrinkNectar(int side, double capacity)
        {
            if (!(capacity > 0) || double.IsInfinity(capacity)) return 0;
            double taken = Math.Min(capacity, nectar[side]);
            nectar[side] -= taken;
            return taken;
        }
    }
}
