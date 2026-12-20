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
        public FrameUpdatePlan Plan(int tick) => ObservationPolicy.Plan(invalidated, displayedTick, tick);
        public void Presented(int tick) => (displayedTick, invalidated) = (tick, false);
    }

    public static class ObservationPolicy
    {
        // A frame shows the last complete tick in this batch. Explicit observation
        // stops end the batch on the exact event, even during catch-up.
        public static FrameUpdatePlan Plan(bool viewChanged, int displayed, int current) =>
            new(viewChanged, current != displayed);
    }
}
