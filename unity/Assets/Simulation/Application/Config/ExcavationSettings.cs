using System;
using Superorganism.Domain;

namespace Superorganism.Application
{
    // Stable trial numbers for the Nestbau comparison in docs/NEST_STUDY.md.
    public static class ExcavationSettings
    {
        public const int Control = -1, FirstPassageTrial = 108, FirstClearanceTrial = FirstPassageTrial + 256;
        public const int FirstChamberTrial = FirstClearanceTrial + 18, LastTrial = FirstChamberTrial + 29;
        public const int DefaultTrial = 387;
        internal static ExcavationRules Workers => Rules(DefaultTrial);

        internal static readonly GripRange QueenGrip = new(.25, .45);
        internal static readonly GripRange WorkerGrip = new(.12, .30);

        internal static ExcavationRules Rules(int id)
        {
            if (id == Control) return new(QueenGrip, WorkerGrip, 4, .004, 2, 5, .84, 4, false);
            // Short oblique probes at the first constriction, triggered by nearby soil or low traffic.
            if (id is >= 403 and <= LastTrial)
            {
                int i = id - 403;
                return new(QueenGrip, WorkerGrip, 4, .018, 2, 7, .96, 5, chamber: new ChamberResponse(
                    2, .45, .55 + .2 * (i % 3), probeSteps: 2 + i / 3));
            }
            if (id is >= 394 and < 403)
            {
                int i = id - 394;
                return new(QueenGrip, WorkerGrip, 4, .018, 2, 7, .96, 5, chamber: new ChamberResponse(
                    2, .45, .45 + .22 * (i % 3), 3 + i / 3));
            }
            if (id is >= FirstChamberTrial and < 394)
            {
                int i = id - FirstChamberTrial;
                return new(QueenGrip, WorkerGrip, 4, .018, 2, 7, .96, 5, chamber: new ChamberResponse(
                    1 + i % 4, .45 * (i / 4)));
            }
            // In crowded conditions extra neighbours offset the cost of open space.
            if (id is >= 376 and < FirstChamberTrial)
                return new(QueenGrip, WorkerGrip, 4, .018, 2, 7, .96, 5, recessWidth: 22, clearanceCost: 3,
                    crowdRelief: 1 + (id - 376) % 3, requireOpenPath: id >= 379);
            // Same digging responses as 79, varying only the response to open space.
            if (id is >= FirstClearanceTrial and < 376)
            {
                int i = id - FirstClearanceTrial;
                return new(QueenGrip, WorkerGrip, 4, .018, 2, 7, .96, 5,
                    recessWidth: 22 + 3 * (i % 4), clearanceCost: 1 + i / 4);
            }
            // Eight independent local responses on the same substrate as trial 79.
            if (id is >= FirstPassageTrial and < FirstClearanceTrial)
            {
                int bits = id - FirstPassageTrial;
                bool High(int bit) => (bits & (1 << bit)) != 0;
                return new(QueenGrip, WorkerGrip, 4, .018, 2, 7, .96, 5, passage: new PassageResponse(
                    widthInBodies: High(0) ? 2.5 : 1.65, fidelity: High(1) ? .90 : .48,
                    contactGain: High(2) ? 1.2 : .35, angularSpread: High(3) ? .30 : .85,
                    freshnessGain: High(4) ? .85 : .20, halfLife: High(5) ? 1200 : 240,
                    wideningChance: High(6) ? .65 : .16, crowdLimit: High(7) ? 4 : 2));
            }
            // Contrast four levels of local inhibition, then refine between 3 and 6.
            if (id is >= 84 and <= 107)
            {
                int i = id - 84;
                return new(QueenGrip, WorkerGrip, (i & 1) == 0 ? 2 : 4, (i & 2) == 0 ? .018 : .008,
                    2, 7, .96, 4, junctionCost: i < 16 ? 3 + 3 * (i / 4) : i / 4);
            }
            // Lower branching rates that also reduced digging on repeated visits.
            if (id == 80) return new(QueenGrip, WorkerGrip, 4, .004, 2, 6, .96, 3);
            if (id == 81) return new(QueenGrip, WorkerGrip, 2, .008, 2, 6, .96, 3);
            if (id == 82) return new(QueenGrip, WorkerGrip, 4, .004, 2, 7, .96, 3);
            if (id == 83) return new(QueenGrip, WorkerGrip, 4, .006, 2, 7, .96, 5);
            // Follow-up near the high-response, shallow-pitch candidates.
            if (id is >= 64 and <= 79)
                return new(QueenGrip, WorkerGrip, (id & 1) == 0 ? 2 : 4, (id & 2) == 0 ? .012 : .018,
                    2, (id & 4) == 0 ? 6 : 7, .96, (id & 8) == 0 ? 4 : 5);
            if (id is < 0 or > 63) throw new ArgumentOutOfRangeException(nameof(id));
            return new(QueenGrip, WorkerGrip, (id & 1) == 0 ? 2 : 4, (id & 2) == 0 ? .008 : .032,
                (id & 4) == 0 ? 2 : 4, (id & 8) == 0 ? 5 : 7,
                (id & 16) == 0 ? .70 : .96, (id & 32) == 0 ? 3 : 5);
        }
    }
}
