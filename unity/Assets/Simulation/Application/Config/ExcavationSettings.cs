using System;
using Superorganism.Domain;

namespace Superorganism.Application
{
    // Stable trial numbers for the Nestbau comparison in docs/NEST_STUDY.md.
    public static class ExcavationSettings
    {
        public const int Control = -1, FirstPassageTrial = 108, FirstClearanceTrial = FirstPassageTrial + 256;
        public const int FirstChamberTrial = FirstClearanceTrial + 18, FirstFineTrial = FirstChamberTrial + 30;
        public const int FirstMemoryTrial = FirstFineTrial + 8;
        public const int ColumnControl = FirstMemoryTrial + 255, LastTrial = ColumnControl + 26;
        public const int DefaultTrial = 415;
        public const int JunctionTrial = 698, DeepGalleryTrial = 699, ChamberTrial = 700;
        internal static ExcavationRules Workers => Rules(DefaultTrial);

        // Independent of SOIL_DETAIL_4 and the behavioural comparison.
        private static readonly ExcavationGeometry Geometry = new(
            queen: new GripRange(.25, .45), worker: new GripRange(.12, .30),
            queenSweep: 1.6f, workerSweep: 1.15f, probeSpacing: .1112);

        internal static ExcavationRules Rules(int id)
        {
            if (id == Control) return new(Geometry, 4, .004, 2, 5, .84, 4, false);
            // Rule 415 on deeper soil, followed by a factorial gravity / fork / recess comparison.
            if (id == ColumnControl)
                return new(Geometry, 4, .018, 2, 7, .96, 5, recessWidth: 22, clearanceCost: 3,
                    crowdRelief: 1, chamber: new ChamberResponse(2, .45, .75, probeSteps: 4), deepSoil: true);
            if (id > ColumnControl + 22 && id <= LastTrial)
            {
                int bits = id - ColumnControl - 23;
                return new(Geometry, 5, .009, 19, 17, .70, 2, chamber: new ChamberResponse(0, .8),
                    descent: new DescentResponse(1.16, .001, .58, 3, selective: true, followSlope: true,
                        approachStrides: (bits & 1) == 0 ? 0 : 80, junctionProbe: (bits & 2) == 0 ? .35 : .8));
            }
            if (id > ColumnControl + 16 && id <= ColumnControl + 22)
            {
                // Paired follow-ups to 693. Length of the outbound walk modulates side probes.
                int bits = id > ColumnControl + 20 ? 1 : id - ColumnControl - 17;
                int approach = id <= ColumnControl + 20 ? 0 : id == ColumnControl + 21 ? 80 : 160;
                return new(Geometry, 5, (bits & 1) == 0 ? .002 : .009, 19, 17, .70, 2,
                    chamber: new ChamberResponse(0, .8),
                    descent: new DescentResponse(1.16, .001, .58, (bits & 2) == 0 ? 3 : 6,
                        selective: true, followSlope: true, approachStrides: approach));
            }
            if (id > ColumnControl + 8 && id <= ColumnControl + 16)
            {
                int bits = id - ColumnControl - 9;
                return new(Geometry, 5, (bits & 2) == 0 ? .001 : .006, 19, 17, .70, 2,
                    chamber: new ChamberResponse(0, .8),
                    descent: new DescentResponse((bits & 1) == 0 ? .84 : 1.16,
                        .001, .72, (bits & 4) == 0 ? 3 : 6, selective: true));
            }
            if (id > ColumnControl && id <= ColumnControl + 8)
            {
                int bits = id - ColumnControl - 1;
                return new(Geometry, 4, .004, 19, 13, .78, 3,
                    chamber: new ChamberResponse(0, 1.1),
                    descent: new DescentResponse((bits & 1) == 0 ? .78 : 1.18,
                        (bits & 2) == 0 ? .002 : .035, .85, (bits & 4) == 0 ? 2 : 5));
            }
            // 255 paired alternatives plus the unchanged control 415.
            if (id is >= FirstMemoryTrial and < ColumnControl)
            {
                int bits = id - FirstMemoryTrial + 1;
                bool High(int bit) => (bits & (1 << bit)) != 0;
                var recall = new ReturnResponse(High(6) ? .88 : .40, High(7) ? 9600 : 2400,
                    High(5) ? 6 : 2, High(0), High(2));
                return new(Geometry, 4, High(4) ? .006 : .018, 2, 7, .96, 5,
                    recessWidth: 22, clearanceCost: High(3) ? 1 : 3, crowdRelief: 1,
                    chamber: new ChamberResponse(2, .45, High(1) ? .25 : .75, probeSteps: 4),
                    recall: recall);
            }
            // Cross rim probing, room and junction responses. The unmodified
            // pair already exists (387/410), so 412/413 isolate rarer branching.
            if (id is >= FirstFineTrial and < FirstMemoryTrial)
            {
                int bits = id - FirstFineTrial;
                bool rim = (bits & 1) != 0, room = (bits & 2) != 0, junction = (bits & 4) != 0;
                return new(Geometry, 4, bits < 2 ? .006 : .018, 2, 7, .96, 5,
                    junctionCost: junction ? 3 * NestExpansion.Probes : 0,
                    recessWidth: 22, clearanceCost: room ? 3 : 0, crowdRelief: 1,
                    chamber: new ChamberResponse(2, .45, rim ? .75 : 0, probeSteps: 4));
            }
            // Short oblique probes at the first constriction, triggered by nearby soil or low traffic.
            if (id is >= 403 and < FirstFineTrial)
            {
                int i = id - 403;
                return new(Geometry, 4, .018, 2, 7, .96, 5, chamber: new ChamberResponse(
                    2, .45, .55 + .2 * (i % 3), probeSteps: 2 + i / 3));
            }
            if (id is >= 394 and < 403)
            {
                int i = id - 394;
                return new(Geometry, 4, .018, 2, 7, .96, 5, chamber: new ChamberResponse(
                    2, .45, .45 + .22 * (i % 3), 3 + i / 3));
            }
            if (id is >= FirstChamberTrial and < 394)
            {
                int i = id - FirstChamberTrial;
                return new(Geometry, 4, .018, 2, 7, .96, 5, chamber: new ChamberResponse(
                    1 + i % 4, .45 * (i / 4)));
            }
            // In crowded conditions extra neighbours offset the cost of open space.
            if (id is >= 376 and < FirstChamberTrial)
                return new(Geometry, 4, .018, 2, 7, .96, 5, recessWidth: 22, clearanceCost: 3,
                    crowdRelief: 1 + (id - 376) % 3, requireOpenPath: id >= 379);
            // Same digging responses as 79, varying only the response to open space.
            if (id is >= FirstClearanceTrial and < 376)
            {
                int i = id - FirstClearanceTrial;
                return new(Geometry, 4, .018, 2, 7, .96, 5,
                    recessWidth: 22 + 3 * (i % 4), clearanceCost: 1 + i / 4);
            }
            // Eight independent local responses on the same substrate as trial 79.
            if (id is >= FirstPassageTrial and < FirstClearanceTrial)
            {
                int bits = id - FirstPassageTrial;
                bool High(int bit) => (bits & (1 << bit)) != 0;
                return new(Geometry, 4, .018, 2, 7, .96, 5, passage: new PassageResponse(
                    widthInBodies: High(0) ? 2.5 : 1.65, fidelity: High(1) ? .90 : .48,
                    contactGain: High(2) ? 1.2 : .35, angularSpread: High(3) ? .30 : .85,
                    freshnessGain: High(4) ? .85 : .20, halfLife: High(5) ? 1200 : 240,
                    wideningChance: High(6) ? .65 : .16, crowdLimit: High(7) ? 4 : 2));
            }
            // Contrast four levels of local inhibition, then refine between 3 and 6.
            if (id is >= 84 and <= 107)
            {
                int i = id - 84;
                return new(Geometry, (i & 1) == 0 ? 2 : 4, (i & 2) == 0 ? .018 : .008,
                    2, 7, .96, 4, junctionCost: i < 16 ? 3 + 3 * (i / 4) : i / 4);
            }
            // Lower branching rates that also reduced digging on repeated visits.
            if (id == 80) return new(Geometry, 4, .004, 2, 6, .96, 3);
            if (id == 81) return new(Geometry, 2, .008, 2, 6, .96, 3);
            if (id == 82) return new(Geometry, 4, .004, 2, 7, .96, 3);
            if (id == 83) return new(Geometry, 4, .006, 2, 7, .96, 5);
            // Follow-up near the high-response, shallow-pitch candidates.
            if (id is >= 64 and <= 79)
                return new(Geometry, (id & 1) == 0 ? 2 : 4, (id & 2) == 0 ? .012 : .018,
                    2, (id & 4) == 0 ? 6 : 7, .96, (id & 8) == 0 ? 4 : 5);
            if (id is < 0 or > 63) throw new ArgumentOutOfRangeException(nameof(id));
            return new(Geometry, (id & 1) == 0 ? 2 : 4, (id & 2) == 0 ? .008 : .032,
                (id & 4) == 0 ? 2 : 4, (id & 8) == 0 ? 5 : 7,
                (id & 16) == 0 ? .70 : .96, (id & 32) == 0 ? 3 : 5);
        }
    }
}
