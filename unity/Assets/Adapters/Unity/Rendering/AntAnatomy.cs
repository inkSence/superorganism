using System.Collections.Generic;
using UnityEngine;

// Local +Z points towards the mandibles. All fixed plates share one mesh per
// body or head. Moving appendages reuse a small set of longitudinal profiles.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
internal sealed class AntAnatomy
{
    internal enum Shape { Queen, Worker, QueenHead, WorkerHead, Femur, Tibia, Tarsus, Scape, Flagellum, Jaw }
    private static readonly Dictionary<Shape, Mesh> cache = new();
    private readonly List<Vector3> vertices = new();
    private readonly List<Color> colors = new();
    private readonly List<int> indices = new();
    private readonly System.Random random = new(714);
    private int sides = 32;
    private bool gaster;
    private static readonly Color Chitin = new(1, 0, 0);
    private static readonly Color Eye = new(1, 0, 1);

    internal static void Release()
    {
        foreach (var mesh in cache.Values) Object.Destroy(mesh);
        cache.Clear();
    }

    internal static Mesh Get(Shape shape)
    {
        if (cache.TryGetValue(shape, out var existing) && existing) return existing;
        var model = new AntAnatomy();
        switch (shape)
        {
            case Shape.Queen: model.Trunk(true); break;
            case Shape.Worker: model.Trunk(false); break;
            case Shape.QueenHead: model.Head(true); break;
            case Shape.WorkerHead: model.Head(false); break;
            default: model.Appendage(shape); break;
        }
        var mesh = new Mesh { name = "Lasius " + shape };
        mesh.SetVertices(model.vertices);
        mesh.SetColors(model.colors);
        mesh.SetTriangles(model.indices, 0);
        mesh.RecalculateNormals();
        cache[shape] = mesh;
        return mesh;
    }

    // Profiles in thousandths of a model unit. Each ring defines its own
    // midline so the ventral and dorsal contours can curve independently.
    private void Profile(params (float z, float width, float bottom, float top, float shade)[] rings)
    {
        bool join = false;
        foreach (var (z, width, bottom, top, shade) in rings)
        {
            Ring(0, (bottom + top) / 2, z, width, (top - bottom) / 2,
                new Color(Mathf.Min(1, shade), Mathf.Max(0, shade - 1), 0), join);
            join = true;
        }
    }

    private void Ring(float x, float y, float z, float rx, float ry, Color color, bool join)
    {
        int start = vertices.Count;
        for (int i = 0; i < sides; i++)
        {
            float a = i * 2 * Mathf.PI / sides;
            float dx = rx * Mathf.Cos(a), dy = ry * Mathf.Sin(a);
            // The abdominal plates wrap obliquely from the back to the belly.
            float bend = gaster ? -.24f * dy - .0015f * dx * dx : 0;
            vertices.Add(new Vector3(x + dx, y + dy, z + bend) * 0.001f);
            colors.Add(color);
            if (!join) continue;
            int u = start + i, v = start + (i + 1) % sides;
            Triangle(u - sides, v - sides, u);
            Triangle(v - sides, v, u);
        }
    }

    private void Triangle(int a, int b, int c)
    {
        indices.Add(a);
        indices.Add(b);
        indices.Add(c);
    }

    private void Oval(float x, float y, float z, float rx, float ry, float rz, Color color)
    {
        for (int i = 0; i <= 10; i++)
        {
            float a = Mathf.PI * i / 10;
            float radius = Mathf.Sin(a);
            Ring(x, y, z - rz * Mathf.Cos(a), rx * radius, ry * radius, color, i > 0);
        }
    }

    private void Trunk(bool queen)
    {
        gaster = true;
        // Overlapping tergite edges, with narrow, paler posterior margins.
        if (queen)
        {
            Profile((-248,0,-38,-38,.5f),(-245,13,-48,-22,.8f),(-236,27,-54,0,1.3f),
                (-234,28,-55,1,.48f),(-232,32,-57,8,1.28f),(-222,42,-59,21,1),(-211,50,-61,32,1),
                (-202,53,-62,38,.68f),(-201,56,-63,41,1.52f),(-198,57,-63,44,1),
                (-183,62,-63,54,1),(-165,64,-61,60,1),(-156,64,-60,62,.68f),(-155,67,-61,65,1.48f),
                (-152,67,-60,66,1),(-135,66,-56,69,1),(-121,63,-50,68,1),(-113,59,-46,65,.66f),
                (-112,61,-46,68,1.45f),(-109,60,-45,68,1),(-101,56,-42,66,1),(-94,51,-37,63,1),(-87,45,-34,58,1),
                (-82,38,-30,50,.89f),(-78,30,-27,42,.8f),(-76,21,-24,30,.65f),(-75,0,-10,-10,.4f));
            gaster = false;
            // Broad arched flight thorax with a separate scutellum and wing scars.
            Profile((-71,0,-15,-15,.4f),(-65,23,-25,4,.65f),(-54,36,-32,23,.95f),
                (-37,42,-35,33,.72f),(-33,44,-35,32,.48f),(-30,47,-36,43,.9f),
                (4,50,-31,57,1),(32,47,-21,58,1),(52,38,-15,49,.9f),
                (61,27,-9,34,.76f),(64,0,9,9,.5f));
            Oval(0,32,-26,36,13,22,Chitin);
            Oval(0,39,15,46,23,46,Chitin);
            Setae(6);
            for (int s = -1; s <= 1; s += 2)
            {
                Oval(39*s,-4,-10,11,26,32,new Color(.83f,0,0));
                Oval(43*s,27,-3,6,6,14,new Color(.42f,0,0));
                Oval(47*s,27,-4,4,3,10,new Color(.93f,.27f,0));
            }
        }
        else
        {
            Profile((-243,0,-24,-24,.5f),(-235,19,-34,-2,.92f),(-222,35,-40,20,1),
                (-220,35,-39,21,.58f),(-219,37,-41,24,1.32f),(-196,48,-42,44,1),
                (-190,50,-42,47,.65f),(-189,52,-43,49,1.36f),(-164,55,-39,57,1),
                (-154,54,-38,57,.67f),(-153,56,-39,59,1.36f),(-131,52,-32,58,1),
                (-115,41,-26,49,1),(-104,22,-18,31,.7f),(-102,0,0,0,.4f));
            gaster = false;
            Profile((-72,0,-13,-13,.5f),(-61,24,-24,10,.87f),(-42,32,-29,26,1),
                (-32,32,-28,28,1),(-23,28,-26,21,.68f),(-18,27,-25,17,.51f),
                (-11,29,-24,25,.86f),(6,34,-23,34,1),(15,36,-22,35,.76f),
                (17,38,-22,37,1),(35,40,-20,42,1),(52,32,-16,34,.94f),(64,0,6,6,.5f));
        }
        Oval(0,-12,-81,14,11,28,new Color(.75f,.15f,0));
        Oval(0,2,queen ? -71 : -88,22,24,8,Chitin);
        Oval(0,4,64,16,15,22,new Color(.6f,0,0));
        if (!queen) Setae(5);
    }

    private void Head(bool queen)
    {
        Profile((-43,0,1,1,.58f),(-39,24,-18,23,.88f),(-29,40,-31,35,1),
            (-12,46,-37,38,1),(7,45,-36,35,1),(27,38,-33,25,.97f),
            (39,30,-26,11,.85f),(44,18,-20,2,.8f),(45,0,-10,-10,.6f));
        for (int s = -1; s <= 1; s += 2)
        {
            Oval(42*s,10,-4,7,queen ? 13 : 10,queen ? 15 : 11,Eye);
            Oval(19*s,22,25,9,6,9,new Color(.66f,.15f,0));
            if (queen) Oval(12*s,36,-18,4,4,4,Eye);
        }
        if (queen) Oval(0,37,-5,4,4,4,Eye);
        Setae(4);
    }

    // Sparse guard hairs. Short appressed pubescence is shaded on the cuticle.
    private void Setae(float length)
    {
        int end = vertices.Count;
        for (int i = 0; i < end; i++)
        {
            if (colors[i].b > 0 || random.NextDouble() > .15) continue;
            Vector3 p = vertices[i];
            float a = (i % sides) * 2 * Mathf.PI / sides;
            Vector3 n = new(Mathf.Cos(a), Mathf.Sin(a), 0);
            Vector3 tip = p + (n - Vector3.forward * .63f) * (length * .001f * (.42f + (float)random.NextDouble()));
            int start = vertices.Count;
            for (int j = 0; j < 3; j++)
            {
                float angle = j * Mathf.PI * 2 / 3;
                vertices.Add(p - n * .001f + .00055f * (Vector3.Cross(n, Vector3.forward) * Mathf.Cos(angle)
                    + Vector3.forward * Mathf.Sin(angle)));
                colors.Add(Color.clear);
            }
            vertices.Add(tip);
            colors.Add(Color.clear);
            for (int j = 0; j < 3; j++) Triangle(start + j, start + (j + 1) % 3, start + 3);
        }
    }

    // Unit length, along Z. Position and orientation are driven by the gait.
    private void Appendage(Shape part)
    {
        sides = 9;
        if (part == Shape.Flagellum || part == Shape.Tarsus)
        {
            int count = part == Shape.Flagellum ? 11 : 5;
            Ring(0,0,-15,0,0,Chitin,false);
            for (int i = 0; i < count; i++)
            {
                float z = 1000f * i / count, step = 1000f / count;
                float r = part == Shape.Flagellum ? 320 + i * 18 : 440 - 38 * i;
                Ring(0,0,z,r*.73f,r*.73f,new Color(.8f,.3f,0),true);
                Ring(0,0,z+step*.45f,r,r,new Color(1,.64f,0),true);
                Ring(0,0,z+step*.99f,r*.9f,r*.9f,new Color(1,.47f,0),true);
            }
            Ring(0,0,1000,0,0,Chitin,true);
            return;
        }
        if (part == Shape.Femur)
            Profile((-30,0,0,0,.7f),(0,260,-260,260,.8f),(180,430,-430,430,1.13f),
                (460,500,-500,500,1.15f),(780,424,-424,424,1.2f),(920,315,-315,315,1.33f),
                (974,335,-335,335,1.5f),(1000,264,-264,264,1.53f),(1020,0,0,0,.85f));
        else if (part == Shape.Jaw)
            Profile((-45,0,0,0,.72f),(0,480,-450,450,.72f),(540,410,-450,330,1.25f),
                (850,280,-320,188,1.12f),(1000,80,-80,70,.67f),(1010,0,0,0,.6f));
        else
            Profile((-25,0,0,0,.68f),(0,310,-310,310,1.24f),(150,320,-320,320,1.52f),
                (810,470,-470,470,1.55f),(950,490,-490,490,1.68f),(1000,260,-260,260,1.33f),(1015,0,0,0,.8f));
    }
}
