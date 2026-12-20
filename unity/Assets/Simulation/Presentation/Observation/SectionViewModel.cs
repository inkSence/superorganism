using System;
using System.Numerics;
using Superorganism.Application;
using static Superorganism.Application.SectionSettings;

namespace Superorganism.Presentation
{
    // All positions are relative to the live colony, never the Unity scene origin.
    public sealed class SectionViewModel
    {
        private const float Mm = SurfaceExperiment.Millimetre;
        public Vector3 Center { get; private set; }
        public float Yaw { get; private set; }
        public Vector3 Forward { get; private set; } = Vector3.UnitZ;
        public Vector3 Right => new(Forward.Z, 0, -Forward.X);
        public float Thickness { get; private set; } = InitialThickness * Mm;
        public float Zoom { get; private set; } = 1;
        public float Height => Zoom * 2;
        public float Width => Height * Aspect;
        public float Aspect { get; set; } = 16f / 9;
        public bool Tracking { get; private set; }

        private bool orbitShaft;

        public void FaceFront()
        {
            Yaw = 0;
            Forward = Vector3.UnitZ;
        }

        public void Reset()
        {
            FaceFront();
            orbitShaft = false;
            Thickness = InitialThickness * Mm;
        }

        public void Focus(Vector3 center, float zoom, bool orbitShaft = false)
        {
            Center = center;
            Zoom = zoom;
            Tracking = true;
            this.orbitShaft = orbitShaft;
        }

        public void Navigate(float turn, float drive, float thickness, float seconds, Vector3? shaft = null)
        {
            if (turn == 0 && drive == 0 && thickness == 0) return;
            Tracking = false;
            if (drive != 0) orbitShaft = false;
            Vector3 oldRight = Right;
            Yaw = (Yaw + turn * TurnDegrees * seconds) % 360;
            float angle = Yaw * MathF.PI / 180;
            Forward = new Vector3(MathF.Sin(angle), 0, MathF.Cos(angle));
            // The overview can predate site selection. Keep the chosen shaft in
            // the middle of the slab without moving it sideways on screen.
            if (orbitShaft && turn != 0 && shaft is Vector3 pivot)
            {
                pivot.Y = Center.Y;
                Center = pivot + Right * Vector3.Dot(Center - pivot, oldRight);
            }
            Center += Forward * (drive * TravelMillimetres * Mm * seconds);
            Thickness = Math.Clamp(Thickness + thickness * TravelMillimetres * Mm * seconds,
                MinimumThickness * Mm, MaximumThickness * Mm);
        }

        public void Pan(float x, float y)
        {
            Tracking = false;
            orbitShaft = false;
            Center += x * Right + y * Vector3.UnitY;
        }

        public void Magnify(float factor)
        {
            Tracking = false;
            Zoom = Math.Clamp(Zoom * factor, MinZoom, MaxZoom);
        }

        public float Distance(Vector3 p) => Vector3.Dot(p - Center, Forward);
        public bool Includes(Vector3 p) => MathF.Abs(Distance(p)) <= Thickness * .5f;
    }
}
