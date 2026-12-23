using System;

namespace Superorganism.Domain
{
    // Physical distances are specified in millimetres, independent of resolution.
    internal sealed class ExcavationGeometry
    {
        public readonly GripRange QueenGrip, WorkerGrip;
        public readonly float QueenSweep, WorkerSweep;
        public readonly double ProbeSpacing;

        public ExcavationGeometry(GripRange queen, GripRange worker, float queenSweep, float workerSweep,
            double probeSpacing)
        {
            if (!(queenSweep > 0 && workerSweep > 0 && probeSpacing > 0))
                throw new System.ArgumentOutOfRangeException(nameof(probeSpacing));
            (QueenGrip, WorkerGrip) = (queen, worker);
            (QueenSweep, WorkerSweep) = (queenSweep, workerSweep);
            ProbeSpacing = probeSpacing * WorldScale.Millimetre;
        }
    }

    // Local response to confinement. A worker opens a niche after a long narrow
    // stretch, and existing niches attract further work until they are roomy.
    internal sealed class ChamberResponse
    {
        public static readonly ChamberResponse None = new(0, 0, 1, 1, 0, 0, 0, 1, 3);
        public readonly double Initiation, Growth, Span, Pitch, Elongation, Crowding, Outbound;
        public readonly int Interval, RoomCost;
        public bool Active => Initiation > 0 || Growth > 0;

        // Probabilities per stride, interval in strides, span in mm, pitch in radians.
        // Elongation is the share of work that follows the common direction of a depth.
        // Outbound is the share of the response on the way to the front. A worker
        // returning without a load responds fully.
        public ChamberResponse(double initiation, double growth, int interval, double span, double pitch,
            double elongation, double crowding, double outbound, int roomCost)
        {
            static bool Fraction(double x) => x >= 0 && x <= 1;
            if (!Fraction(initiation) || !Fraction(growth) || !Fraction(elongation) || !Fraction(crowding) ||
                !Fraction(outbound) || !(span > 0) || !(pitch >= 0 && pitch <= 1.2) || interval <= 0 || roomCost < 0)
                throw new ArgumentException("Invalid chamber response");
            (Initiation, Growth, Interval, Span, Pitch) = (initiation, growth, interval, span, pitch);
            (Elongation, Crowding, Outbound, RoomCost) = (elongation, crowding, outbound, roomCost);
        }

        // Both widths are felt at the worker's position, in mm. Recent encounters
        // release the share of the response that depends on crowding.
        public double Interest(double width, double passage, double confined, double activation)
        {
            double notch = Math.Max(0, width / passage - 1);
            double start = confined >= Interval ? Initiation : 0;
            double release = 1 - Crowding + Crowding * Math.Min(1, activation);
            return release * Math.Min(1,
                (start + Growth * notch / (1 + notch)) * Math.Clamp(2 * (1 - width / Span), 0, 1));
        }
    }

    // Per-worker decision rules. Distances use physical strides, never colony dimensions.
    internal sealed class ExcavationRules
    {
        public readonly ExcavationGeometry Geometry;
        public readonly double ContactSensitivity, TrafficSensitivity, SiteFidelity, GravityPitch;
        public readonly int ActivationHalfLife, MemoryDuration, ApproachStrides, StepsPerContact;
        public readonly double ExplorationTendency, FreshnessGain;
        public readonly int FreshnessHalfLife;
        public readonly ChamberResponse Chambers;
        // Share of fork visits spent digging there, and of fork choices guided by gravity.
        public readonly double ForkWork, Descent;
        // Neighbours that send the most responsive third of the workers digging.
        public readonly int Reluctance;

        public ExcavationRules(ExcavationGeometry geometry, double contactSensitivity, int activationHalfLife,
            double trafficSensitivity, double siteFidelity, int memoryDuration, int approachStrides,
            double gravityPitch, int stepsPerContact, double explorationTendency, double freshnessGain,
            int freshnessHalfLife, ChamberResponse chambers = null, double forkWork = .45, double descent = 0,
            int reluctance = 2)
        {
            Geometry = geometry ?? throw new ArgumentNullException(nameof(geometry));
            static bool Fraction(double x) => x >= 0 && x <= 1;
            if (!Fraction(contactSensitivity) || !Fraction(trafficSensitivity) || !Fraction(siteFidelity) ||
                !Fraction(forkWork) || !Fraction(descent) || reluctance < 0 ||
                !Fraction(explorationTendency) || !Fraction(freshnessGain) || !(gravityPitch >= 0 && gravityPitch <= 1.36) ||
                activationHalfLife <= 0 || memoryDuration <= 0 || approachStrides <= 0 ||
                stepsPerContact <= 0 || freshnessHalfLife <= 0)
                throw new ArgumentException("Invalid excavation response");
            Chambers = chambers ?? ChamberResponse.None;
            (ForkWork, Descent, Reluctance) = (forkWork, descent, reluctance);
            ContactSensitivity = contactSensitivity;
            ActivationHalfLife = activationHalfLife;
            TrafficSensitivity = trafficSensitivity;
            SiteFidelity = siteFidelity;
            MemoryDuration = memoryDuration;
            ApproachStrides = approachStrides;
            GravityPitch = gravityPitch;
            StepsPerContact = stepsPerContact;
            ExplorationTendency = explorationTendency;
            FreshnessGain = freshnessGain;
            FreshnessHalfLife = freshnessHalfLife;
        }

        public double Attraction(int elapsed) => FreshnessGain * Math.Pow(.5, (double)elapsed / FreshnessHalfLife);

        public bool Motivated(int id, int neighbours, double activation, double energy) =>
            energy >= .38 && neighbours + ContactSensitivity * activation >= Reluctance + id % 3;

        public int SearchBudget(int neighbours, double energy) =>
            NestExpansion.Probes * (int)(Math.Min(240, StepsPerContact * (neighbours + 1)) *
                Math.Clamp(energy / .65, .5, 1));

        public int SearchCost(int neighbours) => Math.Max(0, Chambers.RoomCost - Math.Max(0, neighbours - 4));

        // A long approach favours side work. Local traffic can prompt an earlier widening.
        public double SideReadiness(double strides)
        {
            double effort = strides / ApproachStrides;
            return .15 + .85 * effort * effort / (1 + effort * effort);
        }

        public double Widening(int width, int radius, double activation, double freshness)
        {
            double tightness = 1 - width / (2.5 * (2 * radius + 1));
            return Math.Clamp(tightness * TrafficSensitivity * (activation * ContactSensitivity + freshness), 0, 1);
        }

        public double JunctionInterest(double strides, double activation, double freshness, int width, int radius)
        {
            double traffic = Widening(width, radius, activation, freshness);
            return Math.Min(1, ForkWork * SideReadiness(strides) + traffic);
        }

        public double LateralResponse(double resistance, double widthMm) =>
            Math.Clamp((2.02 - resistance) * 2.5, 0, 1) * Math.Clamp((6 - widthMm) / 2, 0, 1);

        public double Inclination(double previous, double turn, bool branch)
        {
            double angle = Math.Atan(previous / 4);
            double preferred = angle < .52 ? .08 : GravityPitch;
            angle = branch ? angle * .18 : angle + .22 * (preferred - angle);
            return 4 * Math.Tan(Math.Clamp(angle + turn * .35, -.65, 1.36));
        }

        // Reuse a worker's preference at a familiar junction, without making
        // every binary junction on the route lead to the same exit index.
        public int Preference(int choice, FoundingNest.Cell here)
        {
            unchecked
            {
                uint h = (uint)(choice ^ here.X * 73856093 ^ here.Layer * 19349663 ^ here.Z * 83492791);
                h = (h ^ (h >> 16)) * 0x7feb352d;
                return (int)((h ^ (h >> 15)) & int.MaxValue);
            }
        }
    }
}
