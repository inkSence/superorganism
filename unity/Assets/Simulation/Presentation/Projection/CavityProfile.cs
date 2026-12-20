using System;
using System.Runtime.CompilerServices;

namespace Superorganism.Presentation
{
    // Envelope of the openings along a viewing ray, in sixteenths of a
    // soil sample relative to the slab centre. Gaps remain separate in the domain.
    public struct CavityProfile : IEquatable<CavityProfile>
    {
        public short Front { get; private set; }
        public short Back { get; private set; }
        public byte Layers { get; private set; }
        public byte Detached { get; private set; }
        private CavityProfile(short front, short back, byte layers, byte detached) =>
            (Front, Back, Layers, Detached) = (front, back, layers, detached);

        public static CavityProfile Opening(float front, float back, byte layers) =>
            new((short)Math.Round(front * 16), (short)Math.Round(back * 16), layers, 0);

        public CavityProfile Score(byte fraction) => new(Front, Back, Layers, Math.Max(Detached, fraction));

        // Merge a cached projection stamp in place. The indexed projection
        // folds all air intervals before applying partial contacts.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void IncludeOpening(in CavityProfile other)
        {
            if (Layers == 0) { this = other; return; }
            if (other.Front < Front) Front = other.Front;
            if (other.Back > Back) Back = other.Back;
            Layers |= other.Layers;
        }

        public CavityProfile Union(CavityProfile other)
        {
            if (Layers == 0) return other.Score(Detached);
            if (other.Layers == 0) return Score(other.Detached);
            return new CavityProfile(Math.Min(Front, other.Front), Math.Max(Back, other.Back),
                (byte)(Layers | other.Layers), Math.Max(Detached, other.Detached));
        }

        // The texture keeps fine steps near the central plane and coarser
        // distances at a wide slab's extremes. Both outputs use millimetres.
        private const float Scale = Application.LiveColonySession.SoilSpacing /
            (16 * Application.SurfaceExperiment.Millimetre);
        public byte EncodedBack
        {
            get
            {
                if (Layers == 0) return 0;
                float mm = Back * Scale;
                return (byte)(128 + Math.Clamp((int)Math.Round(mm * 128 / (4 + Math.Abs(mm))), -127, 127));
            }
        }
        public byte EncodedSpan => (byte)Math.Clamp((int)Math.Round((Back - Front) * Scale * 32), 0, 255);

        public bool Equals(CavityProfile other) => Front == other.Front && Back == other.Back &&
            Layers == other.Layers && Detached == other.Detached;
    }
}
