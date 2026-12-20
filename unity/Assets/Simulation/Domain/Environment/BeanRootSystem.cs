using System;
using System.Collections.Generic;
using System.Numerics;

namespace Superorganism.Domain
{
    // Branch distances are in millimetres. Axes extend at the tip, leaving
    // existing branch junctions fixed relative to the root collar.
    internal sealed class BeanRootSystem
    {
        internal BeanRootSystem Copy()
        {
            var copy = (BeanRootSystem)MemberwiseClone();
            copy.axes = axes.ConvertAll(axis => axis.Copy());
            return copy;
        }

        private List<Axis> axes = new();
        private readonly float potential;
        public float Depth { get; private set; }
        public float AbsorbingLength { get; private set; }
        public int Count => axes.Count;
        public Axis Branch(int i) => axes[i];

        public BeanRootSystem(int plant, float shootMm)
        {
            var random = new Random(173 + plant * 83);
            float Sample() => (float)random.NextDouble();
            potential = 165 + 12 * plant;
            Depth = shootMm * (1.09f + .16f * Sample());
            axes.Add(new Axis(-1, 0, 0, potential, 1.94f, 6 * Sample(), Sample() * 6, 0));
            float insertion = 11 + 6 * Sample();
            for (int i = 0; insertion < potential - 16; i++, insertion += 4 + 8 * Sample())
            {
                float azimuth = i * 2.4f + plant + Sample() * .8f;
                float reach = (51 + 46 * Sample()) * (1 - .52f * insertion / potential);
                int parent = axes.Count;
                axes.Add(new Axis(0, 1, insertion, reach, .34f + .44f * Sample(),
                    azimuth, Sample() * 6, .48f + .45f * Sample()));
                for (float j = 5 + 6 * Sample(); j < reach - 6; j += 5 + 8 * Sample())
                    axes.Add(new Axis(parent, 2, j, 6 + 17 * Sample(), .115f + .11f * Sample(),
                        azimuth + (Sample() < .5f ? -1 : 1) * (1 + Sample()), Sample() * 6, .68f + .3f * Sample()));
            }
            Extend();
        }

        // Effective uptake in a single moisture compartment. Small root systems
        // access only part of the available water. No storage during drought.
        public double Uptake(double availability) =>
            Math.Clamp(availability, 0, 1) * Math.Min(1, .56 + AbsorbingLength / 2400);

        public void Grow(double sap)
        {
            float next = Depth + (potential - Depth) * .17f * (float)Math.Clamp(sap, 0, 1);
            if (next <= Depth) return;
            Depth = next;
            Extend();
        }

        private void Extend()
        {
            AbsorbingLength = 0;
            foreach (var axis in axes)
            {
                axis.Extend(axis.Order == 0 ? Depth : axes[axis.Parent].Extent);
                if (axis.Order > 0) AbsorbingLength += axis.Extent;
            }
        }

        // The visible mesh and the nest sample the same connected root axes.
        public (Vector3 point, float radius) Sample(int branch, float distance)
        {
            var axis = Branch(branch);
            float radius = axis.Radius(distance);
            Vector3 point = axis.Offset(distance);
            while (axis.Parent >= 0)
            {
                distance = axis.Insertion;
                axis = Branch(axis.Parent);
                point += axis.Offset(distance);
            }
            return (point * WorldScale.Millimetre, radius * WorldScale.Millimetre);
        }

        internal sealed class Axis
        {
            internal Axis Copy() => (Axis)MemberwiseClone();
            public int Parent { get; }
            public int Order { get; }
            public float Insertion { get; }
            public float Extent { get; private set; }
            private readonly float limit, radius, phase, spread;
            private readonly Vector3 forward, lateral;

            internal Axis(int parent, int order, float insertion, float limit, float radius,
                float azimuth, float phase, float spread)
            {
                (Parent, Order, Insertion) = (parent, order, insertion);
                (this.limit, this.radius, this.phase, this.spread) = (limit, radius, phase, spread);
                forward = new Vector3(MathF.Cos(azimuth), 0, MathF.Sin(azimuth));
                lateral = Vector3.Cross(Vector3.UnitY, forward);
            }

            internal void Extend(float parentExtent)
            {
                float available = parentExtent - Insertion - (Order == 0 ? 0 : 6);
                Extent = Math.Clamp(available * (Order == 2 ? .54f : 1), 0, limit);
            }

            public float Radius(float distance)
            {
                float taper = Order == 0 ? .26f + .74f * MathF.Exp(-distance / 36) : 1 - .65f * distance / limit;
                float tip = Math.Clamp((Extent - distance) / (Order == 0 ? 14 : 6), 0, 1);
                // Retain a fleshy apex behind the cap, even on fine laterals.
                float maturity = tip * tip * (3 - 2 * tip);
                return radius * taper * (.58f + .42f * maturity);
            }

            public Vector3 Offset(float distance)
            {
                float d = Math.Clamp(distance, 0, Extent);
                float bend = Order == 0 ? 0 : spread * d / (1 + d * .014f);
                float sweep = (.72f * MathF.Sin(.22f * d + phase) + .21f * MathF.Sin(.69f * d + phase)
                    + .028f * d * MathF.Sin(.093f * d + phase)) * Math.Min(1, d * .27f);
                if (Order > 0)
                    sweep += MathF.Sin(.132f * d + phase) * Math.Min(2.6f, d * .091f);
                return forward * (bend + .035f * d * MathF.Sin(d * .11f + phase))
                    + lateral * sweep - Vector3.UnitY * MathF.Sqrt(Math.Max(0, d * d - bend * bend));
            }
        }
    }
}
