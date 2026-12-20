using System;

namespace Superorganism.Application
{
    public readonly struct TimeScale
    {
        public int Factor { get; }
        public TimeScale(int factor)
        {
            if (factor is not (1 or 4 or 8 or 16 or 32)) throw new ArgumentOutOfRangeException(nameof(factor));
            Factor = factor;
        }
        public TimeScale Next() => new(Factor switch { 1 => 4, 32 => 1, _ => 2 * Factor });
    }

    // Fractional ticks belong to playback, never to the colony or its saved state.
    internal sealed class SimulationSchedule
    {
        private double pending;
        public double Backlog => Math.Floor(pending);
        public TimeScale Scale { get; private set; } = new(4);
        public void Cycle() => Scale = Scale.Next();
        public void Reset() => pending = 0;

        public int Accrue(float seconds)
        {
            if (seconds < 0 || !float.IsFinite(seconds)) throw new ArgumentOutOfRangeException(nameof(seconds));
            pending += (double)seconds * Scale.Factor * LiveColonySession.TicksPerSecond;
            return (int)Math.Min(48, pending);
        }

        public void CompleteTick()
        {
            if (pending < 1) throw new InvalidOperationException("No simulation tick due");
            pending--;
        }
    }
}
