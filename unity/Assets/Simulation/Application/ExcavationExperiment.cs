using System;

namespace Superorganism.Application
{
    internal enum ExperimentStart { Founding, FirstGeneration, Excavation, Small, Growing }

    // Identifies a reproducible warm-up, not a save of a running trial.
    internal readonly struct ExperimentBookmark
    {
        public readonly ExperimentStart Start;
        public readonly int Seed, Tick, Workers, OpenSamples;
        public readonly Climate Climate;
        public readonly Domain.ThermalRegime Temperature;
        public readonly bool AphidPredation;

        public ExperimentBookmark(ExperimentStart start, int seed, Climate climate, Domain.ThermalRegime temperature,
            bool aphidPredation, int tick, int workers, int openSamples)
        {
            (Start, Seed, Climate, Temperature, AphidPredation) = (start, seed, climate, temperature, aphidPredation);
            (Tick, Workers, OpenSamples) = (tick, workers, openSamples);
        }

        public bool Matches(LiveColonySession session) => Tick == session.Tick &&
            Workers == session.WorkerCount && OpenSamples == session.OpenSamples;
    }

    // Only the private baseline stays frozen. Each trial owns its entire mutable world.
    internal sealed class ExcavationExperiment
    {
        private LiveColonySession baseline, candidate;
        public LiveColonySession Session { get; private set; }
        public ExperimentStart Start { get; private set; }
        public ExperimentStart Target { get; private set; }
        private ExperimentBookmark? expected;
        public ExperimentBookmark Bookmark => new(Start, baseline.Seed, baseline.Climate, baseline.Temperature,
            baseline.AphidPredation, baseline.Tick, baseline.WorkerCount, baseline.OpenSamples);
        public bool Preparing => candidate != null;
        public int PreparedTicks => candidate?.Tick ?? 0;
        public bool Failed { get; private set; }
        public int Elapsed => Session.Tick - baseline.Tick;
        public int Trial { get; private set; }
        public bool CanChooseTrial => !Preparing && !Failed && Start == ExperimentStart.Excavation && Elapsed == 0;

        public void ChooseTrial(int id)
        {
            if (!CanChooseTrial) throw new InvalidOperationException("Choose a rule at the Nestbau baseline");
            Session.SetExcavationRules(ExcavationSettings.Rules(id));
            Trial = id;
        }
        public bool PassageTrial => Trial is >= ExcavationSettings.FirstPassageTrial and < ExcavationSettings.FirstClearanceTrial;
        public bool HighResponse(int bit) => PassageTrial && ((Trial - ExcavationSettings.FirstPassageTrial) & (1 << bit)) != 0;

        public void ToggleResponse(int bit)
        {
            if (!PassageTrial || bit is < 0 or > 7) throw new ArgumentOutOfRangeException(nameof(bit));
            int flags = Trial - ExcavationSettings.FirstPassageTrial;
            ChooseTrial(ExcavationSettings.FirstPassageTrial + (flags ^ (1 << bit)));
        }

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

        public void Prepare(ExperimentStart start, int seed) => Prepare(start, seed, null);

        public void Recreate(ExperimentBookmark bookmark) => Prepare(bookmark.Start, bookmark.Seed, bookmark);

        private void Prepare(ExperimentStart start, int seed, ExperimentBookmark? saved)
        {
            expected = saved;
            Target = start;
            Failed = false;
            candidate = new LiveColonySession(seed)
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
            Trial = ExcavationSettings.DefaultTrial;
        }
    }
}
