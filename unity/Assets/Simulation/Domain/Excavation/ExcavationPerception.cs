using System.Collections.Generic;
using System.Numerics;

namespace Superorganism.Domain
{
    // The same soil occludes both close encounters and more distant neighbours.
    internal readonly struct ExcavationPerception
    {
        public readonly int Neighbours, Contacts;
        public bool Touching => Contacts > 0;
        public bool Congested => Contacts >= 4;

        public ExcavationPerception(ColonyAnt ant, FoundingNest nest, IReadOnlyList<ColonyAnt> workers,
            bool contactsOnly = false)
        {
            Neighbours = Contacts = 0;
            if (workers == null) return;
            var here = FoundingNest.GalleryCell(ant.Position);
            for (int i = 0; i < workers.Count; i++)
            {
                var other = workers[i];
                if (other == ant) continue;
                float squared = Vector3.DistanceSquared(ant.Position, other.Position);
                if (squared >= .20f || (contactsOnly && squared > .0225f)) continue;
                if (!SoilFace.Passage(nest, here, FoundingNest.GalleryCell(other.Position), 0)) continue;
                Neighbours++;
                if (squared <= .0225f) Contacts++;
            }
        }
    }
}
