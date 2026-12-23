using System;

namespace Superorganism.Application
{
    public enum ExperimentStart { Founding, FirstGeneration, Excavation, Small, Growing }

    // Identifies a reproducible warm-up, not a save of a running trial.
    public readonly struct ExperimentBookmark
    {
        public readonly ExperimentStart Start;
        public readonly int Seed, Tick, Workers, OpenSamples;
        public readonly Climate Climate;
        public readonly Domain.ThermalRegime Temperature;
        public readonly bool AphidPredation;
        public readonly DiggingBehavior Digging;

        public ExperimentBookmark(ExperimentStart start, int seed, Climate climate, Domain.ThermalRegime temperature,
            bool aphidPredation, int tick, int workers, int openSamples,
            DiggingBehavior digging = DiggingBehavior.Established)
        {
            Digging = digging;
            (Start, Seed, Climate, Temperature, AphidPredation) = (start, seed, climate, temperature, aphidPredation);
            (Tick, Workers, OpenSamples) = (tick, workers, openSamples);
        }

        public bool Matches(LiveColonySession session) => Tick == session.Tick &&
            Workers == session.WorkerCount && OpenSamples == session.OpenSamples;
    }

    // Only the private baseline stays frozen. Each trial owns its entire mutable world.
    public sealed class ExcavationExperiment
    {
        private LiveColonySession baseline, candidate;
        public LiveColonySession Session { get; private set; }
        public ExperimentStart Start { get; private set; }
        public ExperimentStart Target { get; private set; }
        private ExperimentBookmark? expected;
        public ExperimentBookmark Bookmark => new(Start, baseline.Seed, baseline.Climate, baseline.Temperature,
            baseline.AphidPredation, baseline.Tick, baseline.WorkerCount, baseline.OpenSamples, baseline.Digging);
        public bool Preparing => candidate != null;
        public int PreparedTicks => candidate?.Tick ?? 0;
        public bool Failed { get; private set; }
        public int Elapsed => Session.Tick - baseline.Tick;
        internal bool AtExcavationStart => !Preparing && !Failed && Start == ExperimentStart.Excavation && Elapsed == 0;

        public int Revisits => Session.WorkTrips.arrivals;
        public double Widened => Volume(Session.ExcavationEffort.widened);
        public double Excavated => Volume(Session.RemovedSamples - baseline.RemovedSamples);
        public double NestVolume => Volume(Session.OpenSamples);

        private static double Volume(int samples) => samples * Math.Pow(
            LiveColonySession.SoilSpacing / (double)SurfaceExperiment.Millimetre, 3);

        public ExcavationExperiment()
        {
            baseline = new LiveColonySession();
            Restore();
        }

        public void Prepare(ExperimentStart start, int seed) => Prepare(start, seed, Session.Digging, null);

        public void Prepare(ExperimentStart start, int seed, DiggingBehavior digging) => Prepare(start, seed, digging, null);

        public void Recreate(ExperimentBookmark bookmark) => Prepare(bookmark.Start, bookmark.Seed, bookmark.Digging, bookmark);

        private void Prepare(ExperimentStart start, int seed, DiggingBehavior digging, ExperimentBookmark? saved)
        {
            expected = saved;
            Target = start;
            Failed = false;
            candidate = new LiveColonySession(seed, digging)
            {
                Temperature = saved?.Temperature ?? Session.Temperature,
                Climate = saved?.Climate ?? Session.Climate,
                AphidPredation = saved?.AphidPredation ?? Session.AphidPredation
            };
            Advance(0);
        }

        // A failed or cancelled preparation must leave the previous run intact.
        public void Advance(int budget)
        {
            while (Preparing)
            {
                if (!candidate.QueenAlive || (Target == ExperimentStart.Excavation && candidate.ExpansionCuts > 0))
                    break;
                if (candidate.Reached(Target))
                {
                    if (expected.HasValue && !expected.Value.Matches(candidate)) break;
                    if (!candidate.MaterialBalanced) throw new InvalidOperationException("Unbalanced soil at start");
                    baseline = candidate;
                    Start = Target;
                    Restore();
                    return;
                }
                if (PreparedTicks >= (expected?.Tick ?? 60000)) break;
                if (budget-- <= 0) return;
                candidate.Step();
            }
            Failed = Preparing;
            candidate = null;
        }

        public void Cancel()
        {
            candidate = null;
            Failed = false;
        }

        public void Restore()
        {
            Cancel();
            Session = baseline.Fork();
        }
    }
}
