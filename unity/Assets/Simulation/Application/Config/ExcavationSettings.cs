using System;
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

        // Both sets were matched to scanned Lasius niger nests, see docs/NEST_MATCH.md.
        private static readonly ExcavationRules Lobed = Create(
            trafficSensitivity: .08, siteFidelity: .18, approachStrides: 36,
            chambers: new ChamberResponse(initiation: .0365, growth: .71, interval: 9, span: 27.7, pitch: .51,
                elongation: .98, crowding: .36, outbound: .088, roomCost: 0),
            gravityPitch: 1.27, stepsPerContact: 191, explorationTendency: .0048,
            forkWork: 0, descent: .55, reluctance: 1);

        private static readonly ExcavationRules Steep = Create(
            trafficSensitivity: .08, siteFidelity: .15, approachStrides: 36,
            chambers: new ChamberResponse(initiation: .039, growth: .91, interval: 5, span: 29.2, pitch: .83,
                elongation: .61, crowding: .05, outbound: .014, roomCost: 0),
            gravityPitch: 1.35, stepsPerContact: 216, explorationTendency: .0072,
            forkWork: 0, descent: .77, reluctance: 1);

        internal static ExcavationRules For(DiggingBehavior behavior) => behavior switch
        {
            DiggingBehavior.Established => Workers,
            DiggingBehavior.Lobed => Lobed,
            DiggingBehavior.Steep => Steep,
            _ => throw new ArgumentOutOfRangeException(nameof(behavior))
        };

        internal static ExcavationRules Create(double trafficSensitivity, double siteFidelity,
            int approachStrides, ChamberResponse chambers = null, double gravityPitch = 1.16,
            int stepsPerContact = 17, double explorationTendency = .009, double forkWork = .45,
            double descent = 0, int reluctance = 2) => new(Geometry,
                contactSensitivity: .55, activationHalfLife: 160, trafficSensitivity: trafficSensitivity,
                siteFidelity: siteFidelity, memoryDuration: 2400, approachStrides: approachStrides,
                gravityPitch: gravityPitch, stepsPerContact: stepsPerContact, explorationTendency: explorationTendency,
                freshnessGain: .20, freshnessHalfLife: 240, chambers: chambers,
                forkWork: forkWork, descent: descent, reluctance: reluctance);
    }
}
