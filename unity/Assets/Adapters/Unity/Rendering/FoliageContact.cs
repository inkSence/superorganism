using System.Collections.Generic;
using UnityEngine;

// Project feet onto the triangles of the branch the scout is actually exploring.
// The mesh is already ordered along each stem and across successive blade rows.
internal sealed class FoliageContact
{
    private readonly Transform origin;
    private readonly List<Vector3> vertices;
    private readonly List<int> indices;
    private readonly List<(int leaf, int first, int end, Bounds box)> strips = new();
    public const int Stem = -1;

    public FoliageContact(Transform origin, List<Vector3> vertices, List<int> indices)
    {
        this.origin = origin;
        this.vertices = vertices;
        this.indices = indices;
    }

    public void Include(int leaf, int start)
    {
        const int row = 24 * 3;
        for (int i = start; i < indices.Count; i += row)
        {
            int end = Mathf.Min(i + row, indices.Count);
            Bounds bounds = new(vertices[indices[i]], Vector3.zero);
            for (int j = i + 1; j < end; j++) bounds.Encapsulate(vertices[indices[j]]);
            strips.Add((leaf, i, end, bounds));
        }
    }

    public Vector3 Grip(int leaf, Vector3 target)
    {
        var offset = origin.position;
        var p = target - offset;
        float distance = float.PositiveInfinity;
        var nearest = p;
        foreach (var strip in strips)
        {
            if (strip.leaf != Stem && strip.leaf != leaf || strip.box.SqrDistance(p) >= distance) continue;
            for (int i = strip.first; i < strip.end; i += 3)
            {
                var a = vertices[indices[i]];
                var b = vertices[indices[i + 1]];
                var c = vertices[indices[i + 2]];
                var n = Vector3.Cross(b - a, c - a);
                float area = n.sqrMagnitude;
                if (area < 1e-16f) continue;
                float u = Vector3.Dot(Vector3.Cross(p - a, c - a), n);
                float v = Vector3.Dot(Vector3.Cross(b - a, p - a), n);
                if (u >= 0 && v >= 0 && u + v <= area)
                    Consider(p - n * (Vector3.Dot(p - a, n) / area));
                else
                {
                    if (u < 0) Edge(a, c);
                    if (v < 0) Edge(a, b);
                    if (u + v > area) Edge(b, c);
                }
            }
        }
        return offset + nearest;

        void Edge(Vector3 a, Vector3 b)
        {
            var d = b - a;
            Consider(a + d * Mathf.Clamp01(Vector3.Dot(p - a, d) / d.sqrMagnitude));
        }

        void Consider(Vector3 candidate)
        {
            float gap = (candidate - p).sqrMagnitude;
            if (gap >= distance) return;
            distance = gap;
            nearest = candidate;
        }
    }
}
