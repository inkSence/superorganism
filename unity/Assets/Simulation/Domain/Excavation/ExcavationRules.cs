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

    // Per-worker decision rules. Distances use physical strides, never colony dimensions.
    internal sealed class ExcavationRules
    {
        public readonly ExcavationGeometry Geometry;
        public readonly double ContactSensitivity, TrafficSensitivity, SiteFidelity, GravityPitch;
        public readonly int ActivationHalfLife, MemoryDuration, ApproachStrides, StepsPerContact;
        public readonly double ExplorationTendency, FreshnessGain;
        public readonly int FreshnessHalfLife;

        public ExcavationRules(ExcavationGeometry geometry, double contactSensitivity, int activationHalfLife,
            double trafficSensitivity, double siteFidelity, int memoryDuration, int approachStrides,
            double gravityPitch, int stepsPerContact, double explorationTendency, double freshnessGain,
            int freshnessHalfLife)
        {
            Geometry = geometry ?? throw new ArgumentNullException(nameof(geometry));
            static bool Fraction(double x) => x >= 0 && x <= 1;
            if (!Fraction(contactSensitivity) || !Fraction(trafficSensitivity) || !Fraction(siteFidelity) ||
                !Fraction(explorationTendency) || !Fraction(freshnessGain) || !(gravityPitch >= 0 && gravityPitch <= 1.36) ||
                activationHalfLife <= 0 || memoryDuration <= 0 || approachStrides <= 0 ||
                stepsPerContact <= 0 || freshnessHalfLife <= 0)
                throw new ArgumentException("Invalid excavation response");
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
            energy >= .38 && neighbours + ContactSensitivity * activation >= 2 + id % 3;

        public int SearchBudget(int neighbours, double energy) =>
            NestExpansion.Probes * (int)(Math.Min(240, StepsPerContact * (neighbours + 1)) *
                Math.Clamp(energy / .65, .5, 1));

        public int SearchCost(int neighbours) => Math.Max(0, 3 - Math.Max(0, neighbours - 4));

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
            return Math.Min(1, .45 * SideReadiness(strides) + traffic);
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
