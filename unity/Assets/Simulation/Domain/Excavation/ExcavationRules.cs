namespace Superorganism.Domain
{
    // Alternative local responses for the passing-space experiment.
    internal sealed class PassageResponse
    {
        public readonly double WidthInBodies, Fidelity, ContactGain, AngularSpread;
        public readonly double FreshnessGain, WideningChance;
        public readonly int HalfLife, CrowdLimit;

        public PassageResponse(double widthInBodies, double fidelity, double contactGain, double angularSpread,
            double freshnessGain, int halfLife, double wideningChance, int crowdLimit)
        {
            WidthInBodies = widthInBodies;
            Fidelity = fidelity;
            ContactGain = contactGain;
            AngularSpread = angularSpread;
            FreshnessGain = freshnessGain;
            HalfLife = halfLife;
            WideningChance = wideningChance;
            CrowdLimit = crowdLimit;
        }

        public double Attraction(int elapsed) => FreshnessGain * System.Math.Pow(.5, (double)elapsed / HalfLife);

        public double Widening(int width, int radius, double activation, double freshness)
        {
            double tightness = 1 - width / (WidthInBodies * (2 * radius + 1));
            return System.Math.Clamp(tightness * WideningChance * (activation * ContactGain + freshness), 0, 1);
        }
    }

    internal sealed class ChamberResponse
    {
        public readonly int ExtraSteps, MaxNeighbours, ProbeSteps;
        public readonly double FanAngle, RimChance;

        public ChamberResponse(int extraSteps, double fanAngle, double rimChance = 0,
            int maxNeighbours = 0, int probeSteps = 0) =>
            (ExtraSteps, FanAngle, RimChance, MaxNeighbours, ProbeSteps) =
            (extraSteps, fanAngle, rimChance, maxNeighbours, probeSteps);
    }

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

    // Local worker responses. No nest-wide measurement enters these decisions.
    internal sealed class ExcavationRules
    {
        public readonly double ForkPenalty, BudChance, RecessResponse;
        public readonly int PitchLimit, StepsPerContact, ShoulderRise, JunctionCost;
        public readonly bool LocalForks;
        public readonly PassageResponse Passage;
        public readonly ChamberResponse Chamber;
        public readonly ReturnResponse Recall;
        public readonly int RecessWidth;
        private readonly int clearanceCost, crowdRelief;
        public readonly bool RequireOpenPath;
        public readonly ExcavationGeometry Geometry;

        public ExcavationRules(ExcavationGeometry geometry, double forkPenalty, double budChance,
            int pitchLimit, int stepsPerContact,
            double recessResponse, int shoulderRise, bool localForks = true, int junctionCost = 0,
            PassageResponse passage = null, int recessWidth = 0, int clearanceCost = 0,
            int crowdRelief = 0, bool requireOpenPath = false, ChamberResponse chamber = null,
            ReturnResponse recall = null)
        {
            Geometry = geometry ?? throw new System.ArgumentNullException(nameof(geometry));
            this.crowdRelief = crowdRelief;
            RequireOpenPath = requireOpenPath || passage != null;
            Passage = passage;
            Chamber = chamber;
            Recall = recall;
            RecessWidth = recessWidth;
            this.clearanceCost = clearanceCost;
            ForkPenalty = forkPenalty;
            BudChance = budChance;
            PitchLimit = pitchLimit;
            StepsPerContact = stepsPerContact;
            RecessResponse = recessResponse;
            ShoulderRise = shoulderRise;
            JunctionCost = junctionCost;
            LocalForks = localForks;
        }

        // Four neighbours already suffice for the least responsive worker to set out.
        public int SearchCost(int neighbours) =>
            System.Math.Max(0, clearanceCost - crowdRelief * System.Math.Max(0, neighbours - 4));

        // Reuse a worker's preference at a familiar junction, without making
        // every binary junction on the route lead to the same exit index.
        public int Preference(int choice, FoundingNest.Cell here)
        {
            if (!LocalForks) return choice;
            unchecked
            {
                uint h = (uint)(choice ^ here.X * 73856093 ^ here.Layer * 19349663 ^ here.Z * 83492791);
                h = (h ^ (h >> 16)) * 0x7feb352d;
                return (int)((h ^ (h >> 15)) & int.MaxValue);
            }
        }
    }
}
