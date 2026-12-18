using System;
using System.Numerics;

namespace Superorganism.Domain
{
    internal sealed class BroadBean
    {
        // Same physical scale as the founding queen and soil section.
        public const float Millimetre = .075f;
        public const float Radius = 2 * Millimetre;
        public const float ColonyBase = 36 * Millimetre;
        public const int Sites = 10;
        public static Vector3 Flank(int side) => new(side == 0 ? -.8f : .8f, 0, -.6f);
        public static Vector3 Nectary => Flank(0) * (Radius + .04f) + Vector3.UnitY * (56 * Millimetre);
        public int Id { get; }
        public double Vigour { get; private set; }
        public BeanRootSystem Roots { get; }
        public float Height { get; private set; }
        public double Nectar { get; private set; }
        public int AphidCount { get; private set; }
        private readonly BlackBeanAphid[] residents = new BlackBeanAphid[Sites];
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
            for (int i = 0; i < founders; i++) Settle(i, 8 + i);
        }

        private void Settle(int site, int age)
        {
            residents[site] = new BlackBeanAphid(++nextId, site, age);
            AphidCount++;
        }

        public bool RemoveAphid(BlackBeanAphid aphid)
        {
            if (aphid == null || residents[aphid.Site] != aphid) return false;
            residents[aphid.Site] = null;
            AphidCount--;
            return true;
        }

        public void AdvanceDay(double availableWater)
        {
            double hydration = Roots.Uptake(availableWater);
            Vigour = Math.Clamp(Vigour + hydration * .11 * (1 - Vigour)
                - (1 - hydration) * .036 - AphidCount * .001, 0, 1);
            double sap = Vigour * hydration;
            Roots.Grow(sap);
            // Growth is apical. Established lower feeding sites stay on the stem.
            float potential = (135 + (Id - 1) * 13) * Millimetre;
            Height += (potential - Height) * (float)sap * .19f;
            Nectar = Math.Min(1, Nectar * .45 + sap * .84);
            bool reproducing = false;
            for (int i = 0; i < Sites; i++)
            {
                var aphid = residents[i];
                if (aphid == null) continue;
                if (!aphid.FeedForDay(sap))
                {
                    RemoveAphid(aphid);
                }
                else if (aphid.Adult) reproducing = true;
            }
            if (!reproducing || sap < .17 || AphidCount >= Sites) return;
            for (int i = 0; i < Sites; i++)
                if (residents[i] == null) { Settle(i, 0); break; }
        }

        public double DrinkNectar(double capacity)
        {
            if (!(capacity > 0) || double.IsInfinity(capacity)) return 0;
            double taken = Math.Min(capacity, Nectar);
            Nectar -= taken;
            return taken;
        }
    }
}
