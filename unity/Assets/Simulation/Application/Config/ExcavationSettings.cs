using System;
using Superorganism.Domain;

namespace Superorganism.Application
{
    // Stable trial numbers for the Nestbau comparison in docs/NEST_STUDY.md.
    internal static class ExcavationSettings
    {
        internal const int Control = -1, LastTrial = 107;
        internal static readonly ExcavationRules Workers = new(4, .004, 2, 5, .84, 4, false);

        // One control, then a complete two-level factorial design.
        internal static ExcavationRules Rules(int id)
        {
            if (id == Control) return Workers;
            // Contrast four levels of local inhibition, then refine between 3 and 6.
            if (id is >= 84 and <= 107)
            {
                int i = id - 84;
                return new((i & 1) == 0 ? 2 : 4, (i & 2) == 0 ? .018 : .008,
                    2, 7, .96, 4, junctionCost: i < 16 ? 3 + 3 * (i / 4) : i / 4);
            }
            // Lower branching rates that also reduced digging on repeated visits.
            if (id == 80) return new(4, .004, 2, 6, .96, 3);
            if (id == 81) return new(2, .008, 2, 6, .96, 3);
            if (id == 82) return new(4, .004, 2, 7, .96, 3);
            if (id == 83) return new(4, .006, 2, 7, .96, 5);
            // Follow-up near the high-response, shallow-pitch candidates.
            if (id is >= 64 and <= 79)
                return new((id & 1) == 0 ? 2 : 4, (id & 2) == 0 ? .012 : .018,
                    2, (id & 4) == 0 ? 6 : 7, .96, (id & 8) == 0 ? 4 : 5);
            if (id is < 0 or > 63) throw new ArgumentOutOfRangeException(nameof(id));
            return new((id & 1) == 0 ? 2 : 4, (id & 2) == 0 ? .008 : .032,
                (id & 4) == 0 ? 2 : 4, (id & 8) == 0 ? 5 : 7,
                (id & 16) == 0 ? .70 : .96, (id & 32) == 0 ? 3 : 5);
        }
    }
}
