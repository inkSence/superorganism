using System;
using System.Numerics;

namespace Superorganism.Domain
{
    // One immutable surface per growth step, in coordinates relative to the root.
    internal sealed class BeanCanopy
    {
        private readonly Petiole[] petioles = new Petiole[6];
        public int Count { get; }
        public Petiole At(int node) => petioles[node];
        private readonly int id;
        private readonly float height;

        public BeanCanopy(int id, float height, float vigour)
        {
            this.id = id;
            this.height = height;
            var random = new Random(87 + id * 13);
            float Sample() => (float)random.NextDouble();
            for (int i = 0; i < petioles.Length; i++)
            {
                int side = (i + id) % 2 == 0 ? 1 : -1;
                if (i == 0 && id == 0) side = -1;
                Vector3 start = i == 0 ? Vector3.UnitY * (1.18f + .36f * id) : Shoot((i - 1) * .216f);
                float size = i == 0 ? .78f : i == 1 ? 1 :
                    Math.Clamp((height - BroadBean.Node - .61f * (i - 2)) * .29f, 0, 1) * (1.24f - .123f * i);
                if (size < .13f) break;
                var axis = Vector3.Normalize(new Vector3(side, .26f + .12f * i, -.31f + 1.15f * Sample()));
                if (i == 1) axis = Vector3.Normalize(new Vector3(side, .53f, .68f));
                var joint = start + axis * ((.84f + .42f * Sample()) * size);
                Blade Leaflet(int s)
                {
                    var tip = joint + new Vector3(side * .1f, .04f, s * .24f) * size;
                    float rise = .21f + .13f * i + Sample() * .42f - (1 - vigour) * .49f;
                    var dir = new Vector3(side * (s < 0 ? 1.21f : .37f), rise, s * .74f);
                    if (i == 1 && s < 0) dir.Z = -.12f;
                    if (i == 0) dir.Y = Math.Max(-.12f, dir.Y - .22f);
                    float curl = .63f + .34f * Sample();
                    return new Blade(tip, dir, (2.25f + .68f * curl) * size, .81f * size, side * (s < 0 ? curl : -.42f));
                }
                petioles[i] = new Petiole(start, joint, size, side, Leaflet(-1), Leaflet(1));
                Count++;
            }
        }

        public Vector3 Shoot(float t) => new((id - 1) * .86f * t * t + .086f * MathF.Sin(t * 5 + id) * t,
            BroadBean.Node + (height - BroadBean.Node) * t, .22f * MathF.Sin(t * 4));

        public float Level(float y) => Math.Clamp((y - BroadBean.Node) / (height - BroadBean.Node), 0, 1);
        public Vector3 Centre(float y) => y <= BroadBean.Node ? Vector3.UnitY * y : Shoot(Level(y));
        // Four rounded ridges. x and z are the components of a unit radial vector.
        public static float Profile(float x, float z) => .93f + .56f * x * x * z * z;
        public static float LowerRadius(float y) =>
            BroadBean.Radius * (1 + .07f * Math.Clamp((.39f - y) / .402f, 0, 1));
        public float Radius(float y, Vector3 radial) =>
            (LowerRadius(y) - Level(y) * .10f) * Profile(radial.X, radial.Z);

        internal readonly struct Petiole
        {
            public readonly Vector3 Base, Joint;
            public readonly float Scale;
            public readonly int Side;
            public readonly Blade Near, Far;
            public Petiole(Vector3 start, Vector3 joint, float scale, int side, Blade near, Blade far) =>
                (Base, Joint, Scale, Side, Near, Far) = (start, joint, scale, side, near, far);

            public float Radius(float t) => (.058f - .022f * t) * Scale;
            public Vector3 Contact(float t, Vector3 normal) =>
                Vector3.Lerp(Base, Joint, t) + Radius(t) * normal;

            // Intersect the chosen side of the taper with the leaning shoot.
            public float Junction(BeanCanopy plant, Vector3 radial, Vector3 normal)
            {
                var start = Contact(0, normal);
                var line = Contact(1, normal) - start;
                float span = Vector3.Dot(line, radial);
                float t = 0;
                for (int i = 0; i < 3; i++)
                {
                    float y = start.Y + t * line.Y;
                    t = (plant.Radius(y, radial) + Vector3.Dot(plant.Centre(y) - start, radial)) / span;
                }
                return Math.Clamp(t, 0, 1);
            }
        }

        internal readonly struct Blade
        {
            public readonly Vector3 Root;
            private readonly Vector3 axis, across, face;
            private readonly float length, width, roll, curve;
            public Blade(Vector3 root, Vector3 direction, float length, float width, float roll)
            {
                (Root, this.length, this.width, this.roll) = (root, length, width, roll);
                axis = Vector3.Normalize(direction);
                across = Vector3.Transform(Vector3.Normalize(Vector3.Cross(axis, Vector3.UnitY)),
                    Quaternion.CreateFromAxisAngle(axis, roll * MathF.PI / 3));
                face = Vector3.Cross(across, axis);
                if (face.Y < 0) face = -face;
                curve = .21f + .099f * MathF.Cos(7 * root.Y + root.X);
            }

            // t runs from the petiolule to the tip, x from one margin (-1) to the other (+1).
            public Vector3 Point(float t, float x)
            {
                float w = width * MathF.Pow(Math.Max(0, MathF.Sin(t * MathF.PI)), .64f) * (.79f + .38f * t);
                var mid = Root + length * (axis * t - Vector3.UnitY * (curve * t * t * t + .04f * t)
                    + across * (.041f * MathF.Sin(3.9f * t) * roll));
                float fold = .16f * Math.Abs(x) + x * (.36f * (t - .5f) * roll + .031f * MathF.Sin(t * 19 + Root.Y));
                return mid + w * (across * x + face * (fold + .025f * x * x * MathF.Sin(t * 33 + x * 3)));
            }

            public Vector3 Normal(float t, float x)
            {
                t = Math.Clamp(t, .02f, .98f);
                var along = Point(t + .01f, x) - Point(t - .01f, x);
                var span = Point(t, x + .06f) - Point(t, x - .06f);
                var n = Vector3.Normalize(Vector3.Cross(span, along));
                return Vector3.Dot(n, face) < 0 ? -n : n;
            }
        }
    }
}
