using System;

namespace Superorganism.Application
{
    public readonly struct StepObservation
    {
        public int Exchanges { get; }
        public double Sugar { get; }
        public int RootContacts { get; }
        internal StepObservation(LiveColonySession session) =>
            (Exchanges, Sugar, RootContacts) = (session.WorkerExchanges, session.DeliveredSugar, session.RootContacts);
    }

    public sealed class SimulationPlaybackService
    {
        private readonly SimulationSchedule schedule = new();
        public TimeScale Scale => schedule.Scale;
        public void CycleSpeed() => schedule.Cycle();
        public void Reset() => schedule.Reset();

        public bool Step(LiveColonySession session, Func<StepObservation, bool> stop)
        {
            var before = new StepObservation(session);
            session.Step();
            if (!stop(before)) return false;
            Reset();
            return true;
        }

        public int Advance(LiveColonySession session, float seconds, Func<StepObservation, bool> stop,
            Func<bool> hold)
        {
            int budget = schedule.Accrue(seconds);
            for (int i = 0; i < budget; i++)
            {
                if (Step(session, stop)) return i + 1;
                bool wait = hold();
                schedule.CompleteTick(wait);
                if (wait) return i + 1;
            }
            return budget;
        }
    }
}
