using System;
using System.Collections.Generic;
using System.Numerics;

namespace Superorganism.Domain
{
    internal sealed class ForagingTrail
    {
        internal ForagingTrail Copy() => new() { marks = new(marks), decay = new(decay) };

        public const float Interval = .5f * WorldScale.Millimetre;
        private const int Lifetime = 550;
        private Dictionary<(int x, int z), (float strength, int tick)> marks = new();
        private Queue<((int x, int z) key, int tick)> decay = new();

        public static (int x, int z) Index(Vector3 p) =>
            ((int)Math.Round(p.X / Interval), (int)Math.Round(p.Z / Interval));

        private float Read((int x, int z) key, int tick) =>
            marks.TryGetValue(key, out var mark) ? mark.strength * Math.Max(0, 1 - (tick - mark.tick) / (float)Lifetime) : 0;

        public float Sample(Vector3 p, int tick) => Read(Index(p), tick);

        public IEnumerable<(Vector3 position, float strength)> Active(int tick)
        {
            foreach (var key in marks.Keys)
            {
                float value = Read(key, tick);
                if (value > 0) yield return (new Vector3(key.x * Interval, 0, key.z * Interval), value);
            }
        }

        public void Mark(Vector3 p, int tick, int contacts)
        {
            while (decay.Count > 0 && tick - decay.Peek().tick >= Lifetime)
            {
                var old = decay.Dequeue();
                if (marks.TryGetValue(old.key, out var mark) && mark.tick == old.tick) marks.Remove(old.key);
            }
            var key = Index(p);
            float prior = Read(key, tick);
            float dose = .48f / (1 + contacts);
            marks[key] = (prior + dose * (1 - prior), tick);
            decay.Enqueue((key, tick));
        }

        // Only sample the immediate neighbourhood at departure.
        public Vector3 Direction(Vector3 p, int tick, Random random)
        {
            var (x, z) = Index(p);
            Vector3 gradient = default;
            for (int u = -4; u <= 4; u++)
            for (int v = -4; v <= 4; v++)
            {
                if (Math.Max(Math.Abs(u), Math.Abs(v)) != 4) continue;
                gradient += new Vector3(u, 0, v) * (.25f * Read((x + u, z + v), tick));
            }
            return random.NextDouble() < Math.Min(1, gradient.Length()) * .85 ? Vector3.Normalize(gradient) : Vector3.Zero;
        }
    }
}
