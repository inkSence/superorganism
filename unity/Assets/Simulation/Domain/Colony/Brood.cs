using System;
using System.Numerics;

namespace Superorganism.Domain
{
    public enum BroodStage { Egg, Larva, Pupa, Emerged }

    internal sealed class Brood
    {
        internal Brood Copy()
        {
            var copy = (Brood)MemberwiseClone();
            copy.passage = (FoundingNest.Cell[])passage?.Clone();
            return copy;
        }

        internal void Reconnect(Func<ColonyAnt, ColonyAnt> ant) => carrier = ant(carrier);

        public int Id { get; }
        private Vector3 position;
        private ColonyAnt carrier;
        private FoundingNest.Cell[] passage;
        public int CarrierId => carrier?.Id ?? 0;
        public bool InNiche => passage != null && carrier == null && !Displaced;
        public bool Displaced { get; private set; }
        public bool Crosswise { get; private set; }
        public bool Upright { get; private set; }
        public Vector3 Position => carrier?.Position ?? position;
        public float Yaw => Crosswise ? MathF.PI / 2 : 29 * MathF.PI / 180 * MathF.Sin(13 * Id);
        // A curled larva presents its anterior end above the chamber floor.
        public Vector3 Mouth => Position - Vector3.UnitY * (.5f * FoundingNest.Spacing) +
            Length * new Vector3(.5f * MathF.Cos(Yaw), .518f, -.5f * MathF.Sin(Yaw));
        // A single mouth can receive one visitor. An interrupted visit expires
        // on its own, including when a nurse has left the colony.
        private int nurseId, lastVisit = -2;
        public int Visitor(int tick) => tick == lastVisit ? nurseId : 0;
        public bool AccessibleTo(int antId, int tick) => tick - lastVisit > 1 || nurseId == antId;

        public bool Approach(int antId, int tick)
        {
            if (!NeedsCare || !AccessibleTo(antId, tick)) return false;
            nurseId = antId;
            lastVisit = tick;
            return true;
        }

        public bool CanRelocate => Stage == BroodStage.Pupa && Progress < .42f &&
            carrier == null && passage == null;

        public bool PickUp(ColonyAnt ant)
        {
            if (!CanRelocate || !ant.Active || ant.Load > 0 || ant.Expansion.Busy ||
                ant.Partner != null || ant.VisitChamber.Busy ||
                Vector3.DistanceSquared(ant.Position, position) > .052f) return false;
            return Attach(ant);
        }

        public bool Retrieve(ColonyAnt ant, FoundingNest nest)
        {
            if (!Displaced || !ant.Active || ant.Load > 0 || ant.Partner != null ||
                ant.Expansion.Busy || !ant.VisitChamber.Busy || ant.Energy < .32 ||
                !nest.WithinReach(ant.Position, position)) return false;
            return Attach(ant);
        }

        private bool Attach(ColonyAnt ant)
        {
            carrier = ant;
            Upright = Crosswise = Displaced = false;
            return true;
        }

        public void Drop(ColonyAnt ant, FoundingNest nest, FoundingNest.Cell[] corridor)
        {
            Vector3 floor = nest.Landing(ant.Position, Length, out bool crosswise, out bool upright);
            SetDown(ant, floor, corridor);
            Crosswise = crosswise;
            Upright = upright;
            Displaced = true;
        }

        public void Settle(FoundingNest nest)
        {
            if (Crosswise || Upright) position = nest.SettleDropped(position, Length, Upright);
        }

        public void SetDown(ColonyAnt ant, Vector3 floor, FoundingNest.Cell[] corridor)
        {
            if (carrier != ant) throw new InvalidOperationException("Wrong brood carrier");
            position = floor;
            passage = corridor;
            carrier = null;
        }

        public ColonyAnt Emerge()
        {
            if (Stage != BroodStage.Emerged || carrier != null || emerged)
                throw new InvalidOperationException("Not ready to emerge");
            var adult = new ColonyAnt(Id, position, AdultSize, EmergenceEnergy);
            emerged = true;
            if (passage != null) adult.VisitChamber.FollowCorridor(passage);
            return adult;
        }
        public BroodStage Stage { get; private set; }
        public float Progress { get; private set; }
        public double Nutrition { get; private set; }
        private int uncared;
        private bool emerged;
        // Three full nurse meals set the reference for a well provisioned callow.
        // Nutrition indexes mixed food, not a mass of pure protein or a sugar crop.
        private const double ReferenceMeals = .45;
        private float RelativeSize => AdultSize / (.58f + .83f * (float)ReferenceMeals);
        public double EmergenceEnergy => Math.Min(1, Nutrition / ReferenceMeals);
        public bool Lost => uncared >= 440;
        private const double MinimumNutrition = .34;
        public float Fullness { get; private set; }
        public double FoodDeficit => Stage == BroodStage.Larva ? Math.Max(0, MinimumNutrition - Nutrition) : 0;
        public bool NeedsCare => FoodDeficit > 0 && Fullness <= 0;
        public float Length => WorldScale.Millimetre * (Stage switch
        {
            BroodStage.Egg => .56f,
            BroodStage.Larva => .66f + (2.92f * RelativeSize - .66f) * Progress,
            _ => 3.04f * RelativeSize
        });
        public float AdultSize => 0.58f + (float)Math.Min(0.44, Nutrition * 0.83);

        public Brood(int id, Vector3 position) => (Id, this.position) = (id, position);

        public void Feed(double amount)
        {
            if (!NeedsCare || !(amount > 0) || double.IsInfinity(amount)) return;
            Nutrition += amount;
            Fullness = Math.Min(1, (float)(amount / .12));
            uncared = Math.Max(0, uncared - 45);
        }

        public void Develop(ThermalRegime temperature)
        {
            // Relative rates for the experiment, not calibrated temperatures.
            float rate = temperature switch
            {
                ThermalRegime.Cool => .59f,
                ThermalRegime.Hot => 1.22f,
                _ => 1
            };
            float growth;
            switch (Stage)
            {
                case BroodStage.Egg: growth = rate / 145; break;
                case BroodStage.Larva:
                    // Larger larvae use a small meal faster. Warmth accelerates both clocks.
                    Fullness = Math.Max(0, Fullness - rate * (1 + Progress) / 58);
                    if (NeedsCare) uncared++;
                    growth = rate / 255 * Math.Min(1, (float)Nutrition / 0.46f);
                    if (Nutrition < MinimumNutrition && Progress > 0.76f) return;
                    break;
                case BroodStage.Pupa: growth = rate / 235; break;
                default: return;
            }
            Progress = Math.Min(1, Progress + growth);
            // A worker must release the cocoon before the callow can emerge.
            if (Progress < 1 || carrier != null) return;
            Stage++;
            Progress = 0;
        }
    }
}
