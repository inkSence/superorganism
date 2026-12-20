using Superorganism.Application;

namespace Superorganism.Presentation
{
    public readonly struct FrameUpdatePlan
    {
        public bool Redraw { get; }
        public bool Advanced { get; }
        internal FrameUpdatePlan(bool viewChanged, bool advanced) =>
            (Redraw, Advanced) = (viewChanged || advanced, advanced);
    }

    public sealed class PresentationClock
    {
        private bool invalidated = true;
        private int displayedTick = -1;
        public void Invalidate() => invalidated = true;
        public FrameUpdatePlan Plan(int tick) => new(invalidated, tick != displayedTick);
        public void Presented(int tick) => (displayedTick, invalidated) = (tick, false);
    }

    public static class ObservationPolicy
    {
        // Preserve the existing close-observation behaviour at 1x and 4x.
        public static bool ShowGrip(TimeScale scale, int displayedRevision, int currentRevision) =>
            scale.Factor <= 4 && displayedRevision != currentRevision;
    }
}
