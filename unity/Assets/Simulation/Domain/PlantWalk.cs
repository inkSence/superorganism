using System;
using System.Collections.Generic;
using System.Numerics;

namespace Superorganism.Domain
{
    // Intrinsic coordinates keep a scout on the same living leaflet as the shoot grows.
    internal sealed class PlantWalk
    {
        internal PlantWalk Copy() => (PlantWalk)MemberwiseClone();

        private const float Stride = .046f;
        private int node = -1;
        private bool far, returning, lateral;
        private float spread, reach, phase, sweep;
        public bool Scouting => node >= 0;
        public bool OnPetiole => lateral;
        public bool OnBlade => phase >= 2 && phase <= 3;
        // Climbers that take a lateral use the sign of their original turn
        // to choose a face. Keep that choice until the scout rejoins the stem.
        public bool Underside => lateral && sweep < 0;
        public int Leaf => Scouting ? 2 * node + (far ? 1 : 0) : -1;
        public float BladeProgress => OnBlade ? phase - 2 : 0;

        public void Mount(ColonyAnt ant, Vector3 normal, Random choices)
        {
            ant.Cling(normal);
            sweep = (float)(choices.NextDouble() * 2 - 1) * 2.5f;
            // Occasionally follow a lateral instead of going directly to the aphid clusters.
            if (ant.Load > 0 || ant.Energy < .55 || ant.Memory < 0 ||
                choices.NextDouble() > (ant.Memory == ant.FoodPatch ? .08 : .22)) return;
            node = 0;
            phase = 0;
            returning = false;
            far = choices.Next(2) == 1;
            spread = (.22f + .56f * (float)choices.NextDouble()) * (choices.Next(2) == 0 ? 1 : -1);
            reach = .58f + .34f * (float)choices.NextDouble();
        }

        // Deflect around the stem using only neighbours within antennal reach.
        // Blend back into the approach before the last steps to a feeding site.
        private static float Pass(ColonyAnt ant, IReadOnlyList<ColonyAnt> neighbours,
            float slope, float remaining, float radius)
        {
            var grip = ant.SupportNormal.Value;
            var tangent = new Vector3(-grip.Z, 0, grip.X);
            float direction = Math.Sign(remaining);
            float correction = 0;
            for (int i = 0; i < neighbours.Count; i++)
            {
                var other = neighbours[i];
                if (other == ant || other.FoodPatch != ant.FoodPatch || other.SupportNormal is not { } face ||
                    other.PlantWalk.OnPetiole || Vector3.Dot(grip, face) < .55f) continue;
                float size = (ant.Size + other.Size) * .5f;
                float ahead = (other.Position.Y - ant.Position.Y) * direction;
                if (ahead < -.015f || ahead > .32f * size) continue;
                float side = Vector3.Dot(face, tangent) * (radius + .07f * size);
                float weight = (1 - Math.Abs(side) / (.153f * size))
                    * Math.Clamp((.32f * size - ahead) / (.16f * size), 0, 1);
                if (weight <= Math.Abs(correction)) continue;
                // Same track: break ties in opposite directions, even for co-travellers.
                correction = weight * (Math.Abs(side) < .001f ? ant.Id < other.Id ? -1 : 1 : -Math.Sign(side));
            }
            return slope + correction * Math.Clamp((Math.Abs(remaining) - .09f) / .16f, 0, 1) * 1.24f / radius;
        }

        public bool Climb(ColonyAnt ant, Vector3 root, BeanCanopy plant, float height, Vector3 face,
            IReadOnlyList<ColonyAnt> neighbours)
        {
            float y = ant.Position.Y;
            float remaining = height - y;
            var normal = ant.SupportNormal.Value;
            float angle = MathF.Atan2(normal.Z, normal.X);
            float turn = MathF.Atan2(face.Z * normal.X - face.X * normal.Z, Vector3.Dot(normal, face));
            // Follow the circumference rather than cutting chords through the stem.
            float range = Math.Abs(remaining);
            float slope = turn / Math.Max(Stride, range);
            if (range > .30f && !Scouting)
                slope += sweep * MathF.Sin(MathF.PI * Math.Min(y / 2.3f, 1));
            float radius = plant.Radius(y, normal);
            if (range > .09f && y < BroadBean.Node)
                slope = Pass(ant, neighbours, slope, remaining, radius);
            float step = Stride / MathF.Sqrt(1 + radius * radius * slope * slope);
            float delta = range <= Stride ? Math.Clamp(turn, -Stride / radius, Stride / radius) : slope * step;
            if (range <= Stride && Math.Abs(turn) * radius <= Stride)
                step = MathF.Sqrt(Math.Max(0, Stride * Stride - delta * delta * radius * radius));
            else if (range <= Stride) step = 0;
            float next = y + Math.Clamp(remaining, -step, step);
            var grip = new Vector3(MathF.Cos(angle + delta), 0, MathF.Sin(angle + delta));
            Vector3 target = root + plant.Centre(next) + grip * plant.Radius(next, grip);
            bool arrived = ant.Move(target, Stride);
            var offset = ant.Position - root - plant.Centre(ant.Position.Y);
            ant.Cling(Vector3.Normalize(offset));
            return arrived && Math.Abs(next - height) < .00001f && Math.Abs(turn - delta) < .0001f;
        }

        public void Scout(ColonyAnt ant, Vector3 root, BeanCanopy plant, Random choices,
            IReadOnlyList<ColonyAnt> neighbours)
        {
            ant.Act(AntAction.Explore);
            var stalk = plant.At(node);
            var radial = stalk.Joint - stalk.Base;
            radial.Y = 0;
            radial = Vector3.Normalize(radial);
            if (returning)
            {
                if (Climb(ant, root, plant, FoundingNest.Ground, BroadBean.Flank(ant.FoodSite), neighbours))
                {
                    node = -1;
                    ant.Dismount();
                }
                return;
            }
            var axis = Vector3.Normalize(stalk.Joint - stalk.Base);
            var top = Vector3.Normalize(Vector3.UnitY - axis * axis.Y);
            if (sweep < 0) top = -top;
            float junction = stalk.Junction(plant, radial, top);
            if (!lateral)
            {
                if (!Climb(ant, root, plant, stalk.Contact(junction, top).Y, radial, neighbours)) return;
                // Decide at each junction, with no knowledge of the yield above it.
                if (node + 1 < plant.Count && plant.At(node + 1).Scale > .34f && choices.NextDouble() < .72)
                {
                    node++;
                }
                else lateral = true;
                return;
            }

            var blade = far ? stalk.Far : stalk.Near;
            var fork = stalk.Contact(1, top);
            float dt = phase < 1 || phase >= 4 ? .04f : OnBlade ? .006f : .10f;
            float next = Math.Min(MathF.Floor(phase) + 1, phase + dt / stalk.Scale);
            Vector3 point, normal;
            if (next >= 2 && next <= 3)
            {
                float arc = (next - 2) * MathF.PI;
                float t = Math.Max(0, MathF.Sin(arc)) * reach;
                float x = spread * MathF.Sin(arc * 2);
                point = blade.Point(t, x);
                normal = blade.Normal(t, x) * (Underside ? -1 : 1);
            }
            else
            {
                float t = next > 3 ? 5 - next : next;
                if (t <= 1)
                {
                    point = stalk.Contact(junction + (1 - junction) * t, top);
                    normal = Vector3.Normalize(Vector3.Lerp(radial, top, Math.Min(1, t * 5)));
                }
                else
                {
                    point = Vector3.Lerp(fork, blade.Root, t - 1);
                    var face = blade.Normal(0, 0) * (Underside ? -1 : 1);
                    normal = Vector3.Normalize(Vector3.Lerp(top, face, t - 1));
                }
            }
            if (!ant.Move(root + point, Stride)) return;
            ant.Cling(normal);
            phase = next;
            if (phase >= 5)
            {
                phase = 0;
                lateral = false;
                returning = true;
            }
        }
    }
}
