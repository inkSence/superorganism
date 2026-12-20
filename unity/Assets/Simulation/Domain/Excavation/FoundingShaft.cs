using System;
using System.Numerics;
using static Superorganism.Domain.FoundingNest;

namespace Superorganism.Domain
{
    // A slowly drifting working axis. The body must still fit through each section.
    internal sealed class FoundingShaft
    {
        private readonly int entrance;
        private readonly double phase;
        private const int Sectors = 16;

        public FoundingShaft(int entrance, int seed)
        {
            this.entrance = entrance;
            phase = new Random(seed).NextDouble() * 2 * Math.PI;
        }

        public Vector3 Axis(float y)
        {
            double t = Math.Clamp(-y / (ChamberCentre * Spacing), 0, 1);
            double bend = Math.Sin(Math.PI * t) * .026;
            return new Vector3((entrance - Width / 2) * Spacing + (float)(bend * Math.Sin(9 * t + phase)),
                y, (float)(bend * Math.Cos(12 * t + phase)));
        }

        // Probe the next ring in physical units. Resistant patches yield less at the rim.
        public void Extend(SoilFace face, NestSoil soil)
        {
            var radii = new float[Sectors];
            const int extent = 18 * Detail;
            for (int row = 0; row < ChamberCentre; row++)
            {
                var centre = Axis(-(row + .5f) * Spacing);
                double mm = -centre.Y / WorldScale.Millimetre;
                double flare = Math.Clamp((mm - 32.9) / 2.8, 0, 1);
                for (int i = 0; i < Sectors; i++)
                {
                    double a = i * 2 * Math.PI / Sectors;
                    var direction = new Vector3((float)Math.Cos(a), 0, (float)Math.Sin(a));
                    double hardness = soil.Material(centre + direction * .125f).resistance;
                    double radius = 1.68 + .065 * Math.Sin(1.6 * mm + phase) +
                        .075 * Math.Cos(3 * a + phase + mm * .42) + .05 * Math.Sin(5 * a - mm) +
                        .15 * (2 - hardness) + .72 * flare * flare;
                    radii[i] = (float)Math.Max((.058 * 1.65 + .0183) / WorldScale.Millimetre, radius) * WorldScale.Millimetre;
                }
                // Sweep back and forth. A root excludes only the actual tissue.
                for (int u = -extent; u <= extent; u++)
                for (int v = -extent; v <= extent; v++)
                {
                    var p = new Cell(entrance + ((row & 1) == 0 ? u : -u), row, (u & 1) == 0 ? v : -v);
                    var delta = p.Centre - centre;
                    if (delta.LengthSquared() > .22f * .22f) continue;
                    double angle = Math.Atan2(delta.Z, delta.X) * (Sectors / (2 * Math.PI)) + Sectors;
                    int sector = (int)angle;
                    double r = radii[sector % Sectors] * (1 - (angle - sector)) +
                        radii[(sector + 1) % Sectors] * (angle - sector);
                    if (delta.LengthSquared() <= r * r && !soil.IsRoot(p)) face.Add(p);
                }
            }
        }
    }
}
