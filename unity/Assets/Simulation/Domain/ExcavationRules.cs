namespace Superorganism.Domain
{
    // Local worker responses. No nest-wide measurement enters these decisions.
    internal sealed class ExcavationRules
    {
        public readonly double ForkPenalty, BudChance, RecessResponse;
        public readonly int PitchLimit, StepsPerContact, ShoulderRise, JunctionCost;
        public readonly bool LocalForks;

        public ExcavationRules(double forkPenalty, double budChance, int pitchLimit, int stepsPerContact,
            double recessResponse, int shoulderRise, bool localForks = true, int junctionCost = 0)
        {
            ForkPenalty = forkPenalty;
            BudChance = budChance;
            PitchLimit = pitchLimit;
            StepsPerContact = stepsPerContact;
            RecessResponse = recessResponse;
            ShoulderRise = shoulderRise;
            JunctionCost = junctionCost;
            LocalForks = localForks;
        }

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
