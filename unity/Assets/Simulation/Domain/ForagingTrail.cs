using System;

namespace Superorganism.Domain
{
    // One walkable surface strip. Strength is a local cue, without a destination.
    internal sealed class ForagingTrail
    {
        public const int Count = 97;
        public const float Interval = .075f;
        private readonly float[] strength = new float[Count];
        private readonly int[] lastMark = new int[Count];

        public static float Centre(int i) => (i - Count / 2) * Interval;
        private static int Index(float x) => (int)Math.Round(x / Interval) + Count / 2;

        public float Sample(float x, int tick)
        {
            int i = Index(x);
            return (uint)i >= Count ? 0 : strength[i] * Math.Max(0, 1 - (tick - lastMark[i]) / 550f);
        }

        public void Mark(float x, int tick, double load, int contacts)
        {
            int i = Index(x);
            if ((uint)i >= Count || load <= .04) return;
            float prior = Sample(x, tick);
            float dose = (float)Math.Min(.56, load * 2) / (1 + contacts);
            strength[i] = prior + dose * (1 - prior);
            lastMark[i] = tick;
        }

        public int Direction(float x, int tick, Random random)
        {
            float left = Sample(x - Interval * 2, tick), right = Sample(x + Interval * 2, tick);
            float contrast = right - left;
            return random.NextDouble() < Math.Abs(contrast) * .85 ? Math.Sign(contrast) : 0;
        }
    }
}
