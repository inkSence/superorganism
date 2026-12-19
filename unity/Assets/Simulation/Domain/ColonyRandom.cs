using System;

namespace Superorganism.Domain
{
    // Keep the existing seeded Random sequence on each runtime. The colony uses
    // only single-draw operations, so a fork can seek without replaying any ticks.
    internal sealed class ColonyRandom : Random
    {
        private readonly int seed;
        private int draws;
        internal ColonyRandom(int seed) : base(seed) => this.seed = seed;

        internal ColonyRandom Copy()
        {
            var copy = new ColonyRandom(seed);
            for (int i = 0; i < draws; i++) copy.Next();
            return copy;
        }

        public override int Next() { draws++; return base.Next(); }
        public override int Next(int maximum) { draws++; return base.Next(maximum); }
        public override int Next(int minimum, int maximum)
        {
            if ((long)maximum - minimum > int.MaxValue) throw new ArgumentOutOfRangeException(nameof(maximum));
            draws++;
            return base.Next(minimum, maximum);
        }
        public override double NextDouble() { draws++; return base.NextDouble(); }
    }
}
