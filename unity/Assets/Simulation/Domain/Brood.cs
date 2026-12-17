using System;
using System.Numerics;

namespace Superorganism.Domain
{
    internal enum BroodStage { Egg, Larva, Pupa, Emerged }

    internal sealed class Brood
    {
        public int Id { get; }
        public Vector3 Position { get; }
        public BroodStage Stage { get; private set; }
        public float Progress { get; private set; }
        public double Nutrition { get; private set; }
        private int uncared;
        public bool Lost => uncared >= 440;
        public bool NeedsCare => Stage == BroodStage.Larva && Nutrition < 0.34;
        public float AdultSize => 0.58f + (float)Math.Min(0.44, Nutrition * 0.83);

        public Brood(int id, Vector3 position) => (Id, Position) = (id, position);

        public void Feed(double amount)
        {
            if (Stage != BroodStage.Larva) return;
            Nutrition += amount;
            uncared = Math.Max(0, uncared - 45);
        }

        public void Develop(float rate)
        {
            float growth;
            switch (Stage)
            {
                case BroodStage.Egg: growth = rate / 145; break;
                case BroodStage.Larva:
                    if (Nutrition < 0.34) uncared++;
                    growth = rate / 255 * Math.Min(1, (float)Nutrition / 0.46f);
                    if (Nutrition < 0.34 && Progress > 0.76f) return;
                    break;
                case BroodStage.Pupa: growth = rate / 235; break;
                default: return;
            }
            Progress += growth;
            if (Progress < 1) return;
            Stage++;
            Progress = 0;
        }
    }
}
