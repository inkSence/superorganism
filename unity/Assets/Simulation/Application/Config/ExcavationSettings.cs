using Superorganism.Domain;

namespace Superorganism.Application
{
    // Lasius niger. Grip and probe dimensions in mm, pitch in radians, decay in ticks.
    internal static class ExcavationSettings
    {
        private static readonly ExcavationGeometry Geometry = new(
            queen: new GripRange(.25, .45), worker: new GripRange(.12, .30),
            queenSweep: 1.6f, workerSweep: 1.15f, probeSpacing: .1112);

        internal static readonly ExcavationRules Workers = Create(
            trafficSensitivity: .08, siteFidelity: .12, approachStrides: 36);

        internal static ExcavationRules Create(double trafficSensitivity, double siteFidelity,
            int approachStrides) => new(Geometry,
                contactSensitivity: .55, activationHalfLife: 160, trafficSensitivity: trafficSensitivity,
                siteFidelity: siteFidelity, memoryDuration: 2400, approachStrides: approachStrides,
                gravityPitch: 1.16, stepsPerContact: 17, explorationTendency: .009,
                freshnessGain: .20, freshnessHalfLife: 240);
    }
}
