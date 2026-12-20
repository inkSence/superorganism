using System.Collections.Generic;
using System.Numerics;

namespace Superorganism.Domain
{
    internal sealed class ReturnResponse
    {
        public readonly double Fidelity;
        public readonly int Lifetime, StepsPerProbe;
        public readonly bool Retry, SenseWidth;

        public ReturnResponse(double fidelity, int lifetime, int stepsPerProbe, bool retry, bool senseWidth) =>
            (Fidelity, Lifetime, StepsPerProbe, Retry, SenseWidth) =
            (fidelity, lifetime, stepsPerProbe, retry, senseWidth);
    }

    // One worker's last productive approach. The array is immutable after capture,
    // so a fork can share it. A missed visit halves confidence, two erase the path.
    internal sealed class ExcavationMemory
    {
        private readonly Vector3[] path;
        private readonly int learned, failures;
        private readonly double yieldFraction;
        public readonly Vector3 Target;
        public int Count => path.Length;
        public Vector3 Step(int index) => path[path.Length - 1 - index];

        public ExcavationMemory(Stack<Vector3> visited, Vector3 target, int age, double fraction)
            : this(visited.ToArray(), target, age, fraction, 0) { }

        private ExcavationMemory(Vector3[] visited, Vector3 target, int age, double fraction, int misses) =>
            (path, Target, learned, yieldFraction, failures) = (visited, target, age, fraction, misses);

        public double Confidence(int age, ReturnResponse response) =>
            response.Fidelity * (.5 + .5 * yieldFraction) * (failures == 0 ? 1 : .5) *
            System.Math.Max(0, 1 - (age - learned) / (double)response.Lifetime);

        public ExcavationMemory Miss() => failures > 0 ? null :
            new ExcavationMemory(path, Target, learned, yieldFraction, 1);
    }
}
