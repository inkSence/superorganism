using System;
using System.Collections.Generic;
using static Superorganism.Domain.FoundingNest;

namespace Superorganism.Domain
{
    // Fractured but uncollected soil stays at the contact even if its owner
    // leaves. Only collection of the last fraction creates a walkable sample.
    internal sealed class SoilBoundary
    {
        public const int Unit = 256;
        private Dictionary<Cell, byte> loose = new();
        private long detached;
        public long LooseUnits { get; private set; }
        public IEnumerable<KeyValuePair<Cell, byte>> Contacts => loose;
        public SoilBoundary Copy() => new() { loose = new(loose), detached = detached, LooseUnits = LooseUnits };

        public void Score(Cell p, byte amount)
        {
            if (amount == 0) throw new ArgumentOutOfRangeException(nameof(amount));
            loose.TryGetValue(p, out byte previous);
            int delta = Math.Min(amount, byte.MaxValue - previous);
            loose[p] = (byte)(previous + delta);
            detached += delta;
            LooseUnits += delta;
        }

        public void Collect(Cell p)
        {
            if (loose.TryGetValue(p, out byte previous))
            {
                LooseUnits -= previous;
                loose.Remove(p);
            }
            detached += Unit - previous;
        }

        public bool Balanced(int collected) => detached == Unit * (long)collected + LooseUnits;
    }
}
