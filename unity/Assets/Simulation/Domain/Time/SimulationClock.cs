namespace Superorganism.Domain
{
    // One world owns one clock. Forking the world copies its exact tick by value.
    internal readonly struct SimulationClock
    {
        internal const int TicksPerSecond = 20;
        internal const int TicksPerSurfaceDay = 240;
        public int Tick { get; }
        private SimulationClock(int tick) => Tick = tick;
        public SimulationClock Next() => new(checked(Tick + 1));
        public bool StartsDay => Tick > 0 && Tick % TicksPerSurfaceDay == 0;
    }
}
